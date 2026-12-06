using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvGraphicRenderTextureManager")]
public class AdvGraphicRenderTextureManager : MonoBehaviour
{
	public float offset = 10000f;

	private List<AdvRenderTextureSpace> spaceList = new List<AdvRenderTextureSpace>();

	internal AdvRenderTextureSpace CreateSpace()
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.FKPBBEGHJCE("RenderTextureSpace");
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		AdvRenderTextureSpace component = gameObject.GetComponent<AdvRenderTextureSpace>();
		if (component == null)
		{
			return null;
		}
		int i;
		for (i = 0; i < spaceList.Count; i++)
		{
			if (spaceList.get_Item(i) == null)
			{
				spaceList.set_Item(i, component);
				break;
			}
		}
		if (i >= spaceList.Count)
		{
			spaceList.Add(component);
		}
		component.transform.localPosition = new Vector3(0f, (float)(i + 1) * offset, 0f);
		return component;
	}
}
