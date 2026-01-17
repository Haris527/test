using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Scanner : MonoBehaviour
{
    public float ScanDistance = 8f;
    public LayerMask Scannaablelayer;
    public TextMeshProUGUI uiText;

    [Header("UI Image Settings")]
    public GameObject noneImage;
    public GameObject cubeImage;

    private RaycastHit hit;
    private bool isHit;
    private Vector3 lastHitPoint;

    // This variable tracks if we have ever successfully scanned something
    private bool hasScanned = false;

    private void Start()
    {
        // Start with None showing and Cube hidden
        if (noneImage) noneImage.SetActive(true);
        if (cubeImage) cubeImage.SetActive(false);
    }

    public void OnScan(InputAction.CallbackContext context)
    {
        // We only care about the moment the button is pressed (started)
        if (context.started)
        {
            Ray ray = new Ray(transform.position, transform.forward);

            if (Physics.Raycast(ray, out hit, ScanDistance, Scannaablelayer))
            {
                isHit = true;
                lastHitPoint = hit.point;
                uiText.text = "Object Scanned: " + hit.collider.gameObject.name;

                // 1. Switch to Cube Image
                ShowCubeUI();

                // 2. Lock the state so it never goes back to "None"
                hasScanned = true;

                Renderer rend = hit.collider.GetComponent<Renderer>();
                if (rend != null)
                {
                    rend.material.color = Color.red;
                }

                ScannableInfo info = hit.collider.GetComponent<ScannableInfo>();
                if (info != null)
                {
                    Debug.Log("Scanning Object " + info.itemDetails);
                }
            }
            else
            {
                // If we haven't successfully scanned yet, keep showing None
                // If we HAVE scanned before, do nothing (keep the Cube visible)
                if (!hasScanned)
                {
                    isHit = false;
                    uiText.text = "Object Scanned: None";
                    ShowNoneUI();
                }

                Debug.Log("Scan Failed - No Object Found");
            }
        }
    }

    private void ShowNoneUI()
    {
        // Only switch to None if we haven't successfully scanned a cube yet
        if (!hasScanned)
        {
            if (noneImage) noneImage.SetActive(true);
            if (cubeImage) cubeImage.SetActive(false);
        }
    }

    private void ShowCubeUI()
    {
        if (noneImage) noneImage.SetActive(false);
        if (cubeImage) cubeImage.SetActive(true);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, transform.forward * ScanDistance);

        if (isHit)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(hit.point, 0.1f);
            Gizmos.color = Color.blue;
            Gizmos.DrawCube(lastHitPoint + Vector3.up * 2.5f, new Vector3(0.1f, 5f, 0.1f));
        }
    }
}