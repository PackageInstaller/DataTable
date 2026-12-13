using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuideDragHintUIController : UIControllerBase
{
	private enum EState
	{
		Appear,
		Move,
		Hide
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_rTrans;

	[AutoBind("./Rail/HandImage", AutoBindAttribute.InitState.NotInit, false)]
	private CanvasGroup m_handCanvas;

	[AutoBind("./Rail", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_railTrans;

	private float m_railHeight;

	private float m_curTime;

	private EState m_state;

	private const float m_appearTime = 0.5f;

	private const float m_moveTime = 1.5f;

	private const float m_hideTime = 0.3f;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void StartHint(Vector2 _1, Vector2 _1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(transform.parent as RectTransform, _1, uiSceneGroup1Camera, out var localPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(transform.parent as RectTransform, _1, uiSceneGroup1Camera, out var localPoint2);
		m_state = EState.Appear;
		m_curTime = 0f;
		m_rTrans.anchoredPosition = localPoint;
		m_rTrans.sizeDelta = new Vector2(m_rTrans.sizeDelta.x, (localPoint2 - localPoint).magnitude / m_rTrans.localScale.x);
		float num = CalAngle(localPoint, localPoint2);
		num += 90f;
		m_rTrans.localEulerAngles = Vector3.forward * num;
		m_railHeight = m_railTrans.rect.height;
		m_handCanvas.transform.localEulerAngles = -Vector3.forward * num;
		UpdateByState();
	}

	private void Update()
	{
		m_curTime += Time.deltaTime;
		UpdateByState();
	}

	private void UpdateByState()
	{
		if (m_state == EState.Appear)
		{
			float t = Mathf.Clamp01(m_curTime / 0.5f);
			m_handCanvas.alpha = Mathf.Lerp(0.3f, 1f, t);
			m_handCanvas.transform.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, t);
			(m_handCanvas.transform as RectTransform).anchoredPosition = Vector3.up * m_railHeight;
			if (m_curTime >= 0.5f)
			{
				m_curTime -= 0.5f;
				m_state = EState.Move;
				UpdateByState();
			}
		}
		else if (m_state == EState.Move)
		{
			float num = Mathf.Clamp01(m_curTime / 1.5f);
			(m_handCanvas.transform as RectTransform).anchoredPosition = Vector3.Lerp(Vector3.zero, Vector3.up * m_railHeight, 1f - num);
			if (m_curTime >= 1.5f)
			{
				m_curTime -= 1.5f;
				m_state = EState.Hide;
				UpdateByState();
			}
		}
		else if (m_state == EState.Hide)
		{
			float t2 = Mathf.Clamp01(m_curTime / 0.3f);
			m_handCanvas.alpha = Mathf.Lerp(1f, 0f, t2);
			if (m_curTime >= 0.3f)
			{
				m_curTime -= 0.3f;
				m_state = EState.Appear;
				UpdateByState();
			}
		}
	}

	private float CalAngle(Vector3 _1, Vector3 _1)
	{
		Vector3 vector = _1 - _1;
		float num = ((!(Mathf.Abs(vector.x) < float.Epsilon)) ? (Mathf.Atan(vector.y / vector.x) * 57.29578f) : 90f);
		if (vector.y * vector.x < 0f)
		{
			num -= 180f;
		}
		return num;
	}
}
