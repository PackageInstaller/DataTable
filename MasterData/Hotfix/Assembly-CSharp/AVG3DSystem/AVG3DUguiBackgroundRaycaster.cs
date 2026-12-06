using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AVG3DSystem;

[RequireComponent(typeof(Camera))]
public class AVG3DUguiBackgroundRaycaster : BaseRaycaster
{
	private Camera DGKGLCCMEEH;

	[SerializeField]
	private AVG3DLetterBoxCamera letterBoxCamera;

	[SerializeField]
	private int m_Priority = int.MaxValue;

	[NonSerialized]
	private List<GameObject> CLAELKCKKFG = new List<GameObject>();

	public override Camera PKONBMECNDM => MFPGLMKFOLG;

	private Camera MFPGLMKFOLG => JGEJNDODHIP.MCJFCCOOKJM(this, ref DGKGLCCMEEH);

	public override int MLIEADHJIFK => m_Priority;

	public override void Raycast(PointerEventData IKDKPBFGCLO, List<RaycastResult> EJDIMHLCPCH)
	{
		Vector2 vector = ((!(letterBoxCamera == null)) ? ((Vector2)letterBoxCamera.MFPGLMKFOLG.ScreenToViewportPoint(IKDKPBFGCLO.position)) : new Vector2(IKDKPBFGCLO.position.x / (float)Screen.width, IKDKPBFGCLO.position.y / (float)Screen.height));
		if (vector.x < 0f || vector.x > 1f || vector.y < 0f || vector.y > 1f)
		{
			return;
		}
		int num = 0;
		foreach (GameObject item in CLAELKCKKFG)
		{
			EJDIMHLCPCH.Add(new RaycastResult
			{
				distance = float.MaxValue,
				gameObject = item,
				index = num++,
				module = this
			});
		}
	}

	public void FLDBHGLKPNJ(GameObject PJIBLJBPEAO)
	{
		if (!CLAELKCKKFG.Contains(PJIBLJBPEAO))
		{
			CLAELKCKKFG.Add(PJIBLJBPEAO);
		}
	}

	public void CICMOFAGFOI(GameObject PJIBLJBPEAO)
	{
		if (CLAELKCKKFG.Contains(PJIBLJBPEAO))
		{
			CLAELKCKKFG.Remove(PJIBLJBPEAO);
		}
	}
}
