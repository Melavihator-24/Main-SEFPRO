using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Firebase;
using Firebase.Firestore;
using Firebase.Extensions;

public class LoginManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField empIdInput;
    public TMP_InputField nameInput;
    public TMP_InputField passwordInput;
    public GameObject errorCanvas;
    public TMP_Text errorText;
    public GameObject loginCanvas;

    private FirebaseFirestore db;

    void Start()
    {
        InitializeFirebase();
        errorCanvas.SetActive(false);
    }

    void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                db = FirebaseFirestore.DefaultInstance;
                Debug.Log("Firebase Firestore Initialized");
            }
            else
            {
                Debug.LogError($"Could not resolve Firebase dependencies: {task.Result}");
            }
        });
    }

    public void OnLoginButtonClick()
    {
        string empId = empIdInput.text.Trim();
        string empName = nameInput.text.Trim();
        string password = passwordInput.text.Trim();

        if (string.IsNullOrEmpty(empId) || string.IsNullOrEmpty(empName) || string.IsNullOrEmpty(password))
        {
            ShowError("Please fill all fields.");
            return;
        }

        StartCoroutine(LoginRoutine(empId, empName, password));
    }
    public void CloseError()
    {
        errorCanvas.SetActive(false);
        loginCanvas.SetActive(true);
    }

    IEnumerator LoginRoutine(string empId, string empName, string password)
    {
        var docRef = db.Collection("employees").Document(empId);
        var getTask = docRef.GetSnapshotAsync();

        yield return new WaitUntil(() => getTask.IsCompleted);

        if (getTask.Exception != null)
        {
            ShowError("Error connecting to database.");
            yield break;
        }

        DocumentSnapshot snapshot = getTask.Result;

        if (!snapshot.Exists)
        {
            ShowError("Employee ID not found.");
            yield break;
        }

        string dbName = snapshot.GetValue<string>("Name");
        string dbPassword = snapshot.GetValue<string>("Password");

        if (dbName != empName)
        {
            ShowError("Name does not match.");
        }
        else if (dbPassword != password)
        {
            ShowError("Incorrect password.");
        }
        else
        {
            Debug.Log("Login successful!");
            SceneManager.LoadScene("BasicScene");
        }
    }

    void ShowError(string message)
    {
        errorCanvas.SetActive(true);
        errorText.text = message;
    }
}
