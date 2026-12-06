using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonRotation : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Rotation);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.RotationDungeon);
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
		success?.Invoke();
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(success, fail);
		if ((_nowDungeonContext.IsWin ? 2 : 0) != 2)
		{
			fail?.Invoke();
			return;
		}
		if (Singleton<RotateActivityManager>.Get().IsNowRotateDungeonIsUpper())
		{
			Singleton<RotateActivityManager>.Get().UpdateRotationScoreData(isUpper: true);
			Singleton<RotateActivityManager>.Get().BeginLowerBattle();
			MonoSingleton<UITransitionMgr>.Get().ShowFadeOutTip(GLMisc.StringText("RotateDungeonFadeOut"));
			return;
		}
		Singleton<RotateActivityManager>.Get().UpdateRotationScoreData(isUpper: false);
		RotationScoreData rotationScoreData = Singleton<RotateActivityManager>.Get().GetRotationScoreData(isUpper: true);
		RotationScoreData rotationScoreData2 = Singleton<RotateActivityManager>.Get().GetRotationScoreData(isUpper: false);
		int totalScore = rotationScoreData.totalScore;
		int totalScore2 = rotationScoreData2.totalScore;
		GameData_RotationDungeon rotationDungeon = Singleton<RotateActivityManager>.Get().RotationDungeon;
		if (rotationDungeon != null)
		{
			Singleton<RotateActivityManager>.Get().proto_RotationActivity_DungeonEnd(rotationDungeon.ID, totalScore, totalScore2, () =>
			{
				Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
				success?.Invoke();
			});
		}
		else
		{
			Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
			success?.Invoke();
		}
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		return true;
	}
}
