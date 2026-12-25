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

	public void Show(SimulationGameUtil.EmotionSpawnInfo p1, float p2)
	{
		m_income = p1.Income;
		m_remainingTime = p2;
		IsActive = true;
		if (m_incomeText != null)
		{
			m_incomeText.text = "+" + m_income;
		}
		ConfigDataSimulationGameGiftHeadInfo configDataSimulationGameGiftHeadInfo = ((p1.GiftHeadId == 0) ? null : ConfigDataLoader.Instance.GetConfigDataSimulationGameGiftHeadInfo(p1.GiftHeadId));
		string p3 = SimulationGameUtil.EmotionSpawnInfo.GetEmotionStateName(p1.Type);
		if (configDataSimulationGameGiftHeadInfo != null)
		{
			p3 = "Head";
			m_giftHeadIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataSimulationGameGiftHeadInfo.HeadIcon));
		}
		m_tipState.SetToUIStateExtra(p3);
		m_panelState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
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

	public void OnUpdate(float p1)
	{
	}
}
