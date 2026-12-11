
using UnityEngine;

public class InputCurseur : MonoBehaviour
{
  

    [SerializeField]
    Curseur curseur;

    [SerializeField]
    bool utiliserLaSouris;
    [SerializeField]
    float vitesseSouris = 0.1f;
    Vector3 previousMousePosition; 

    [SerializeField]
    bool utiliserLeClavier;
      public float vitesseClavier = 0.1f;

    protected virtual void FixedUpdate()
    {
        if (utiliserLeClavier)
        {
            if (Input.GetKey(KeyCode.RightArrow))
                curseur.MoveX(1 * vitesseClavier);
            if (Input.GetKey(KeyCode.LeftArrow))
                curseur.MoveX(-1 * vitesseClavier);
            if (Input.GetKey(KeyCode.UpArrow))
                curseur.MoveY(1 * vitesseClavier);
            if (Input.GetKey(KeyCode.DownArrow))
                curseur.MoveY(-1 * vitesseClavier);
        }

        if (utiliserLaSouris)
        {

            Vector3 mouseDelta = Input.mousePosition - previousMousePosition ;
            previousMousePosition = Input.mousePosition;
            curseur.MoveX(mouseDelta.x * vitesseSouris);
            curseur.MoveY(mouseDelta.y * vitesseSouris);
        }

    }

    protected virtual void Update()
    {
        if (utiliserLeClavier)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                curseur.Trigger();
            }
        }
    }
}
