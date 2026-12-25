using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharMaterial : MonoBehaviour
{
	public Material[] Mats;

	public Renderer mRenderer;

	public void SwitchMat(int p1)
	{
		if (Mats != null && !(mRenderer == null) && p1 >= 0 && p1 < Mats.Length)
		{
			mRenderer.material = Mats[p1];
		}
	}
}
