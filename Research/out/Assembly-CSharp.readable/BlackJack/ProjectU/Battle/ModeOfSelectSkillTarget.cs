using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectSkillTarget : ModeBase
{
	public override void Process(BattleModeHandler p1, Grid2D p2)
	{
		List<BattleGridInfo4Select> list = p1.CastSkillInfo._0024juC(p1.ActionActor._0024Wub());
		int num = list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2));
		if (num != -1 && list.get_Item(num).m_selectable)
		{
			if (BattleHelper._0024iVb(p1.CastSkillInfo))
			{
				p1.SetUIState2SelectSkillSecondTarget(p2);
			}
			else
			{
				PrepareCastSkill(p1, p2);
			}
		}
		else if (p1.ActionActor.IsNeedExtraMove && (p1.CastSkillInfo is ActorSkillExchangePosition || p1.CastSkillInfo is ActorSkillTraction || p1.CastSkillInfo is ActorSkillAttachBufToMeAndTarget))
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p2, p2: true);
			if (actor != null)
			{
				p1.SetUIState2SelectNormalActor(actor);
			}
			else
			{
				p1.SetUIState2Default();
			}
		}
		else
		{
			if (BattleHelper._0024iVb(p1.CastSkillInfo))
			{
				return;
			}
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(p2, p2: true);
			if ((actor2 != null && !p1.ActionActor._0024lub(actor2)) || (actor2 != null && !actor2.IsVisible))
			{
				return;
			}
			if (IsSelectActor(p1, actor2, list, ref p2))
			{
				Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(p1: true, p2);
				if (actor2.BattleActor != null && !p1.ActionActor._0024Kub(actor2))
				{
					if (TeamUtility.IsEnemyTeamNpcActorId(actor2.ActorId) || TeamUtility.IsEnemyTeamPlayerActorId(actor2.ActorId))
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ImmuneEnemySelectTip);
					}
				}
				else
				{
					PrepareCastSkill(p1, p2);
				}
			}
			else
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1.CastSkillInfo._0024wtC());
				if (num != -1 && configDataSkillInfo != null && configDataSkillInfo.SkillEffectType == SkillEffectType.SkillEffectType_Damage && actor2 != null && (TeamUtility.IsEnemyTeamNpcActorId(actor2.ActorId) || TeamUtility.IsEnemyTeamPlayerActorId(actor2.ActorId)) && !p1.ActionActor._0024Kub(actor2))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ImmuneEnemySelectTip);
				}
			}
		}
	}

	private void PrepareCastSkill(BattleModeHandler p1, Grid2D p2)
	{
		if (p1.CastSkillInfo is ActorSkillTeleport)
		{
			p1.SetUIState2TeleportPosition(p2);
		}
		else
		{
			p1.SetUIState2ConfirmSkill(p2);
		}
	}

	protected bool IsSelectActor(BattleModeHandler p1, BattleActorInfo p2, List<BattleGridInfo4Select> p3, ref Grid2D p4)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p2 == null)
		{
			return false;
		}
		if (p3 == null || p3.Count == 0)
		{
			return false;
		}
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.curBattle._0024SWA(p4);
		if (battleGrid == null)
		{
			return false;
		}
		bool result = false;
		if (p1.CastSkillInfo._0024uCA())
		{
			if (p3.Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && battleGridInfo4Select.m_battleGrid != null && Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2.Location)))
			{
				result = true;
			}
		}
		else if (p2.CharacterInfo.IsGiantism)
		{
			List<BattleGrid> list = new List<BattleGrid>();
			if (battleGrid._0024NH())
			{
				list.Add(battleGrid);
				list.AddRange(battleGrid._0024LH());
			}
			if (battleGrid._0024kH())
			{
				BattleGrid battleGrid2 = battleGrid._0024KH();
				list.Add(battleGrid2);
				list.AddRange(battleGrid2._0024LH());
			}
			Grid2D rawLocation = p1.ActionActor.RawLocation;
			int num = int.MaxValue;
			foreach (BattleGrid item in list)
			{
				Grid2D gridLocation = item._0024DH();
				if (p3.Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && battleGridInfo4Select.m_battleGrid != null && Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), gridLocation)))
				{
					int num2 = Grid2D._0024gFb(gridLocation, rawLocation);
					if (num2 < num)
					{
						num = num2;
						p4 = gridLocation;
						result = true;
					}
				}
			}
		}
		return result;
	}
}
