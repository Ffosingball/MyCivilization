using UnityEngine;
using TMPro;

public class VariableInput : MonoBehaviour
{
    public TMP_InputField inputField;

    // Functions to get and set the variable
    //public UnityEvent onValueUpdated; // Optional extra callback if needed
    private System.Func<string> getValueFunc;
    private System.Action<string> setValueFunc;

    void Start()
    {
        // Initialize input field text with current value
        if (getValueFunc != null)
            inputField.text = getValueFunc();

        // Add listener for input field changes
        inputField.onEndEdit.AddListener(OnInputChanged);
    }

    void OnInputChanged(string newValue)
    {
        if (setValueFunc != null)
            setValueFunc(newValue);

        // Optionally update input field again to reflect clamped/formatted result
        if (getValueFunc != null)
            inputField.text = getValueFunc();

        //onValueUpdated?.Invoke();
    }

    // Call this from your setup code to connect it to your variable
    public void Initialize(System.Func<string> getter, System.Action<string> setter)
    {
        getValueFunc = getter;
        setValueFunc = setter;
    }

    public void OnVariableUpdate()
    {
        inputField.text = getValueFunc();
    }
}