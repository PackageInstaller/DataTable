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

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataDivineWeaponEnhanceUnitLevelInfo _1, ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
	{
		if (_1 == null)
		{
			m_oldTipCtrl.SetActiveSafely(_1: false);
		}
		else
		{
			m_oldTipCtrl.SetActiveSafely(_1: true);
			m_oldTipCtrl.ShowItem(_1);
		}
		m_newTipCtrl.ShowItem(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_oldTipCtrl = GameObjectUtility.AddControllerToGameObject<ArtifactUpgradeTipIconUIController>(m_slot1);
		m_newTipCtrl = GameObjectUtility.AddControllerToGameObject<ArtifactUpgradeTipIconUIController>(m_slot2);
	}
}
