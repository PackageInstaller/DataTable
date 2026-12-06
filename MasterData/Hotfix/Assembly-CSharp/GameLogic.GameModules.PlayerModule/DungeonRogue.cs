using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonRogue : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Rogue);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.RogueDungeon);
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
		success?.Invoke();
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(null, null);
		_ = _nowDungeonContext.IsWin;
		long[] array = new long[3] { -1L, -1L, -1L };
		long[] array2 = new long[3] { -1L, -1L, -1L };
		DCombatTeam combatTeamByID = Singleton<DCombatManager>.Get().GetCombatTeamByID(Singleton<PlayerManager>.Get().Master.UserID);
		if (combatTeamByID != null && combatTeamByID.Members != null)
		{
			for (int i = 0; i < combatTeamByID.Members.Count && i < array.Length; i++)
			{
				array[i] = 0L;
				array2[i] = Singleton<RogueManager>.Get().GetMaxHp(i);
				Member member = combatTeamByID.Members.get_Item(i);
				if (member != null && member.combater != null)
				{
					array[i] = member.combater.Hp;
					array2[i] = member.combater.MaxHp;
				}
			}
		}
		Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, 0);
		MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.RogueDungeon);
		Singleton<RogueManager>.Get().Proto_Rogue_battleFinish(_nowDungeonContext.IsWin ? 1 : 0, _nowDungeonContext.DungeonPassTime, array[0], array[1], array[2], array2[0], array2[1], array2[2], (ProtoData_Rogue_challengeStart__base _challengeBase) =>
		{
			_nowDungeonContext.SetDungeonResult(_challengeBase);
		});
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_dungeonId);
		if (data == null)
		{
			return false;
		}
		bool result = true;
		if (data.preDungeon != "" && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.preDungeon))
		{
			result = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			string value = data.preDungeon.Split('|')[0];
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				Singleton<DungeonDataManager>.Get().GetDungeonName(Convert.ToInt32(value))
			});
		}
		return result;
	}
}
