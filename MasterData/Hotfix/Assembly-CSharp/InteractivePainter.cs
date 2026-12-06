using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class InteractivePainter : MonoBehaviour
{
	public enum GOCOGAEGIHP
	{
		Color,
		Smoothness
	}

	[HideInInspector]
	public GOCOGAEGIHP paintMode = GOCOGAEGIHP.Smoothness;

	[HideInInspector]
	public Color paintColor = Color.red;

	[Range(0f, 1f)]
	[Tooltip("光滑度")]
	public float smoothness = 1f;

	[Tooltip("基础色偏移")]
	[Range(-0.5f, 0.5f)]
	public float m_ColorOffset = -0.05f;

	[Tooltip("涂抹区域整体影响/权重")]
	[Range(0f, 1f)]
	public float m_PaintInfluence = 1f;

	[Range(0f, 1f)]
	[Tooltip("笔刷半径")]
	public float radius = 0.02f;

	[Range(0f, 1f)]
	[Tooltip("笔刷强度")]
	public float strength = 0.1f;

	[Tooltip("笔刷硬度")]
	[Range(0f, 1f)]
	public float hardness = 0.1f;

	private Vector3 HOIOOMJHBJL;

	private void OnEnable()
	{
		NBMKBIPOCDH.IMEHFOJFKKB.JKMDOKFOFLC(this);
	}

	private void Update()
	{
		Vector3 position = transform.position;
		Color dEMILDDLMBN = ((paintMode == GOCOGAEGIHP.Color) ? paintColor : new Color(smoothness, 0f, 0f, 1f));
		List<InteractivePaintTarget> list = NBMKBIPOCDH.IMEHFOJFKKB.GJDBBLGFLKO();
		if (list != null)
		{
			foreach (InteractivePaintTarget item in list)
			{
				item.JJDPBKPJAIG(m_ColorOffset);
				item.ADPDPCHHLEF(m_PaintInfluence);
				item.NJMEMJOCFFA(position, dEMILDDLMBN, radius, hardness, strength);
			}
		}
		HOIOOMJHBJL = position;
	}

	private void OnDisable()
	{
		NBMKBIPOCDH.IMEHFOJFKKB.CPCIOLPIJDJ(this);
	}
}
