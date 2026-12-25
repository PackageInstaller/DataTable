using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuUnrealSeaRoleItemController : UIControllerBase
{
	private RectTransform m_rectTransform;

	private int m_roleId;

	[AutoBind("./Fx", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_arriveEffectRoot;

	public RectTransform RectTransform
	{
		get
		{
			if (m_rectTransform == null)
			{
				m_rectTransform = transform as RectTransform;
			}
			return m_rectTransform;
		}
	}

	public bool IsVisible
	{
		get
		{
			if (gameObject != null)
			{
				return gameObject.activeSelf;
			}
			return false;
		}
	}

	public int RoleId
	{
		get
		{
			return m_roleId;
		}
		set
		{
			m_roleId = value;
		}
	}

	public void SetVisible(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			StopArriveEffect();
		}
	}

	public void SetLocalPosition(Vector3 p1)
	{
		RectTransform rectTransform = RectTransform;
		if (!(rectTransform == null))
		{
			rectTransform.localPosition = p1;
		}
	}

	public void PlayArriveEffect()
	{
		if (m_arriveEffectRoot != null)
		{
			m_arriveEffectRoot.SetActiveSafely(p2: true);
		}
		if (m_arriveEffectRoot != null)
		{
			m_arriveEffectRoot.SetActiveSafely(p2: false);
			m_arriveEffectRoot.SetActiveSafely(p2: true);
		}
	}

	public void StopArriveEffect()
	{
		if (m_arriveEffectRoot != null)
		{
			m_arriveEffectRoot.SetActiveSafely(p2: false);
		}
	}

	private void Awake()
	{
		m_rectTransform = transform as RectTransform;
		StopArriveEffect();
	}
}
