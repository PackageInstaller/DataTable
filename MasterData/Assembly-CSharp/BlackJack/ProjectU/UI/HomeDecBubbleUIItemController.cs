using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeDecBubbleUIItemController : UIControllerBase
{
	public Vector3 m_lastposition;

	public float m_lerptimer;

	private static float s_FarScale = 0.82f;

	public HomeSceneCustsomizeObjectInfo m_objInfo;

	public HomeSceneCustsomizePosType PosType;

	private HomeSceneActorBase m_owner;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public event Action<HomeDecBubbleUIItemController> OnActionClick;

	public void ShowView(HomeSceneCustsomizeObjectInfo p1, HomeSceneCustsomizePosType p2, HomeSceneActorBase p3)
	{
		m_objInfo = p1;
		m_owner = p3;
		PosType = p2;
	}

	public void Tick(float p1, Camera p2)
	{
		UpdateRectTransform(p1, p2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (OnActionClick != null)
		{
			OnActionClick(this);
		}
	}

	public void UpdateRectTransform(float p1, Camera p2)
	{
		if (m_owner == null || m_owner.HudRoot() == null)
		{
			return;
		}
		Vector3 vector;
		if (p1 != 0f)
		{
			float num = 0.02f;
			float num2 = 0.001f;
			if (m_lerptimer > 0f)
			{
				float sqrMagnitude = (m_lastposition - m_owner.HudRoot().position).sqrMagnitude;
				if (sqrMagnitude > num2)
				{
					if (sqrMagnitude > num)
					{
						m_lerptimer = 0.2f;
					}
					vector = Vector3.Lerp(m_lastposition, m_owner.HudRoot().position, 0.2f);
					m_lerptimer -= p1;
				}
				else
				{
					m_lerptimer = 0f;
					vector = m_owner.HudRoot().position;
				}
			}
			else
			{
				vector = m_lastposition;
				Vector3 vector2 = m_lastposition - m_owner.HudRoot().position;
				vector2.x = (vector2.z = 0f);
				if (vector2.sqrMagnitude > num)
				{
					m_lerptimer = 0.2f;
				}
			}
		}
		else
		{
			vector = m_owner.HudRoot().position;
		}
		m_lastposition = vector;
		Vector3 position = p2.WorldToViewportPoint(vector);
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			Vector3 vector3 = componentInParent.ViewportToWorldPoint(position);
			if (Vector3.SqrMagnitude(gameObject.transform.position - vector3) > 1E-05f)
			{
				gameObject.transform.position = vector3;
			}
			if (Math.Abs(vector3.z) > 7f)
			{
				gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, new Vector3(s_FarScale, s_FarScale, 1f), 0.1f);
			}
			else
			{
				gameObject.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, Vector3.one, 0.1f);
			}
		}
	}
}
