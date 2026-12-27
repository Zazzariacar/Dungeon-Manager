using UnityEngine;

public class Eroe : MonoBehaviour
{
    public Griglia grigliaScript;
    public SimulazioneTick simulazioneScripts;
    private int ultimoTick = 0;
    public Vector2Int posizioneAttuale;
    private Vector2Int direzione = new Vector2Int(1,0);
    private bool fermo = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(fermo)
        {
            return;
        }

        if(simulazioneScripts.numeroTick != ultimoTick)
        {
            Vector2Int prossimaPosizione = posizioneAttuale + direzione;
            Cella lettura = grigliaScript.LeggiCella(prossimaPosizione.x, prossimaPosizione.y);
            if (lettura != null)
            {
                posizioneAttuale = prossimaPosizione;
                if(lettura.tipo == TipoCella.trappola)
                {
                Debug.Log("Eroe colpito in trappola: " + posizioneAttuale);
                }
                Debug.Log("Eroe posizione: " + posizioneAttuale);
            }
            else
            {
                fermo = true;
                Debug.Log("Eroe uscito:");
            }
          
            ultimoTick = simulazioneScripts.numeroTick;
        }
    }
}