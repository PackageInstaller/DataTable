using System.Collections.Generic;
using UnityEngine;

public class NodeLayerCtrl : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> targetObjects;

	[SerializeField]
	private int layer = KBEBLHEANKM.HFBHJCMDEBI;

	private void OnEnable()
	{
		if (targetObjects == null)
		{
			return;
		}
		foreach (GameObject targetObject in targetObjects)
		{
			if (!(targetObject == null))
			{
				BFBADCOFBBE(targetObject);
			}
		}
	}

	private void BFBADCOFBBE(GameObject PJIBLJBPEAO)
	{
		PJIBLJBPEAO.layer = layer;
		foreach (Transform item in PJIBLJBPEAO.transform)
		{
			BFBADCOFBBE(item.gameObject);
		}
	}
}
