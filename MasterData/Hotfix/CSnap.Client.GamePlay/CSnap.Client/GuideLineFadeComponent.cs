using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(LineRenderer))]
public class GuideLineFadeComponent : MonoBehaviour
{
	private Material m_Material;

	private static readonly int m_MainColor = Shader.PropertyToID("_MainColor");

	private static readonly int m_SubColor = Shader.PropertyToID("_SubColor");

	private bool isShow = true;

	private float currentAlpha = 1f;

	private float time;

	private void Awake()
	{
		m_Material = GetComponent<LineRenderer>().material;
	}

	public void SetShow(bool show)
	{
		if (isShow != show)
		{
			time = 0f;
		}
		isShow = show;
		if (isShow)
		{
			currentAlpha = 1f;
			SetAlpha(currentAlpha);
		}
	}

	private void Update()
	{
		if (!isShow && (!(currentAlpha <= 0f) || isShow))
		{
			time += Time.deltaTime;
			currentAlpha = Mathf.Lerp(1f, 0f, time);
			SetAlpha(currentAlpha);
		}
	}

	public void SetAlpha(float alpha)
	{
		Color color = m_Material.GetColor(m_MainColor);
		color.a = alpha;
		m_Material.SetColor(m_MainColor, color);
		color = m_Material.GetColor(m_SubColor);
		color.a = alpha;
		m_Material.SetColor(m_SubColor, color);
	}
}
