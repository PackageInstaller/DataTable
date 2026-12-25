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

	public void UpdateInfo(bool p1, int p2, int p3)
	{
		m_isSlotUnlock = p1;
		m_slotId = p3;
		if (p1)
		{
			IFaBaoActor faBaoActor = GameStaticVar.gamePlayer._0024YtD(p2);
			if (faBaoActor == null)
			{
				m_faBaoSkillUIState.SetToUIStateExtra("Empty");
				return;
			}
			m_faBaoSkillUIState.SetToUIStateExtra("Normal");
			m_skillIcon.sprite = null;
			faBaoActor._0024SOC(out var p4, out var p5);
			if (p4 != null)
			{
				m_skillIcon.sprite = AssetUtility.GetSprite(p4.Icon);
			}
			if (p5 != null)
			{
				m_costValueText.text = p5.SkillEnergyCost.ToString();
			}
		}
		else
		{
			m_faBaoSkillUIState.SetToUIStateExtra("Lock");
		}
	}

	public void UpdateInfoForFaBaoChallenge(BattleActorFaBao p1)
	{
		m_faBaoSkillUIState.SetToUIStateExtra("Normal");
		m_skillIcon.sprite = null;
		ConfigDataSkillInfo skillInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1._0024Hj()).GetLevelInfo(p1._0024hj().CurLevel.Level).SkillInfo;
		if (skillInfo != null)
		{
			m_skillIcon.sprite = AssetUtility.GetSprite(skillInfo.Icon);
		}
		m_fabaoActor = p1;
		p1._0024iKC()._0024SOC(out var _, out var p3);
		m_costValueText.text = p3.SkillEnergyCost.ToString();
		m_fabaoSkill = p1._0024piC(skillInfo.ID);
	}

	private void OnFabaoClick()
	{
		if (BattleHelper._0024fVb())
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
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Shb(configDataFaBaoCarryInfo.UnLockTipStrKey));
		}
	}

	private void OnFaBaoClickForFaBaoChallenge()
	{
		if (BattleHelper._0024fVb())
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
