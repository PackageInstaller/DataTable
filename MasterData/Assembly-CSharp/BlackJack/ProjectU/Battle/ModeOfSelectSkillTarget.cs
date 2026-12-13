using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class ModeOfSelectSkillTarget : ModeBase
{
	public override void Process(BattleModeHandler _1, Grid2D _1)
	{
		List<BattleGridInfo4Select> list = _1.CastSkillInfo._0024jtC(_1.ActionActor._0024pTb());
		int num = list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), _1));
		if (num != -1 && list.get_Item(num).m_selectable)
		{
			if (BattleHelper._0024Avb(_1.CastSkillInfo))
			{
				_1.SetUIState2SelectSkillSecondTarget(_1);
			}
			else
			{
				PrepareCastSkill(_1, _1);
			}
		}
		else if (_1.ActionActor.IsNeedExtraMove && (_1.CastSkillInfo is ActorSkillExchangePosition || _1.CastSkillInfo is ActorSkillTraction || _1.CastSkillInfo is ActorSkillAttachBufToMeAndTarget))
		{
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
			if (actor != null)
			{
				_1.SetUIState2SelectNormalActor(actor);
			}
			else
			{
				_1.SetUIState2Default();
			}
		}
		else
		{
			if (BattleHelper._0024Avb(_1.CastSkillInfo))
			{
				return;
			}
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(_1, _1: true);
			if ((actor2 != null && !_1.ActionActor._0024DTb(actor2)) || (actor2 != null && !actor2.IsVisible))
			{
				return;
			}
			if (IsSelectActor(_1, actor2, list, ref _1))
			{
				Singleton<BattleSceneGridManager>.Instance.ShowOrHideClickGrid(_1: true, _1);
				if (actor2.BattleActor != null && !_1.ActionActor._0024dTb(actor2))
				{
					if (TeamUtility.IsEnemyTeamNpcActorId(actor2.ActorId) || TeamUtility.IsEnemyTeamPlayerActorId(actor2.ActorId))
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ImmuneEnemySelectTip);
					}
				}
				else
				{
					PrepareCastSkill(_1, _1);
				}
			}
			else
			{
				ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1.CastSkillInfo._0024XsC());
				if (num != -1 && configDataSkillInfo != null && configDataSkillInfo.SkillEffectType == SkillEffectType.SkillEffectType_Damage && actor2 != null && (TeamUtility.IsEnemyTeamNpcActorId(actor2.ActorId) || TeamUtility.IsEnemyTeamPlayerActorId(actor2.ActorId)) && !_1.ActionActor._0024dTb(actor2))
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ImmuneEnemySelectTip);
				}
			}
		}
	}

	private void PrepareCastSkill(BattleModeHandler _1, Grid2D _1)
	{
		if (_1.CastSkillInfo is ActorSkillTeleport)
		{
			_1.SetUIState2TeleportPosition(_1);
		}
		else
		{
			_1.SetUIState2ConfirmSkill(_1);
		}
	}

	protected bool IsSelectActor(BattleModeHandler _1, BattleActorInfo _1, List<BattleGridInfo4Select> _1, ref Grid2D _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null || _1.Count == 0)
		{
			return false;
		}
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.curBattle._0024YwA(_1);
		if (battleGrid == null)
		{
			return false;
		}
		bool result = false;
		if (_1.CastSkillInfo._0024pCA())
		{
			if (_1.Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && battleGridInfo4Select.m_battleGrid != null && Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), _1.Location)))
			{
				result = true;
			}
		}
		else if (_1.CharacterInfo.IsGiantism)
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
			Grid2D rawLocation = _1.ActionActor.RawLocation;
			int num = int.MaxValue;
			foreach (BattleGrid item in list)
			{
				Grid2D gridLocation = item._0024DH();
				if (_1.Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && battleGridInfo4Select.m_battleGrid != null && Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), gridLocation)))
				{
					int num2 = Grid2D._0024afb(gridLocation, rawLocation);
					if (num2 < num)
					{
						num = num2;
						_1 = gridLocation;
						result = true;
					}
				}
			}
		}
		return result;
	}
}
