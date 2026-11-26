using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BroadCastItem : MonoBehaviour
{
	public Transform node;

	public RectTransform layout;

	public LText src;

	public LText target;

	public LText action;

	public LImage img;

	public bool crossFade;

	public float width = 24.5f;

	public float posY = -23f;

	public float spacing = 10f;

	public float crossFadeTime = 0.5f;

	private float m_curCrossFadeTime = 0.5f;

	private float m_aplha = 1f;

	private void Update()
	{
		if (crossFade)
		{
			m_curCrossFadeTime -= TimeManager.localDeltaTime;
			float a = Mathf.Lerp(m_aplha, 0f, 1f - m_curCrossFadeTime / crossFadeTime);
			ChangeAlpha(a);
			if (m_curCrossFadeTime <= 0f)
			{
				crossFade = false;
			}
		}
	}

	private void ChangeAlpha(float a)
	{
		Color color = src.color;
		color.a = a;
		src.color = color;
		color = target.color;
		color.a = a;
		target.color = color;
		color = action.color;
		color.a = a;
		action.color = color;
		color = img.color;
		color.a = a;
		img.color = color;
	}

	public void SetActive(bool b)
	{
		if (b)
		{
			node.localPosition = Vector3.zero;
		}
		if (!b)
		{
			node.localPosition = new Vector3(114514f, 810f, 0f);
		}
	}
}
