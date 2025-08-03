using UnityEngine;

public class UniqueRiverProperties : MonoBehaviour
{
    public int riverNum;
    //S - start, U - river continues, E - end, A - two river meets, C - it was start but changed to usual, N - was start but changed to end
    public string type;
    public GameObject riverTexture;
    public int id;
    public int idOfPrevRiver; //Only for cells with type C applicable
}
