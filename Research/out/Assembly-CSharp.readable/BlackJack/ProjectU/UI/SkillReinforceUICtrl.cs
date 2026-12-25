using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SkillReinforceUICtrl : UIControllerBase
{
	private CommonUIStateController[] m_pointStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_clickBtn;

	[AutoBind("./PointGroup/ItemPoint0", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_pointState0;

	[AutoBind("./PointGroup/ItemPoint1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_pointState1;

	[AutoBind("./PointGroup/ItemPoint2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_pointState2;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pointStateCtrl = new CommonUIStateController[3] { m_pointState0, m_pointState1, m_pointState2 };
	}

	public void UpdateView(string p1, bool p2)
	{
		m_mainStateCtrl.SetToUIStateExtra(p1, p2);
		List<SkillWrap> list = Singleton<BattleManager>.Instance.ReinforceSkills(BattleStaticVar.ActiveTeamControllerId);
		int num = list?.Count ?? 0;
		BattleTeamBase battleTeamBase = BattleStaticVar.mainBattle._0024LVC(BattleStaticVar.hostTeamControllerId);
		for (int i = 0; i < ConstDefine.ReinforceHeroNum; i++)
		{
			if (num <= i)
			{
				m_pointStateCtrl[i].SetToUIStateExtra("None");
				continue;
			}
			SkillWrap skillWrap = list.get_Item(i);
			if (battleTeamBase._0024lIA(skillWrap.SkillId))
			{
				m_pointStateCtrl[i].SetToUIStateExtra("None");
			}
			else if (battleTeamBase._0024LIA() > 0)
			{
				m_pointStateCtrl[i].SetToUIStateExtra("Cool");
			}
			else
			{
				m_pointStateCtrl[i].SetToUIStateExtra("Using");
			}
		}
	}
}
