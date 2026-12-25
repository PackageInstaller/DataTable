using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiJarSlotUIController : UIControllerBase
{
	public Action<int> ActionOnClick;

	private const string StateNormal = "Normal";

	private const string StateEmpty = "Empty";

	private const string StateEmpty02 = "Empty_02";

	private int m_slotIndex;

	private TaiWuXiShuaiCricketItemUIController m_cricketItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	[AutoBind("./NameGroup/Group/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameGroup/Group/Quality", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityState;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectImage;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	public void SetSlotIndex(int p1)
	{
		m_slotIndex = p1;
	}

	public void Refresh(TaiWuXiShuaiJarPanelState p1, TaiWuXiShuaiCricketInfo p2, bool p3)
	{
		bool flag = p2 != null;
		string p4;
		if (flag)
		{
			p4 = "Normal";
		}
		else
		{
			p4 = ((p1 == TaiWuXiShuaiJarPanelState.BattleSave) ? "Empty" : "Empty_02");
		}
		SetState(m_state, p4);
		if (m_selectImage != null)
		{
			m_selectImage.SetActiveSafely(p3);
		}
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.Refresh(p2);
		}
		if (m_nameText != null)
		{
			m_nameText.text = (flag ? TaiWuXiShuaiUIUtility.GetCricketName(p2) : string.Empty);
		}
		if ((m_qualityState != null) & flag)
		{
			SetState(m_qualityState, TaiWuXiShuaiUIUtility.GetCricketQualityStateName(p2.Grade));
		}
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
		}
		if (m_cricketItemCtrl != null)
		{
			m_cricketItemCtrl.ActionOnClick = null;
			m_cricketItemCtrl.Clear();
		}
		ActionOnClick = null;
		base.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button != null)
		{
			m_button.onClick.AddListener(OnButtonClick);
		}
		if (m_itemRoot != null)
		{
			m_cricketItemCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiCricketItemUIController>(m_itemRoot);
			if (m_cricketItemCtrl != null)
			{
				m_cricketItemCtrl.ActionOnClick = OnCricketItemClick;
			}
		}
	}

	private void OnButtonClick()
	{
		ActionOnClick?.Invoke(m_slotIndex);
	}

	private void OnCricketItemClick(TaiWuXiShuaiCricketInfo p1, GameObject p2)
	{
		ActionOnClick?.Invoke(m_slotIndex);
	}

	private static void SetState(CommonUIStateController p1, string p2)
	{
		if (!(p1 == null) && !string.IsNullOrEmpty(p2) && p1.GetUIStateDescByName(p2) != null)
		{
			p1.SetToUIStateExtra(p2);
		}
	}
}
