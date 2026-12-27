using UnityEngine;

public class GeneratoreLivelloDaTesto : MonoBehaviour
{
    public TextAsset  mappa;
    public Griglia Griglia;
    public GameObject Muro;
        void Awake()
    {
        string Mappa = mappa.ToString();
        string[] mappaPulit = Mappa.Trim().Split("\n");
        Griglia.Inizializzazione(mappaPulit[0].Trim().Length, mappaPulit.Length);
        for(int i = 0; i< mappaPulit.Length; i++)
        {

            string Pulizia = mappaPulit[i].Trim();
            //Debug.Log(i+": "+Pulizia + " lunghezza: "+Pulizia.Length);
            
            for(int x = 0; x < Pulizia.Length; x++)
            {
                int posizioneY = mappaPulit.Length-i-1;
                //Debug.Log("PosizioneX :"+x+ " PosizioneY :"+posizioneY +" | "+Pulizia[x] );
                
                if(Pulizia[x] == '#')
                {
                    Vector3 spawn = Griglia.GrigliaAMondo(new Vector2Int(x, posizioneY));
                    GameObject muroIstanziato = Instantiate(Muro, spawn, Quaternion.identity);
                    muroIstanziato.transform.localScale = new Vector3(Griglia.dimensioneCella, Griglia.dimensioneCella, Griglia.dimensioneCella);

                    Griglia.ScriviCella(x,posizioneY,TipoCella.muro,muroIstanziato);
                }
            }
            
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
