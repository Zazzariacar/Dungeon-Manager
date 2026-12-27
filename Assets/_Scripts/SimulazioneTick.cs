using UnityEngine;

public class SimulazioneTick : MonoBehaviour
{
    public float durataTick;
    public float tempoAccumulato;
    public int numeroTick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tempoAccumulato += Time.deltaTime;
        if(tempoAccumulato >= durataTick)
        {

            numeroTick +=1;
            Debug.Log("numero tick: " + numeroTick);
            tempoAccumulato -= durataTick;
        }
    }
}
