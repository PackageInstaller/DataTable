using Azur.Gameplay.Dungeon.MultipleComponent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Dungeon;

public class MultiplePlaying : DungeonPlayingBase
{
	private MultiplePlayingData GetMultiplePlayingData
	{
		get
		{
			if (GetPlayingData == null)
			{
				return null;
			}
			return (MultiplePlayingData)GetPlayingData;
		}
	}

	protected override bool OnInit()
	{
		InitComponent();
		return true;
	}

	private void InitComponent()
	{
		AddComponent(EDungeonComponentType.MultipleEnterScene, null);
		AddComponent(EDungeonComponentType.MultipleQuitScene, null);
		AddComponent(EDungeonComponentType.MultipleVoteSkip, null);
		AddComponent(EDungeonComponentType.MultipleStory, null);
		AddComponent(EDungeonComponentType.MultipleEnterScene, null);
		AddComponent(EDungeonComponentType.MultipleChallengeComponent, null);
		AddComponent(EDungeonComponentType.MultipleSettlementComponent, null);
		AddComponent(EDungeonComponentType.MultipleTeamComponent, null);
		AddComponent(EDungeonComponentType.MultipleWorldUnitAppear, null);
		AddComponent(EDungeonComponentType.MultipleCampaignReward, null);
		AddComponent(EDungeonComponentType.MultipleBluePrint, null);
		if (AzurWorld.MultipleDungeonMgr.CheckIsMaterialDungeon())
		{
			AddComponent(EDungeonComponentType.MaterialDungeonSettlement, null);
			AddComponent(EDungeonComponentType.MultipleEnemyGroupBattleWave, null);
		}
		MultipleVoteSkipStepComponent voteSkipStepComponent = GetDungeonComponent(EDungeonComponentType.MultipleVoteSkip) as MultipleVoteSkipStepComponent;
		(GetDungeonComponent(EDungeonComponentType.MultipleStory) as MultipleStoryComponent).Bind(voteSkipStepComponent);
		HeroAllDieInitData heroAllDieInitData = ClassManager.Get<HeroAllDieInitData>();
		heroAllDieInitData.allDieCallback = OnAllDie;
		AddComponent(EDungeonComponentType.HeroAllDieComponent, heroAllDieInitData);
		ClassManager.Free(heroAllDieInitData);
	}

	private void OnAllDie(bool isDie)
	{
		if (GetMultiplePlayingData != null)
		{
			if (isDie && GetMultiplePlayingData.GetStage == PlayingData.EPlayingStage.ERunning)
			{
				GetMultiplePlayingData.SwitchStage(PlayingData.EPlayingStage.EAllDie);
			}
			if (!isDie && GetMultiplePlayingData.GetStage == PlayingData.EPlayingStage.EAllDie)
			{
				GetMultiplePlayingData.SwitchStage(PlayingData.EPlayingStage.ERunning);
			}
		}
	}

	protected override bool OnStart()
	{
		IDungeonComponent dungeonComponent = GetDungeonComponent(EDungeonComponentType.MultipleEnterScene);
		if (dungeonComponent != null)
		{
			MultipleEnterSceneExecuteData multipleEnterSceneExecuteData = ClassManager.Get<MultipleEnterSceneExecuteData>();
			multipleEnterSceneExecuteData.dungeonSceneId = GetMultiplePlayingData.GetDungeonScene().id;
			dungeonComponent.Execute(multipleEnterSceneExecuteData);
		}
		IDungeonComponent dungeonComponent2 = GetDungeonComponent(EDungeonComponentType.MultipleBluePrint);
		if (dungeonComponent2 != null)
		{
			MultipleBluePrintExecuteData multipleBluePrintExecuteData = ClassManager.Get<MultipleBluePrintExecuteData>();
			multipleBluePrintExecuteData.dungeonSceneId = GetMultiplePlayingData.GetDungeonScene().id;
			dungeonComponent2.Execute(multipleBluePrintExecuteData);
			ClassManager.Free(multipleBluePrintExecuteData);
		}
		IDungeonComponent dungeonComponent3 = GetDungeonComponent(EDungeonComponentType.MultipleChallengeComponent);
		if (dungeonComponent3 != null)
		{
			MultipleChallengeExecuteData multipleChallengeExecuteData = ClassManager.Get<MultipleChallengeExecuteData>();
			multipleChallengeExecuteData.dungeonSceneId = GetMultiplePlayingData.GetDungeonScene().id;
			multipleChallengeExecuteData.serverStar = GetMultiplePlayingData.GetDungeonStar;
			dungeonComponent3.Execute(multipleChallengeExecuteData);
			ClassManager.Free(multipleChallengeExecuteData);
		}
		GetDungeonComponent(EDungeonComponentType.MultipleTeamComponent)?.Execute(null);
		GetMultiplePlayingData?.SwitchStage(PlayingData.EPlayingStage.EStart);
		return true;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnResume()
	{
	}

	protected override void OnPause()
	{
	}

	protected override bool OnQuitScene(bool isImmediately)
	{
		if (isImmediately)
		{
			return QuitDungeon();
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_fightTeam_01");
		pageCommonTipParams.confirmCallback = () =>
		{
			StoreManager.GetStore<TeamMatchStore>().CheckNeedQuitTeamWhenExitDungeon();
			QuitDungeon();
		};
		pageCommonTipParams.useStaticBackGround = false;
		GameUtil.ShowCommonTip(pageCommonTipParams);
		return false;
	}

	private bool QuitDungeon()
	{
		IDungeonComponent dungeonComponent = GetDungeonComponent(EDungeonComponentType.MultipleQuitScene);
		if (dungeonComponent == null)
		{
			return false;
		}
		MultipleQuitExecuteData multipleQuitExecuteData = ClassManager.Get<MultipleQuitExecuteData>();
		multipleQuitExecuteData.dungeonSceneId = GetMultiplePlayingData.dungeonId;
		dungeonComponent.Execute(multipleQuitExecuteData);
		ClassManager.Free(multipleQuitExecuteData);
		GetMultiplePlayingData.SwitchStage(PlayingData.EPlayingStage.EEnd);
		return true;
	}

	protected override void OnDispose()
	{
	}
}
