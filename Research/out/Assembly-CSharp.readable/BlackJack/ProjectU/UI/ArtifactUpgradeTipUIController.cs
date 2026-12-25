using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactUpgradeTipUIController : UIControllerBase
{
	private ArtifactUpgradeTipIconUIController m_oldTipCtrl;

	private ArtifactUpgradeTipIconUIController m_newTipCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./TipsGroup/Detail/Slot1/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_slot1;

	[AutoBind("./TipsGroup/Detail/Slot2/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_slot2;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataDivineWeaponEnhanceUnitLevelInfo p1, ConfigDataDivineWeaponEnhanceUnitLevelInfo p2)
	{
		if (p1 == null)
		{
			m_oldTipCtrl.SetActiveSafely(p2: false);
		}
		else
		{
			m_oldTipCtrl.SetActiveSafely(p2: true);
			m_oldTipCtrl.ShowItem(p1);
		}
		m_newTipCtrl.ShowItem(p2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_oldTipCtrl = GameObjectUtility.AddControllerToGameObject<ArtifactUpgradeTipIconUIController>(m_slot1);
		m_newTipCtrl = GameObjectUtility.AddControllerToGameObject<ArtifactUpgradeTipIconUIController>(m_slot2);
	}
}
