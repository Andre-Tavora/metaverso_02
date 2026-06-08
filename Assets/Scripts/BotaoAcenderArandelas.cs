using UnityEngine;

public class BotaoAcenderArandelas : MonoBehaviour
{
    public Light[] luzesArandelas;
    private bool luzesLigadas = false;

    public void AlternarLuzes()
    {
        luzesLigadas = !luzesLigadas;

        foreach (Light luz in luzesArandelas)
        {
            if (luz != null)
            {
                luz.enabled = luzesLigadas;
            }
        }
    }

    void OnMouseDown()
    {
        AlternarLuzes();
    }
}