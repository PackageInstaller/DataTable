using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFormationFaBaoGroupItemUIController : UIControllerBase
{
	protected bool m_isSlotUnlock;

	protected int m_slotId;

	public BattleFaBaoSkillDescItemUIController m_fabaoDesUI;

	public BattleActorFaBao m_fabaoActor;

	public ISkill m_fabaoSkill;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_faBaoSkillUIState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_faBaoBtn;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_skillIcon;

	[AutoBind("./NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_costValueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_faBaoBtn.onClick.AddListener(OnFabaoClick);
	}

	public void UpdateInfo(bool _1, int _1, int _1)
	{
		m_isSlotUnlock = _1;
		m_slotId = _1;
		if (_1)
		{
			IFaBaoActor faBaoActor = GameStaticVar.gamePlayer._0024GnD(_1);
			if (faBaoActor == null)
			{
				m_faBaoSkillUIState.SetToUIStateExtra("Empty");
				return;
			}
			m_faBaoSkillUIState.SetToUIStateExtra("Normal");
			m_skillIcon.sprite = null;
			faBaoActor._0024XjC(out var _2, out var _3);
			if (_2 != null)
			{
				m_skillIcon.sprite = AssetUtility.GetSprite(_2.Icon);
			}
			if (_3 != null)
			{
				m_costValueText.text = _3.SkillEnergyCost.ToString();
			}
		}
		else
		{
			m_faBaoSkillUIState.SetToUIStateExtra("Lock");
		}
	}

	public void UpdateInfoForFaBaoChallenge(BattleActorFaBao _1)
	{
		m_faBaoSkillUIState.SetToUIStateExtra("Normal");
		m_skillIcon.sprite = null;
		ConfigDataSkillInfo skillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1._0024Hj()).GetLevelInfo(_1._0024hj().CurLevel.Level).SkillInfo;
		if (skillInfo != null)
		{
			m_skillIcon.sprite = AssetUtility.GetSprite(skillInfo.Icon);
		}
		m_fabaoActor = _1;
		_1._0024ofC()._0024XjC(out var _, out var _3);
		m_costValueText.text = _3.SkillEnergyCost.ToString();
		m_fabaoSkill = _1._0024XCC(skillInfo.ID);
	}

	private void OnFabaoClick()
	{
		if (BattleHelper._0024tUb())
		{
			OnFaBaoClickForFaBaoChallenge();
			return;
		}
		if (m_isSlotUnlock)
		{
			BattleFaBaoEquipUITask.StartTask();
			return;
		}
		ConfigDataFaBaoCarryInfo configDataFaBaoCarryInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoCarryInfo(m_slotId);
		if (configDataFaBaoCarryInfo != null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024kGb(configDataFaBaoCarryInfo.UnLockTipStrKey));
		}
	}

	private void OnFaBaoClickForFaBaoChallenge()
	{
		if (BattleHelper._0024tUb())
		{
			if (!m_fabaoDesUI)
			{
				BattleFormationFaBaoGroupUIController componentInParent = GetComponentInParent<BattleFormationFaBaoGroupUIController>();
				m_fabaoDesUI = BattleFaBaoSkillDescItemUIController.Create(componentInParent.m_fabaoDesDummy);
				m_fabaoDesUI.m_closeSelfUI.AddSelfUIFromRoot(m_faBaoBtn.gameObject);
			}
			if (!m_fabaoDesUI.m_closeSelfUI.m_isOpen)
			{
				m_fabaoDesUI.OpenUI(m_fabaoActor, m_fabaoSkill);
			}
		}
	}
}
