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

	public void Show(int _1, TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		if (_1 == null)
		{
			Hide();
			return;
		}
		m_isShowing = true;
		gameObject.SetActiveSafely(_1: true);
		m_descCtrl?.Show(_1, _1);
		RefreshIdentifyButton(_1);
	}

	public void Refresh(int _1, TaiWuXiShuaiCricketInfo _1)
	{
		if (m_isShowing)
		{
			if (_1 == null)
			{
				Hide();
				return;
			}
			m_descCtrl?.Show(_1, null);
			RefreshIdentifyButton(_1);
		}
	}

	public void Hide()
	{
		m_isShowing = false;
		m_descCtrl?.DeSpawnSpine();
		gameObject.SetActiveSafely(_1: false);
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

	private void RefreshIdentifyButton(TaiWuXiShuaiCricketInfo _1)
	{
		ConfigDataTaiWuXiShuaiIdentifyInfo configDataTaiWuXiShuaiIdentifyInfo = TaiWuXiShuaiViewDataUtility.FindIdentifyConfig(_1);
		bool flag = _1 != null && _1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal && !_1.Identified && configDataTaiWuXiShuaiIdentifyInfo != null;
		string text;
		if (_1 != null && _1.Identified)
		{
			text = "Done";
		}
		else
		{
			text = (flag ? "Normal" : "Gray");
		}
		SetState(m_identifyButtonState, text);
		m_identifyCostText.SetTextSafely(flag ? configDataTaiWuXiShuaiIdentifyInfo.CostItemCount : 0);
		if (!(m_sellPriceText == null))
		{
			int cricketSellPrice = TaiWuXiShuaiViewDataUtility.GetCricketSellPrice(_1);
			m_sellPriceText.SetTextSafely(cricketSellPrice.ToString());
		}
	}

	private static void SetState(CommonUIStateController _1, string _1)
	{
		if (!(_1 == null) && !string.IsNullOrEmpty(_1) && _1.GetUIStateDescByName(_1) != null)
		{
			_1.SetToUIStateExtra(_1);
		}
	}
}
