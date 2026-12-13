using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePlayerReinforceInfoCtrl : UIControllerBase
{
	private PlayerTeamBattleFormationInfo.ReInforceItem m_reinforceItem;

	private bool m_needShowTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./ImageHero", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_imageHero;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_coolDownText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickBtn.onClick.AddListener(OnClick);
	}

	public void InitInfo(PlayerTeamBattleFormationInfo.ReInforceItem _1, bool _1 = true)
	{
		m_reinforceItem = _1;
		m_needShowTime = _1;
		if (m_reinforceItem == null)
		{
			m_stateCtrl.SetToUIStateExtra("None");
			return;
		}
		m_imageHero.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(m_reinforceItem.m_charId, m_reinforceItem.m_skinId));
		m_stateCtrl.SetToUIStateExtra("Hero");
	}

	public void UpdateInfo(ControllerId _1)
	{
		if (m_reinforceItem == null)
		{
			return;
		}
		bool flag = BattleStaticVar.mainBattle._0024VXA();
		if (BattleStaticVar.isInPrepareState && _1 != BattleStaticVar.hostTeamControllerId && !flag)
		{
			m_stateCtrl.SetToUIStateExtra("None");
			return;
		}
		BattleTeamBase battleTeamBase = BattleStaticVar.mainBattle._0024IqC(_1);
		if (battleTeamBase._0024ZiA(m_reinforceItem.m_skillId))
		{
			m_stateCtrl.SetToUIStateExtra("Cool");
			return;
		}
		int num = battleTeamBase._0024aIA();
		if (num > 0)
		{
			if (m_needShowTime)
			{
				m_coolDownText.SetTextSafely(num);
				m_stateCtrl.SetToUIStateExtra("Num");
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Cool");
			}
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Hero");
		}
	}

	public void SetButtonInteractable(bool _1)
	{
		m_clickBtn.interactable = _1;
	}

	private void OnClick()
	{
		if (m_reinforceItem != null)
		{
			CommonReinforceSkillDescUITask.StartUITask(m_reinforceItem.m_skillId, m_reinforceItem.m_charId, m_reinforceItem.m_skinId, m_reinforceItem.m_star);
		}
	}
}
