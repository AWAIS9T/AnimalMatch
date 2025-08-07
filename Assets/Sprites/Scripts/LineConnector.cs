using UnityEngine;

public class LineConnector : MonoBehaviour
{
    public LineRenderer lineRenderer;
    private Transform startObject;
    private Transform endObject;
    private bool isDrawing = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.CompareTag("Animal"))
            {
                startObject = hit.transform;
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, startObject.position);
                isDrawing = true;
            }
        }

        if (isDrawing)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            lineRenderer.SetPosition(1, mousePos);

            if (Input.GetMouseButtonUp(0))
            {
                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

                if (hit.collider != null && hit.collider.CompareTag("Home"))
                {
                    endObject = hit.transform;
                    lineRenderer.SetPosition(1, endObject.position);
                    isDrawing = false;
                    CheckMatch();
                }
                else
                {
                    lineRenderer.positionCount = 0;
                    isDrawing = false;
                }
            }
        }
    }

    void CheckMatch()
    {
        if (startObject != null && endObject != null)
        {
            string animal = startObject.name;
            string home = endObject.name;

            if ((animal == "Bird" && home == "BirdHouse") ||
                (animal == "Dog" && home == "DogHouse") ||
                (animal == "Hen" && home == "HenHouse"))
            {
                Debug.Log("✅ Correct Match");
            }
            else
            {
                Debug.Log("❌ Wrong Match");
            }
        }
    }
}