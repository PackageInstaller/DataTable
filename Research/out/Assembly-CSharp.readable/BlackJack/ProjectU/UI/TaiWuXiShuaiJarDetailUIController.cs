using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiJarDetailUIController : UIControllerBase
{
	public Action ActionOnClose;

	private const string StateNormal = "Normal";

	private const string StateGray = "Gray";

	private const string StateDone = "Done";

	private bool m_isShowing;

	private TaiWuXiShuaiDescUICtrl m_descCtrl;

	[AutoBind("./CommonDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_commonDetailRoot;

	[AutoBind("./CommonDetailRoot/DescPanel/SellButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sellButton;

	[AutoBind("./CommonDetailRoot/DescPanel/IdentifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_identifyButton;

	[AutoBind("./CommonDetailRoot/DescPanel/IdentifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_identifyButtonState;

	[AutoBind("./CommonDetailRoot/DescPanel/IdentifyButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_identifyCostText;

	[AutoBind("./CommonDetailRoot/DescPanel/Detail/TopGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sellPriceText;

	public void Show(int p1, TaiWuXiShuaiCricketInfo p2, GameObject p3)
	{
		if (p2 == null)
		{
			Hide();
			return;
		}
		m_isShowing = true;
		gameObject.SetActiveSafely(p2: true);
		m_descCtrl?.Show(p2, p3);
		RefreshIdentifyButton(p2);
	}

	public void Refresh(int p1, TaiWuXiShuaiCricketInfo p2)
	{
		if (m_isShowing)
		{
			if (p2 == null)
			{
				Hide();
				return;
			}
			m_descCtrl?.Show(p2, null);
			RefreshIdentifyButton(p2);
		}
	}

	public void Hide()
	{
		m_isShowing = false;
		m_descCtrl?.DeSpawnSpine();
		gameObject.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		ActionOnClose = null;
		if (m_descCtrl != null)
		{
			m_descCtrl.ActionOnClose = null;
			m_descCtrl.DeSpawnSpine();
			m_descCtrl.Clear();
		}
		m_isShowing = false;
		base.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_commonDetailRoot != null)
		{
			m_descCtrl = m_commonDetailRoot.GetComponent<TaiWuXiShuaiDescUICtrl>();
			if (m_descCtrl == null)
			{
				m_descCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiDescUICtrl>(m_commonDetailRoot);
			}
			if (m_descCtrl != null)
			{
				m_descCtrl.ActionOnClose = OnDescClose;
			}
		}
		Hide();
	}

	private void OnDescClose()
	{
		Hide();
		ActionOnClose?.Invoke();
	}

	private void RefreshIdentifyButton(TaiWuXiShuaiCricketInfo p1)
	{
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = TaiWuXiShuaiViewDataUtility.FindIdentifyConfig(p1);
		bool flag = p1 != null && p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal && !p1.Identified && configDataTaiWuXiShuaiIdentifyInfo != null;
		string p2;
		if (p1 != null && p1.Identified)
		{
			p2 = "Done";
		}
		else
		{
			p2 = (flag ? "Normal" : "Gray");
		}
		SetState(m_identifyButtonState, p2);
		m_identifyCostText.SetTextSafely(flag ? configDataTaiWuXiShuaiIdentifyInfo.CostItemCount : 0);
		if (!(m_sellPriceText == null))
		{
			int cricketSellPrice = TaiWuXiShuaiViewDataUtility.GetCricketSellPrice(p1);
			m_sellPriceText.SetTextSafely(cricketSellPrice.ToString());
		}
	}

	private static void SetState(CommonUIStateController p1, string p2)
	{
		if (!(p1 == null) && !string.IsNullOrEmpty(p2) && p1.GetUIStateDescByName(p2) != null)
		{
			p1.SetToUIStateExtra(p2);
		}
	}
}
