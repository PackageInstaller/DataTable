using UnityEngine;

namespace BlackJack.ProjectU.Camp;

public class CampCharMaterial : MonoBehaviour
{
	public Material[] Mats;

	public Renderer mRenderer;

	public void SwitchMat(int _1)
	{
		if (Mats != null && !(mRenderer == null) && _1 >= 0 && _1 < Mats.Length)
		{
			mRenderer.material = Mats[_1];
		}
	}
}
