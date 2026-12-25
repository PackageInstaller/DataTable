using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelTalismanSlotUIController : UIControllerBase
{
	private SixXuanXuTalismanSlotViewData m_viewData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./UnLockAni", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateUnLockAniCtrl;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_icon;

	public event Action<SixXuanXuLevelTalismanSlotUIController, SixXuanXuTalismanSlotViewData> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public override void Clear()
	{
		SetButtonClickListener("m_button", null);
		EventOnClick = null;
		base.Clear();
	}

	public void UpdateView(SixXuanXuTalismanSlotViewData p1)
	{
		m_viewData = p1;
		gameObject.SetActiveSafely(p1 != null);
		if (p1 != null)
		{
			ConfigDataSixXuanXuTalismanInfo talismanConfig = p1.TalismanConfig;
			bool flag = talismanConfig != null;
			string p2;
			if (p1.IsUnlocked)
			{
				p2 = (flag ? GetQualityStateName(talismanConfig.Rarity) : "None");
			}
			else
			{
				p2 = "Lock";
			}
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra(p2);
			}
			m_titleText.SetTextSafely(flag ? talismanConfig.Name : string.Empty);
			m_icon.SetSpriteSafely(flag ? talismanConfig.Icon : string.Empty);
		}
	}

	public void SetUnlockPrepareState()
	{
		if (m_viewData != null)
		{
			if (m_stateCtrl != null)
			{
				m_stateCtrl.SetToUIStateExtra("Lock");
			}
			m_titleText.SetTextSafely(string.Empty);
			m_icon.SetSpriteSafely(string.Empty);
		}
	}

	public UIPlayingEffectInfo GetUnlockUIPlayingEffectInfo()
	{
		if (m_stateUnLockAniCtrl == null || !gameObject.activeInHierarchy)
		{
			return null;
		}
		string text = "UnLockAni";
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return new UIPlayingEffectInfo(m_stateUnLockAniCtrl, text, p3: false, p4: true);
	}

	private static string GetQualityStateName(Rarity p1)
	{
		switch (p1)
		{
		case Rarity.Rarity_SR:
			return "SR";
		case Rarity.Rarity_SSR:
		case Rarity.Rarity_LLR:
			return "SSR";
		default:
			return "R";
		}
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (m_viewData != null && EventOnClick != null)
		{
			EventOnClick(this, m_viewData);
		}
	}
}
