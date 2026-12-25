using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateActorSlotUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIconImage;

	[AutoBind("./Frame", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headFrameImage;

	private int m_actorId;

	private bool m_isEmpty;

	private bool m_isCooperate;

	public int actorId => m_actorId;

	public bool isEmpty => m_isEmpty;

	public bool isCooperate => m_isCooperate;

	private event Action<int> m_iconImageBtnClickEvent;

	public void SetCooperateSlot(bool p1)
	{
		m_isCooperate = p1;
	}

	public void SetActor(int p1)
	{
		m_actorId = p1;
		m_mainStateCtrl.SetToUIStateExtra(m_isCooperate ? "CooperateNormal" : "Normal");
		UIUtility.SetSmallHeadIcon(m_headIconImage, m_headFrameImage, p1);
		m_isEmpty = false;
	}

	public void SetActorNormal(int p1)
	{
		m_actorId = p1;
		m_mainStateCtrl = gameObject.GetComponent<CommonUIStateController>();
		m_mainStateCtrl.SetToUIStateExtra("Normal");
		UIUtility.SetSmallHeadIcon(m_headIconImage, m_headFrameImage, p1);
		m_isEmpty = false;
	}

	public void SetEmptyNormal()
	{
		m_isEmpty = true;
		m_mainStateCtrl = gameObject.GetComponent<CommonUIStateController>();
		m_mainStateCtrl.SetToUIStateExtra("Empty");
		m_actorId = 0;
	}

	public void AddClickCbToIcon(Action<int> p1)
	{
		Button button = ((null != m_headIconImage) ? m_headIconImage.gameObject.GetComponent<Button>() : null);
		if (null == button && null != m_headIconImage)
		{
			button = m_headIconImage.gameObject.AddComponent<Button>();
			button.onClick.AddListener(OnIconImageBtnClick);
		}
		else if (null != button)
		{
			button.onClick.RemoveListener(OnIconImageBtnClick);
			button.onClick.AddListener(OnIconImageBtnClick);
		}
		m_iconImageBtnClickEvent -= p1;
		m_iconImageBtnClickEvent += p1;
	}

	private void OnIconImageBtnClick()
	{
		if (m_iconImageBtnClickEvent != null)
		{
			m_iconImageBtnClickEvent(m_actorId);
		}
	}

	public void SetEmpty()
	{
		m_isEmpty = true;
		m_mainStateCtrl.SetToUIStateExtra(m_isCooperate ? "CooperateEmpty" : "Empty");
		m_actorId = 0;
	}
}
