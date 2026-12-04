using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class BaseServiceExecConfigSubMap
{
	public static int GetEnumValue(object field)
	{
		if (field == null)
		{
			return 0;
		}
		BaseServiceExecConfigSub result = BaseServiceExecConfigSub.None;
		switch (field.GetType().Name)
		{
		case "ExecParamAcceptQuest":
			result = BaseServiceExecConfigSub.ExecParamAcceptQuest;
			break;
		case "ExecParamActiveCheckPoint":
			result = BaseServiceExecConfigSub.ExecParamActiveCheckPoint;
			break;
		case "ExecParamAddBuffStack":
			result = BaseServiceExecConfigSub.ExecParamAddBuffStack;
			break;
		case "ExecParamAddCollectionVirtualItem":
			result = BaseServiceExecConfigSub.ExecParamAddCollectionVirtualItem;
			break;
		case "ExecParamAddHp":
			result = BaseServiceExecConfigSub.ExecParamAddHp;
			break;
		case "ExecParamAddItem":
			result = BaseServiceExecConfigSub.ExecParamAddItem;
			break;
		case "ExecParamAddOrRemoveBuff":
			result = BaseServiceExecConfigSub.ExecParamAddOrRemoveBuff;
			break;
		case "ExecParamApplyBehavScript":
			result = BaseServiceExecConfigSub.ExecParamApplyBehavScript;
			break;
		case "ExecParamApplyRoutineAct":
			result = BaseServiceExecConfigSub.ExecParamApplyRoutineAct;
			break;
		case "ExecParamAutoNavigation":
			result = BaseServiceExecConfigSub.ExecParamAutoNavigation;
			break;
		case "ExecParamBattle":
			result = BaseServiceExecConfigSub.ExecParamBattle;
			break;
		case "ExecParamCallElevator":
			result = BaseServiceExecConfigSub.ExecParamCallElevator;
			break;
		case "ExecParamCameraMotion":
			result = BaseServiceExecConfigSub.ExecParamCameraMotion;
			break;
		case "ExecParamCameraShake":
			result = BaseServiceExecConfigSub.ExecParamCameraShake;
			break;
		case "ExecParamCancelDelayService":
			result = BaseServiceExecConfigSub.ExecParamCancelDelayService;
			break;
		case "ExecParamCancelNavigation":
			result = BaseServiceExecConfigSub.ExecParamCancelNavigation;
			break;
		case "ExecParamChangeCurPlayerCamera":
			result = BaseServiceExecConfigSub.ExecParamChangeCurPlayerCamera;
			break;
		case "ExecParamChangeCustomBGM":
			result = BaseServiceExecConfigSub.ExecParamChangeCustomBGM;
			break;
		case "ExecParamChangeEntityActivation":
			result = BaseServiceExecConfigSub.ExecParamChangeEntityActivation;
			break;
		case "ExecParamChangeEntityAsset":
			result = BaseServiceExecConfigSub.ExecParamChangeEntityAsset;
			break;
		case "ExecParamChangeEntityAudio":
			result = BaseServiceExecConfigSub.ExecParamChangeEntityAudio;
			break;
		case "ExecParamChangeEntityRotation":
			result = BaseServiceExecConfigSub.ExecParamChangeEntityRotation;
			break;
		case "ExecParamChangeExecutionCounts":
			result = BaseServiceExecConfigSub.ExecParamChangeExecutionCounts;
			break;
		case "ExecParamChangeInteractType":
			result = BaseServiceExecConfigSub.ExecParamChangeInteractType;
			break;
		case "ExecParamChangeLevelParams":
			result = BaseServiceExecConfigSub.ExecParamChangeLevelParams;
			break;
		case "ExecParamChangeSceneAsset":
			result = BaseServiceExecConfigSub.ExecParamChangeSceneAsset;
			break;
		case "ExecParamChangeSceneEffect":
			result = BaseServiceExecConfigSub.ExecParamChangeSceneEffect;
			break;
		case "ExecParamChangeService":
			result = BaseServiceExecConfigSub.ExecParamChangeService;
			break;
		case "ExecParamChangeUIMapIcon":
			result = BaseServiceExecConfigSub.ExecParamChangeUIMapIcon;
			break;
		case "ExecParamChangeWeather":
			result = BaseServiceExecConfigSub.ExecParamChangeWeather;
			break;
		case "ExecParamCostItem":
			result = BaseServiceExecConfigSub.ExecParamCostItem;
			break;
		case "ExecParamCustomTrigger":
			result = BaseServiceExecConfigSub.ExecParamCustomTrigger;
			break;
		case "ExecParamDrop":
			result = BaseServiceExecConfigSub.ExecParamDrop;
			break;
		case "ExecParamEnableQuickBar":
			result = BaseServiceExecConfigSub.ExecParamEnableQuickBar;
			break;
		case "ExecParamEnableServiceUnit":
			result = BaseServiceExecConfigSub.ExecParamEnableServiceUnit;
			break;
		case "ExecParamFollowHero":
			result = BaseServiceExecConfigSub.ExecParamFollowHero;
			break;
		case "ExecParamGenerateEntity":
			result = BaseServiceExecConfigSub.ExecParamGenerateEntity;
			break;
		case "ExecParamLeaveLevel":
			result = BaseServiceExecConfigSub.ExecParamLeaveLevel;
			break;
		case "ExecParamLinearMoveBySpecifiedDir":
			result = BaseServiceExecConfigSub.ExecParamLinearMoveBySpecifiedDir;
			break;
		case "ExecParamMarkAsTheLatestCheckPoint":
			result = BaseServiceExecConfigSub.ExecParamMarkAsTheLatestCheckPoint;
			break;
		case "ExecParamMeetQuestRequirement":
			result = BaseServiceExecConfigSub.ExecParamMeetQuestRequirement;
			break;
		case "ExecParamPlayEntityAnimation":
			result = BaseServiceExecConfigSub.ExecParamPlayEntityAnimation;
			break;
		case "ExecParamPlayOrStopEntityEffect":
			result = BaseServiceExecConfigSub.ExecParamPlayOrStopEntityEffect;
			break;
		case "ExecParamPlaySmallTheatre":
			result = BaseServiceExecConfigSub.ExecParamPlaySmallTheatre;
			break;
		case "ExecParamPushEntityFourWay":
			result = BaseServiceExecConfigSub.ExecParamPushEntityFourWay;
			break;
		case "ExecParamRefreshPushEntityGrid":
			result = BaseServiceExecConfigSub.ExecParamRefreshPushEntityGrid;
			break;
		case "ExecParamRelationalCalcLevelParams":
			result = BaseServiceExecConfigSub.ExecParamRelationalCalcLevelParams;
			break;
		case "ExecParamRemoveEntity":
			result = BaseServiceExecConfigSub.ExecParamRemoveEntity;
			break;
		case "ExecParamRemovePortableItem":
			result = BaseServiceExecConfigSub.ExecParamRemovePortableItem;
			break;
		case "ExecParamResetEntity":
			result = BaseServiceExecConfigSub.ExecParamResetEntity;
			break;
		case "ExecParamSave":
			result = BaseServiceExecConfigSub.ExecParamSave;
			break;
		case "ExecParamSetObstacleActivation":
			result = BaseServiceExecConfigSub.ExecParamSetObstacleActivation;
			break;
		case "ExecParamShowEntityDescriptionUI":
			result = BaseServiceExecConfigSub.ExecParamShowEntityDescriptionUI;
			break;
		case "ExecParamShowSpeechBubble":
			result = BaseServiceExecConfigSub.ExecParamShowSpeechBubble;
			break;
		case "ExecParamSimulateTrigger":
			result = BaseServiceExecConfigSub.ExecParamSimulateTrigger;
			break;
		case "ExecParamStartGuideBattle":
			result = BaseServiceExecConfigSub.ExecParamStartGuideBattle;
			break;
		case "ExecParamStartItemSubmit":
			result = BaseServiceExecConfigSub.ExecParamStartItemSubmit;
			break;
		case "ExecParamStartMiniGame":
			result = BaseServiceExecConfigSub.ExecParamStartMiniGame;
			break;
		case "ExecParamStartPuzzle":
			result = BaseServiceExecConfigSub.ExecParamStartPuzzle;
			break;
		case "ExecParamStartStoryDialog":
			result = BaseServiceExecConfigSub.ExecParamStartStoryDialog;
			break;
		case "ExecParamSwitchElevatorFloor":
			result = BaseServiceExecConfigSub.ExecParamSwitchElevatorFloor;
			break;
		case "ExecParamTeleport":
			result = BaseServiceExecConfigSub.ExecParamTeleport;
			break;
		case "ExecParamUpdateTimeEnvShow":
			result = BaseServiceExecConfigSub.ExecParamUpdateTimeEnvShow;
			break;
		case "ExecParamUseElevtor":
			result = BaseServiceExecConfigSub.ExecParamUseElevtor;
			break;
		default:
			LogGame.LogError("不支持的类型：" + field.GetType().Name);
			break;
		}
		return (int)result;
	}

	public static ISerializeByteBuf CreateObj(int subClassValue)
	{
		switch (subClassValue)
		{
		case 0:
			return null;
		case 46:
			return new ExecParamAcceptQuest();
		case 1:
			return new ExecParamActiveCheckPoint();
		case 2:
			return new ExecParamAddBuffStack();
		case 64:
			return new ExecParamAddCollectionVirtualItem();
		case 44:
			return new ExecParamAddHp();
		case 41:
			return new ExecParamAddItem();
		case 4:
			return new ExecParamAddOrRemoveBuff();
		case 51:
			return new ExecParamApplyBehavScript();
		case 5:
			return new ExecParamApplyRoutineAct();
		case 6:
			return new ExecParamAutoNavigation();
		case 7:
			return new ExecParamBattle();
		case 8:
			return new ExecParamCallElevator();
		case 9:
			return new ExecParamCameraMotion();
		case 59:
			return new ExecParamCameraShake();
		case 10:
			return new ExecParamCancelDelayService();
		case 11:
			return new ExecParamCancelNavigation();
		case 12:
			return new ExecParamChangeCurPlayerCamera();
		case 13:
			return new ExecParamChangeCustomBGM();
		case 14:
			return new ExecParamChangeEntityActivation();
		case 50:
			return new ExecParamChangeEntityAsset();
		case 47:
			return new ExecParamChangeEntityAudio();
		case 15:
			return new ExecParamChangeEntityRotation();
		case 16:
			return new ExecParamChangeExecutionCounts();
		case 17:
			return new ExecParamChangeInteractType();
		case 18:
			return new ExecParamChangeLevelParams();
		case 53:
			return new ExecParamChangeSceneAsset();
		case 19:
			return new ExecParamChangeSceneEffect();
		case 20:
			return new ExecParamChangeService();
		case 61:
			return new ExecParamChangeUIMapIcon();
		case 21:
			return new ExecParamChangeWeather();
		case 58:
			return new ExecParamCostItem();
		case 54:
			return new ExecParamCustomTrigger();
		case 39:
			return new ExecParamDrop();
		case 42:
			return new ExecParamEnableQuickBar();
		case 22:
			return new ExecParamEnableServiceUnit();
		case 23:
			return new ExecParamFollowHero();
		case 24:
			return new ExecParamGenerateEntity();
		case 48:
			return new ExecParamLeaveLevel();
		case 25:
			return new ExecParamLinearMoveBySpecifiedDir();
		case 65:
			return new ExecParamMarkAsTheLatestCheckPoint();
		case 52:
			return new ExecParamMeetQuestRequirement();
		case 26:
			return new ExecParamPlayEntityAnimation();
		case 43:
			return new ExecParamPlayOrStopEntityEffect();
		case 56:
			return new ExecParamPlaySmallTheatre();
		case 27:
			return new ExecParamPushEntityFourWay();
		case 55:
			return new ExecParamRefreshPushEntityGrid();
		case 28:
			return new ExecParamRelationalCalcLevelParams();
		case 29:
			return new ExecParamRemoveEntity();
		case 62:
			return new ExecParamRemovePortableItem();
		case 30:
			return new ExecParamResetEntity();
		case 49:
			return new ExecParamSave();
		case 31:
			return new ExecParamSetObstacleActivation();
		case 60:
			return new ExecParamShowEntityDescriptionUI();
		case 32:
			return new ExecParamShowSpeechBubble();
		case 33:
			return new ExecParamSimulateTrigger();
		case 63:
			return new ExecParamStartGuideBattle();
		case 40:
			return new ExecParamStartItemSubmit();
		case 45:
			return new ExecParamStartMiniGame();
		case 57:
			return new ExecParamStartPuzzle();
		case 34:
			return new ExecParamStartStoryDialog();
		case 35:
			return new ExecParamSwitchElevatorFloor();
		case 36:
			return new ExecParamTeleport();
		case 37:
			return new ExecParamUpdateTimeEnvShow();
		case 38:
			return new ExecParamUseElevtor();
		default:
			LogGame.LogError($"不支持的Type Enum：{subClassValue}");
			return null;
		}
	}
}
