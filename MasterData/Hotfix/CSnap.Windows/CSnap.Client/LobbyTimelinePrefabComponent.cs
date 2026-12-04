using UnityEngine;

namespace CSnap.Client;

public class LobbyTimelinePrefabComponent : MonoBehaviour
{
	public void SetForceRenderingOff(bool isOff)
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].forceRenderingOff = isOff;
		}
	}
}
