using UnityEngine;

// This name MUST match the filename ScannableInfo.cs
public class ScannableInfo : MonoBehaviour
{
    [TextArea] // This makes the box bigger in the Inspector
    public string itemDetails = "This is a secret tech vault item.";
}