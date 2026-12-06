using Framework.Helper;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.UI;

public class UI_BattleInfo : UIBase
{
	public UILabel label_totalDmg;

	public UILabel label_dps;

	public UILabel label_lastHit;

	private void Update()
	{
		RefreshPanel();
	}

	public void CB_AddEnemy()
	{
		GroupMember groupMember = new GroupMember
		{
			CharacterID = 100401,
			MarkerPos = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray["Monster1"].CachedTrans.position,
			MarkerRot = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray["Monster1"].CachedTrans.rotation
		};
		CharacterGroup.Create("Group_100401", Camp.Blue, new GroupMember[1] { groupMember }, CharacterTag.Zero, null);
	}

	private void RefreshPanel()
	{
		DCombaterAnalysis woodAnalysis = Singleton<DCombatManager>.Get().GetWoodAnalysis();
		if (woodAnalysis != null)
		{
			GLMisc.SetText(label_totalDmg, $"总伤害: {woodAnalysis.totalHurt}");
			GLMisc.SetText(label_dps, $"DPS:{woodAnalysis.dps}");
			GLMisc.SetText(label_lastHit, $"单次伤害:{woodAnalysis.lastHurt}");
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
