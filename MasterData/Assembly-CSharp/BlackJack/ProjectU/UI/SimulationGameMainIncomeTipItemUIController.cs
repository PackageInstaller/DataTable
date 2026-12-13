using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameMainIncomeTipItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipState;

	[AutoBind("./Root/IconGroup/Image4/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_giftHeadIcon;

	[AutoBind("./Root/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_incomeText;

	private int m_income;

	private float m_remainingTime;

	public bool IsActive { get; private set; }

	public event Action<SimulationGameMainIncomeTipItemUIController> EventOnHide;

	public void Show(SimulationGameUtil.EmotionSpawnInfo _1, float _1)
	{
		m_income = _1.Income;
		m_remainingTime = _1;
		IsActive = true;
		if (m_incomeText != null)
		{
			m_incomeText.text = "+" + m_income;
		}
		ConfigDataSimulationGameGiftHeadInfo configDataSimulationGameGiftHeadInfo = ((_1.GiftHeadId == 0) ? null : ConfigDataLoader.Instance.GetConfigDataSimulationGameGiftHeadInfo(_1.GiftHeadId));
		string text = SimulationGameUtil.EmotionSpawnInfo.GetEmotionStateName(_1.Type);
		if (configDataSimulationGameGiftHeadInfo != null)
		{
			text = "Head";
			m_giftHeadIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataSimulationGameGiftHeadInfo.HeadIcon));
		}
		m_tipState.SetToUIStateExtra(text);
		m_panelState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			Hide();
		});
	}

	public void Hide()
	{
		if (IsActive)
		{
			IsActive = false;
			if (EventOnHide != null)
			{
				EventOnHide(this);
			}
		}
	}

	public void OnUpdate(float _1)
	{
	}
}
