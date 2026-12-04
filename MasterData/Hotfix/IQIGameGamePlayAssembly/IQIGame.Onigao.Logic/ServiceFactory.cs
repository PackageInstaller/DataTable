using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public sealed class ServiceFactory
{
	public static BaseServiceTrigger CreateTrigger(ServiceTriggerType triggerType)
	{
		BaseServiceTrigger result = null;
		switch (triggerType)
		{
		case ServiceTriggerType.MoveInRange:
			result = ClassPool.Get<TrigMoveInRange>();
			break;
		case ServiceTriggerType.EntityState:
			result = ClassPool.Get<TrigEntityState>();
			break;
		case ServiceTriggerType.SwitchPhysicalArea:
			result = ClassPool.Get<TrigEnterOrLeaveSpeRoom>();
			break;
		case ServiceTriggerType.EnterOrLeaveArea:
			result = ClassPool.Get<TrigEnterOrLeaveArea>();
			break;
		case ServiceTriggerType.EndBattle:
			result = ClassPool.Get<TrigEndBattle>();
			break;
		case ServiceTriggerType.ElevatorArrive:
			result = ClassPool.Get<TrigElevatorArrive>();
			break;
		case ServiceTriggerType.Custom:
			result = ClassPool.Get<TrigCustom>();
			break;
		case ServiceTriggerType.None:
		case ServiceTriggerType.Interact:
		case ServiceTriggerType.UnderAttack:
		case ServiceTriggerType.EntityStopNavigation:
		case ServiceTriggerType.NoServiceTiggeredWhenInteract:
		case ServiceTriggerType.EntityBorn:
		case ServiceTriggerType.TeleportArrive:
		case ServiceTriggerType.EnterRegion:
			result = ClassPool.Get<TrigGeneral>();
			break;
		default:
			LogicLog.LogFatal($"not support Trigger : {triggerType}");
			break;
		}
		return result;
	}

	public static BaseServiceExecution CreateExecution(ServiceExecutionType executionType)
	{
		BaseServiceExecution result = null;
		switch (executionType)
		{
		case ServiceExecutionType.GenerateEntity:
			result = ClassPool.Get<ExecGenerateEntity>();
			break;
		case ServiceExecutionType.RemoveEntity:
			result = ClassPool.Get<ExecRemoveEntity>();
			break;
		case ServiceExecutionType.ShowSpeechBubble:
			result = ClassPool.Get<ExecShowSpeechBubble>();
			break;
		case ServiceExecutionType.Teleport:
			result = ClassPool.Get<ExecTeleport>();
			break;
		case ServiceExecutionType.ChangeExecutionCounts:
			result = ClassPool.Get<ExecChangeExecutionCounts>();
			break;
		case ServiceExecutionType.ChangeService:
			result = ClassPool.Get<ExecChangeService>();
			break;
		case ServiceExecutionType.ChangeLevelParams:
			result = ClassPool.Get<ExecChangeLevelParams>();
			break;
		case ServiceExecutionType.AutoNavigation:
			result = ClassPool.Get<ExecAutoNavigation>();
			break;
		case ServiceExecutionType.EnableServiceUnit:
			result = ClassPool.Get<ExecEnableServiceUnit>();
			break;
		case ServiceExecutionType.Battle:
			result = ClassPool.Get<ExecBattle>();
			break;
		case ServiceExecutionType.FollowHero:
			result = ClassPool.Get<ExecFollowHero>();
			break;
		case ServiceExecutionType.ChangeEntityActivation:
			result = ClassPool.Get<ExecChangeEntityActivation>();
			break;
		case ServiceExecutionType.UseElevtor:
			result = ClassPool.Get<ExecUseElevator>();
			break;
		case ServiceExecutionType.ChangeInteractType:
			result = ClassPool.Get<ExecChangeInteractType>();
			break;
		case ServiceExecutionType.SwitchElevatorFloor:
			result = ClassPool.Get<ExecSwitchElevatorFloor>();
			break;
		case ServiceExecutionType.SetObstacleActivation:
			result = ClassPool.Get<ExecSetObstacleActivation>();
			break;
		case ServiceExecutionType.PlayEntityAnimation:
			result = ClassPool.Get<ExecPlayEntityAnimation>();
			break;
		case ServiceExecutionType.CameraMotion:
			result = ClassPool.Get<ExecStartCameraMotion>();
			break;
		case ServiceExecutionType.UpdateTimeEnvShow:
			result = ClassPool.Get<ExecUpdateTimeEnvShow>();
			break;
		case ServiceExecutionType.ChangeSceneEffect:
			result = ClassPool.Get<ExecChangeSceneEffect>();
			break;
		case ServiceExecutionType.CallElevator:
			result = ClassPool.Get<ExecCallElevator>();
			break;
		case ServiceExecutionType.PushEntityFourWay:
			result = ClassPool.Get<ExecPushEntityFourWay>();
			break;
		case ServiceExecutionType.ResetEntity:
			result = ClassPool.Get<ExecResetEntity>();
			break;
		case ServiceExecutionType.ActiveCheckPoint:
			result = ClassPool.Get<ExecActiveCheckPoint>();
			break;
		case ServiceExecutionType.AddOrRemoveBuff:
			result = ClassPool.Get<ExecAddOrRemoveBuff>();
			break;
		case ServiceExecutionType.AddBuffStack:
			result = ClassPool.Get<ExecAddBuffStack>();
			break;
		case ServiceExecutionType.RelationalCalcLevelParams:
			result = ClassPool.Get<ExecRelationalCalcLevelParams>();
			break;
		case ServiceExecutionType.ChangeCustomBGM:
			result = ClassPool.Get<ExecChangeCustomBGM>();
			break;
		case ServiceExecutionType.StartStoryDialog:
			result = ClassPool.Get<ExecStartStoryDialog>();
			break;
		case ServiceExecutionType.ChangeEntityRotation:
			result = ClassPool.Get<ExecChangeEntityRotation>();
			break;
		case ServiceExecutionType.LinearMoveBySpecifiedDir:
			result = ClassPool.Get<ExecLinearMoveBySpecifiedDir>();
			break;
		case ServiceExecutionType.CancelDelayService:
			result = ClassPool.Get<ExecCancelDelayService>();
			break;
		case ServiceExecutionType.CancelNavigation:
			result = ClassPool.Get<ExecCancelNavigation>();
			break;
		case ServiceExecutionType.ChangeCurPlayerCamera:
			result = ClassPool.Get<ExecChangeCurPlayerCamera>();
			break;
		case ServiceExecutionType.ChangeWeather:
			result = ClassPool.Get<ExecChangeWeather>();
			break;
		case ServiceExecutionType.SimulateTrigger:
			result = ClassPool.Get<ExecSimulateTrigger>();
			break;
		case ServiceExecutionType.StartItemSubmit:
			result = ClassPool.Get<ExecStartItemSubmit>();
			break;
		case ServiceExecutionType.Drop:
			result = ClassPool.Get<ExecDrop>();
			break;
		case ServiceExecutionType.AddItem:
			result = ClassPool.Get<ExecAddItem>();
			break;
		case ServiceExecutionType.EnableQuickBar:
			result = ClassPool.Get<ExecEnableQuickBar>();
			break;
		case ServiceExecutionType.PlayOrStopEntityEffect:
			result = ClassPool.Get<ExecPlayOrStopEntityEffect>();
			break;
		case ServiceExecutionType.AddHp:
			result = ClassPool.Get<ExecAddHp>();
			break;
		case ServiceExecutionType.StartMiniGame:
			result = ClassPool.Get<ExecStartMiniGame>();
			break;
		case ServiceExecutionType.AcceptQuest:
			result = ClassPool.Get<ExecAcceptQuest>();
			break;
		case ServiceExecutionType.ChangeEntityAudio:
			result = ClassPool.Get<ExecChangeEntityAudio>();
			break;
		case ServiceExecutionType.LeaveLevel:
			result = ClassPool.Get<ExecLeaveLevel>();
			break;
		case ServiceExecutionType.Save:
			result = ClassPool.Get<ExecSave>();
			break;
		case ServiceExecutionType.ChangeEntityAsset:
			result = ClassPool.Get<ExecChangeEntityAsset>();
			break;
		case ServiceExecutionType.ApplyBehavScript:
			result = ClassPool.Get<ExecApplyBehavScript>();
			break;
		case ServiceExecutionType.MeetQuestRequirement:
			result = ClassPool.Get<ExecMeetQuestRequirement>();
			break;
		case ServiceExecutionType.ChangeSceneAsset:
			result = ClassPool.Get<ExecChangeSceneAsset>();
			break;
		case ServiceExecutionType.CustomTrigger:
			result = ClassPool.Get<ExecCustomTrigger>();
			break;
		case ServiceExecutionType.RefreshPushEntityGrid:
			result = ClassPool.Get<ExecRefreshPushEntityGrid>();
			break;
		case ServiceExecutionType.PlaySmallTheatre:
			result = ClassPool.Get<ExecPlaySmallTheatre>();
			break;
		case ServiceExecutionType.StartPuzzle:
			result = ClassPool.Get<ExecStartPuzzle>();
			break;
		case ServiceExecutionType.CostItem:
			result = ClassPool.Get<ExecCostItem>();
			break;
		case ServiceExecutionType.CameraShake:
			result = ClassPool.Get<ExecCameraShake>();
			break;
		case ServiceExecutionType.ShowEntityDescriptionUI:
			result = ClassPool.Get<ExecShowEntityDescriptionUI>();
			break;
		case ServiceExecutionType.ChangeUIMapIcon:
			result = ClassPool.Get<ExecChangeUIMapIcon>();
			break;
		case ServiceExecutionType.RemovePortableItem:
			result = ClassPool.Get<ExecRemovePortableItem>();
			break;
		case ServiceExecutionType.StartGuideBattle:
			result = ClassPool.Get<ExecStartGuideBattle>();
			break;
		case ServiceExecutionType.AddCollectionVirtualItem:
			result = ClassPool.Get<ExecAddCollectionVitrualItem>();
			break;
		case ServiceExecutionType.MarkAsTheLatestCheckPoint:
			result = ClassPool.Get<ExecMarkAsTheLatestCheckPoint>();
			break;
		}
		return result;
	}
}
