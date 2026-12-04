using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetLevelLogic : INetServerModule
{
	public class NotifyEnter : MessageNotify
	{
		private EnterLevelPOD level;

		public NotifyEnter(EnterLevelPOD level)
		{
			this.level = level;
		}

		public override int GetMessageId()
		{
			return 1002019;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002019;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(level);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyEnter { ");
			stringBuilder.Append("level=");
			stringBuilder.Append(level);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReadyToStartResult : MessageResult
	{
		public ReadyToStartResult(Task<ReadyToStartResult> future)
			: base(future)
		{
		}

		public ReadyToStartResult(int code)
			: base(code)
		{
		}

		public new ReadyToStartResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReadyToStartResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002020;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002020;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_ReadyToStartResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStart : MessageNotify
	{
		public override int GetMessageId()
		{
			return 1002021;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002021;
			sendPackage.StartWrite();
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyStart { ");
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyLeave : MessageNotify
	{
		private int outRegionCid;

		private int outPortalMcid;

		private int anotherLevelCid;

		public NotifyLeave(int outRegionCid, int outPortalMcid, int anotherLevelCid)
		{
			this.outRegionCid = outRegionCid;
			this.outPortalMcid = outPortalMcid;
			this.anotherLevelCid = anotherLevelCid;
		}

		public override int GetMessageId()
		{
			return 1002022;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002022;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(outRegionCid);
			outputStream.Write_int(outPortalMcid);
			outputStream.Write_int(anotherLevelCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyLeave { ");
			stringBuilder.Append("outRegionCid=");
			stringBuilder.Append(outRegionCid);
			stringBuilder.Append(", outPortalMcid=");
			stringBuilder.Append(outPortalMcid);
			stringBuilder.Append(", anotherLevelCid=");
			stringBuilder.Append(anotherLevelCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class EnterRegionResult : MessageResult
	{
		private int regionCid;

		private int portalId;

		public EnterRegionResult(Task<EnterRegionResult> future)
			: base(future)
		{
		}

		public EnterRegionResult(int code)
			: base(code)
		{
		}

		public new EnterRegionResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal EnterRegionResult(int code, int regionCid, int portalId)
		{
			base.code = code;
			this.regionCid = regionCid;
			this.portalId = portalId;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<EnterRegionResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002023;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002023;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(regionCid);
			outputStream.Write_int(portalId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_EnterRegionResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", portalId=");
			stringBuilder.Append(portalId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyEnterRegion : MessageNotify
	{
		private LevelRegionPOD region;

		public NotifyEnterRegion(LevelRegionPOD region)
		{
			this.region = region;
		}

		public override int GetMessageId()
		{
			return 1002024;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002024;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(region);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyEnterRegion { ");
			stringBuilder.Append("region=");
			stringBuilder.Append(region);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifySyncMove : MessageNotify
	{
		private LevelMoveReason reason;

		private int entityId;

		private LevelEntityType entityType;

		private float x;

		private float y;

		private float z;

		private List<float> targetPosList;

		private float speedRatio;

		private byte dirType;

		public NotifySyncMove(LevelMoveReason reason, int entityId, LevelEntityType entityType, float x, float y, float z, List<float> targetPosList, float speedRatio, byte dirType)
		{
			this.reason = reason;
			this.entityId = entityId;
			this.entityType = entityType;
			this.x = x;
			this.y = y;
			this.z = z;
			this.targetPosList = ((targetPosList == null) ? null : new List<float>(targetPosList));
			this.speedRatio = speedRatio;
			this.dirType = dirType;
		}

		public override int GetMessageId()
		{
			return 1002025;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002025;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_byte((sbyte)reason);
			outputStream.Write_int(entityId);
			outputStream.Write_byte((sbyte)entityType);
			outputStream.Write_float(x);
			outputStream.Write_float(y);
			outputStream.Write_float(z);
			outputStream.Write_list_float(targetPosList);
			outputStream.Write_float(speedRatio);
			outputStream.Write_ubyte(dirType);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifySyncMove { ");
			stringBuilder.Append("reason=");
			stringBuilder.Append(reason);
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", entityType=");
			stringBuilder.Append(entityType);
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			stringBuilder.Append(", targetPosList=");
			stringBuilder.Append(ListExtensions.ToString(targetPosList));
			stringBuilder.Append(", speedRatio=");
			stringBuilder.Append(speedRatio);
			stringBuilder.Append(", dirType=");
			stringBuilder.Append(dirType);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdateEntities : MessageNotify
	{
		private List<LevelEntityPOD> modifiedList;

		private List<int> removedList;

		private LevelEntityShowHideAction showHideAction;

		private bool stopMoveAndSyncPos;

		public UpdateEntities(List<LevelEntityPOD> modifiedList, List<int> removedList, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos)
		{
			this.modifiedList = ((modifiedList == null) ? null : new List<LevelEntityPOD>(modifiedList));
			this.removedList = ((removedList == null) ? null : new List<int>(removedList));
			this.showHideAction = showHideAction;
			this.stopMoveAndSyncPos = stopMoveAndSyncPos;
		}

		public override int GetMessageId()
		{
			return 1002026;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002026;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_pod(modifiedList);
			outputStream.Write_list_int(removedList);
			outputStream.Write_byte((sbyte)showHideAction);
			outputStream.Write_boolean(stopMoveAndSyncPos);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_UpdateEntities { ");
			stringBuilder.Append("modifiedList=");
			stringBuilder.Append(ListExtensions.ToString(modifiedList));
			stringBuilder.Append(", removedList=");
			stringBuilder.Append(ListExtensions.ToString(removedList));
			stringBuilder.Append(", showHideAction=");
			stringBuilder.Append(showHideAction);
			stringBuilder.Append(", stopMoveAndSyncPos=");
			stringBuilder.Append(stopMoveAndSyncPos);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class InteractResult : MessageResult
	{
		private bool anyExecDone;

		public InteractResult(Task<InteractResult> future)
			: base(future)
		{
		}

		public InteractResult(int code)
			: base(code)
		{
		}

		public new InteractResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal InteractResult(int code, bool anyExecDone)
		{
			base.code = code;
			this.anyExecDone = anyExecDone;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<InteractResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002027;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002027;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_boolean(anyExecDone);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_InteractResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", anyExecDone=");
			stringBuilder.Append(anyExecDone);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LeaveResult : MessageResult
	{
		public LeaveResult(Task<LeaveResult> future)
			: base(future)
		{
		}

		public LeaveResult(int code)
			: base(code)
		{
		}

		public new LeaveResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<LeaveResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002028;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002028;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_LeaveResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class JumpResult : MessageResult
	{
		private float x;

		private float y;

		private float z;

		public JumpResult(Task<JumpResult> future)
			: base(future)
		{
		}

		public JumpResult(int code)
			: base(code)
		{
		}

		public new JumpResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal JumpResult(int code, float x, float y, float z)
		{
			base.code = code;
			this.x = x;
			this.y = y;
			this.z = z;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<JumpResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002029;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002029;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_float(x);
			outputStream.Write_float(y);
			outputStream.Write_float(z);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_JumpResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyBattleSettlement : MessageNotify
	{
		private BattleSettlementPOD settlementPOD;

		public NotifyBattleSettlement(BattleSettlementPOD settlementPOD)
		{
			this.settlementPOD = settlementPOD;
		}

		public override int GetMessageId()
		{
			return 1002030;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002030;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(settlementPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyBattleSettlement { ");
			stringBuilder.Append("settlementPOD=");
			stringBuilder.Append(settlementPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyShowSpeechBubble : MessageNotify
	{
		private List<int> entityIds;

		private int bubbleGroupId;

		private List<int> validBubbleIds;

		public NotifyShowSpeechBubble(List<int> entityIds, int bubbleGroupId, List<int> validBubbleIds)
		{
			this.entityIds = ((entityIds == null) ? null : new List<int>(entityIds));
			this.bubbleGroupId = bubbleGroupId;
			this.validBubbleIds = ((validBubbleIds == null) ? null : new List<int>(validBubbleIds));
		}

		public override int GetMessageId()
		{
			return 1002031;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002031;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(entityIds);
			outputStream.Write_int(bubbleGroupId);
			outputStream.Write_list_int(validBubbleIds);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyShowSpeechBubble { ");
			stringBuilder.Append("entityIds=");
			stringBuilder.Append(ListExtensions.ToString(entityIds));
			stringBuilder.Append(", bubbleGroupId=");
			stringBuilder.Append(bubbleGroupId);
			stringBuilder.Append(", validBubbleIds=");
			stringBuilder.Append(ListExtensions.ToString(validBubbleIds));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdateEntityActivation : MessageNotify
	{
		private List<int> entityIdList;

		private bool isActive;

		private int animActionId;

		private bool isSetRotation;

		private int rotationY;

		public UpdateEntityActivation(List<int> entityIdList, bool isActive, int animActionId, bool isSetRotation, int rotationY)
		{
			this.entityIdList = ((entityIdList == null) ? null : new List<int>(entityIdList));
			this.isActive = isActive;
			this.animActionId = animActionId;
			this.isSetRotation = isSetRotation;
			this.rotationY = rotationY;
		}

		public override int GetMessageId()
		{
			return 1002032;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002032;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(entityIdList);
			outputStream.Write_boolean(isActive);
			outputStream.Write_int(animActionId);
			outputStream.Write_boolean(isSetRotation);
			outputStream.Write_int(rotationY);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_UpdateEntityActivation { ");
			stringBuilder.Append("entityIdList=");
			stringBuilder.Append(ListExtensions.ToString(entityIdList));
			stringBuilder.Append(", isActive=");
			stringBuilder.Append(isActive);
			stringBuilder.Append(", animActionId=");
			stringBuilder.Append(animActionId);
			stringBuilder.Append(", isSetRotation=");
			stringBuilder.Append(isSetRotation);
			stringBuilder.Append(", rotationY=");
			stringBuilder.Append(rotationY);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyActivateElevator : MessageNotify
	{
		private int elevatorEntityId;

		private int targetFloor;

		private bool isRidingMode;

		private bool isMoveState;

		public NotifyActivateElevator(int elevatorEntityId, int targetFloor, bool isRidingMode, bool isMoveState)
		{
			this.elevatorEntityId = elevatorEntityId;
			this.targetFloor = targetFloor;
			this.isRidingMode = isRidingMode;
			this.isMoveState = isMoveState;
		}

		public override int GetMessageId()
		{
			return 1002033;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002033;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(elevatorEntityId);
			outputStream.Write_int(targetFloor);
			outputStream.Write_boolean(isRidingMode);
			outputStream.Write_boolean(isMoveState);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyActivateElevator { ");
			stringBuilder.Append("elevatorEntityId=");
			stringBuilder.Append(elevatorEntityId);
			stringBuilder.Append(", targetFloor=");
			stringBuilder.Append(targetFloor);
			stringBuilder.Append(", isRidingMode=");
			stringBuilder.Append(isRidingMode);
			stringBuilder.Append(", isMoveState=");
			stringBuilder.Append(isMoveState);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStartCameraMotion : MessageNotify
	{
		private int levelScreenSwitchCid;

		public NotifyStartCameraMotion(int levelScreenSwitchCid)
		{
			this.levelScreenSwitchCid = levelScreenSwitchCid;
		}

		public override int GetMessageId()
		{
			return 1002034;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002034;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(levelScreenSwitchCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyStartCameraMotion { ");
			stringBuilder.Append("levelScreenSwitchCid=");
			stringBuilder.Append(levelScreenSwitchCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyEntityObstacleChange : MessageNotify
	{
		private List<int> entityIds;

		private bool isObstacleActive;

		public NotifyEntityObstacleChange(List<int> entityIds, bool isObstacleActive)
		{
			this.entityIds = ((entityIds == null) ? null : new List<int>(entityIds));
			this.isObstacleActive = isObstacleActive;
		}

		public override int GetMessageId()
		{
			return 1002035;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002035;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(entityIds);
			outputStream.Write_boolean(isObstacleActive);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyEntityObstacleChange { ");
			stringBuilder.Append("entityIds=");
			stringBuilder.Append(ListExtensions.ToString(entityIds));
			stringBuilder.Append(", isObstacleActive=");
			stringBuilder.Append(isObstacleActive);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPlayEntityAnimAction : MessageNotify
	{
		private List<int> entityIds;

		private int actionId;

		private bool isOneTime;

		public NotifyPlayEntityAnimAction(List<int> entityIds, int actionId, bool isOneTime)
		{
			this.entityIds = ((entityIds == null) ? null : new List<int>(entityIds));
			this.actionId = actionId;
			this.isOneTime = isOneTime;
		}

		public override int GetMessageId()
		{
			return 1002036;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002036;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(entityIds);
			outputStream.Write_int(actionId);
			outputStream.Write_boolean(isOneTime);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyPlayEntityAnimAction { ");
			stringBuilder.Append("entityIds=");
			stringBuilder.Append(ListExtensions.ToString(entityIds));
			stringBuilder.Append(", actionId=");
			stringBuilder.Append(actionId);
			stringBuilder.Append(", isOneTime=");
			stringBuilder.Append(isOneTime);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyLevelTimeShowChange : MessageNotify
	{
		private int timeHour;

		public NotifyLevelTimeShowChange(int timeHour)
		{
			this.timeHour = timeHour;
		}

		public override int GetMessageId()
		{
			return 1002037;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002037;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(timeHour);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyLevelTimeShowChange { ");
			stringBuilder.Append("timeHour=");
			stringBuilder.Append(timeHour);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChangeSceneEffect : MessageNotify
	{
		private int entityId;

		private int sceneEffectId;

		private bool isAdd;

		public NotifyChangeSceneEffect(int entityId, int sceneEffectId, bool isAdd)
		{
			this.entityId = entityId;
			this.sceneEffectId = sceneEffectId;
			this.isAdd = isAdd;
		}

		public override int GetMessageId()
		{
			return 1002038;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002038;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(entityId);
			outputStream.Write_int(sceneEffectId);
			outputStream.Write_boolean(isAdd);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyChangeSceneEffect { ");
			stringBuilder.Append("entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", sceneEffectId=");
			stringBuilder.Append(sceneEffectId);
			stringBuilder.Append(", isAdd=");
			stringBuilder.Append(isAdd);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdateEntityRotationY : MessageNotify
	{
		private int entityId;

		private LevelEntityType entityType;

		private int rotationY;

		private bool isInstantly;

		public UpdateEntityRotationY(int entityId, LevelEntityType entityType, int rotationY, bool isInstantly)
		{
			this.entityId = entityId;
			this.entityType = entityType;
			this.rotationY = rotationY;
			this.isInstantly = isInstantly;
		}

		public override int GetMessageId()
		{
			return 1002039;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002039;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(entityId);
			outputStream.Write_byte((sbyte)entityType);
			outputStream.Write_int(rotationY);
			outputStream.Write_boolean(isInstantly);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_UpdateEntityRotationY { ");
			stringBuilder.Append("entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", entityType=");
			stringBuilder.Append(entityType);
			stringBuilder.Append(", rotationY=");
			stringBuilder.Append(rotationY);
			stringBuilder.Append(", isInstantly=");
			stringBuilder.Append(isInstantly);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyActiveCheckPoint : MessageNotify
	{
		private int entityId;

		private bool isActive;

		public NotifyActiveCheckPoint(int entityId, bool isActive)
		{
			this.entityId = entityId;
			this.isActive = isActive;
		}

		public override int GetMessageId()
		{
			return 1002040;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002040;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(entityId);
			outputStream.Write_boolean(isActive);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyActiveCheckPoint { ");
			stringBuilder.Append("entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", isActive=");
			stringBuilder.Append(isActive);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyBuffChange : MessageNotify
	{
		private List<LevelBuffChangePOD> changes;

		public NotifyBuffChange(List<LevelBuffChangePOD> changes)
		{
			this.changes = ((changes == null) ? null : new List<LevelBuffChangePOD>(changes));
		}

		public override int GetMessageId()
		{
			return 1002041;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002041;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_pod(changes);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyBuffChange { ");
			stringBuilder.Append("changes=");
			stringBuilder.Append(ListExtensions.ToString(changes));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyCustomBgmChange : MessageNotify
	{
		private int bgmAudioCid;

		public NotifyCustomBgmChange(int bgmAudioCid)
		{
			this.bgmAudioCid = bgmAudioCid;
		}

		public override int GetMessageId()
		{
			return 1002042;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002042;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(bgmAudioCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyCustomBgmChange { ");
			stringBuilder.Append("bgmAudioCid=");
			stringBuilder.Append(bgmAudioCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStartStoryDialog : MessageNotify
	{
		private int cid;

		private int jumpCid;

		private int entityId;

		public NotifyStartStoryDialog(int cid, int jumpCid, int entityId)
		{
			this.cid = cid;
			this.jumpCid = jumpCid;
			this.entityId = entityId;
		}

		public override int GetMessageId()
		{
			return 1002043;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002043;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(cid);
			outputStream.Write_int(jumpCid);
			outputStream.Write_int(entityId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyStartStoryDialog { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", jumpCid=");
			stringBuilder.Append(jumpCid);
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RepoStoryDialogSelectionResult : MessageResult
	{
		public RepoStoryDialogSelectionResult(Task<RepoStoryDialogSelectionResult> future)
			: base(future)
		{
		}

		public RepoStoryDialogSelectionResult(int code)
			: base(code)
		{
		}

		public new RepoStoryDialogSelectionResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RepoStoryDialogSelectionResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002044;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002044;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_RepoStoryDialogSelectionResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChangeLevelParam : MessageNotify
	{
		private int key;

		private int value;

		public NotifyChangeLevelParam(int key, int value)
		{
			this.key = key;
			this.value = value;
		}

		public override int GetMessageId()
		{
			return 1002045;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002045;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(key);
			outputStream.Write_int(value);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyChangeLevelParam { ");
			stringBuilder.Append("key=");
			stringBuilder.Append(key);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyHeroFollowerChange : MessageNotify
	{
		private int id;

		public NotifyHeroFollowerChange(int id)
		{
			this.id = id;
		}

		public override int GetMessageId()
		{
			return 1002046;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002046;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(id);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyHeroFollowerChange { ");
			stringBuilder.Append("id=");
			stringBuilder.Append(id);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChangePlayerCamera : MessageNotify
	{
		private int cameraCid;

		public NotifyChangePlayerCamera(int cameraCid)
		{
			this.cameraCid = cameraCid;
		}

		public override int GetMessageId()
		{
			return 1002047;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002047;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cameraCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyChangePlayerCamera { ");
			stringBuilder.Append("cameraCid=");
			stringBuilder.Append(cameraCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChangeWeather : MessageNotify
	{
		private int id;

		private int weatherType;

		public NotifyChangeWeather(int id, int weatherType)
		{
			this.id = id;
			this.weatherType = weatherType;
		}

		public override int GetMessageId()
		{
			return 1002048;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002048;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(id);
			outputStream.Write_int(weatherType);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyChangeWeather { ");
			stringBuilder.Append("id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", weatherType=");
			stringBuilder.Append(weatherType);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetMapEntitiesResult : MessageResult
	{
		private List<LevelEntityMapPOD> entities;

		public GetMapEntitiesResult(Task<GetMapEntitiesResult> future)
			: base(future)
		{
		}

		public GetMapEntitiesResult(int code)
			: base(code)
		{
		}

		public new GetMapEntitiesResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetMapEntitiesResult(int code, List<LevelEntityMapPOD> entities)
		{
			base.code = code;
			this.entities = ((entities == null) ? null : new List<LevelEntityMapPOD>(entities));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetMapEntitiesResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002049;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002049;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(entities);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_GetMapEntitiesResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", entities=");
			stringBuilder.Append(ListExtensions.ToString(entities));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdateEntityAlert : MessageNotify
	{
		private int entityId;

		private int targetEntityId;

		private int alertValue;

		public UpdateEntityAlert(int entityId, int targetEntityId, int alertValue)
		{
			this.entityId = entityId;
			this.targetEntityId = targetEntityId;
			this.alertValue = alertValue;
		}

		public override int GetMessageId()
		{
			return 1002050;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002050;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(entityId);
			outputStream.Write_int(targetEntityId);
			outputStream.Write_int(alertValue);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_UpdateEntityAlert { ");
			stringBuilder.Append("entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", targetEntityId=");
			stringBuilder.Append(targetEntityId);
			stringBuilder.Append(", alertValue=");
			stringBuilder.Append(alertValue);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdateHeroCarrier : MessageNotify
	{
		private int heroEntityId;

		private int entityId;

		private bool forbiddenMove;

		private bool isRemoved;

		public UpdateHeroCarrier(int heroEntityId, int entityId, bool forbiddenMove, bool isRemoved)
		{
			this.heroEntityId = heroEntityId;
			this.entityId = entityId;
			this.forbiddenMove = forbiddenMove;
			this.isRemoved = isRemoved;
		}

		public override int GetMessageId()
		{
			return 1002051;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002051;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(heroEntityId);
			outputStream.Write_int(entityId);
			outputStream.Write_boolean(forbiddenMove);
			outputStream.Write_boolean(isRemoved);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_UpdateHeroCarrier { ");
			stringBuilder.Append("heroEntityId=");
			stringBuilder.Append(heroEntityId);
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", forbiddenMove=");
			stringBuilder.Append(forbiddenMove);
			stringBuilder.Append(", isRemoved=");
			stringBuilder.Append(isRemoved);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyLeaderHeroChanged : MessageNotify
	{
		private int heroEntityId;

		private LevelHeroPOD leaderHeroPOD;

		private int dirEuler;

		public NotifyLeaderHeroChanged(int heroEntityId, LevelHeroPOD leaderHeroPOD, int dirEuler)
		{
			this.heroEntityId = heroEntityId;
			this.leaderHeroPOD = leaderHeroPOD;
			this.dirEuler = dirEuler;
		}

		public override int GetMessageId()
		{
			return 1002052;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002052;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(heroEntityId);
			outputStream.Write_pod(leaderHeroPOD);
			outputStream.Write_int(dirEuler);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyLeaderHeroChanged { ");
			stringBuilder.Append("heroEntityId=");
			stringBuilder.Append(heroEntityId);
			stringBuilder.Append(", leaderHeroPOD=");
			stringBuilder.Append(leaderHeroPOD);
			stringBuilder.Append(", dirEuler=");
			stringBuilder.Append(dirEuler);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStartItemSubmit : MessageNotify
	{
		private int itemSubmitCid;

		public NotifyStartItemSubmit(int itemSubmitCid)
		{
			this.itemSubmitCid = itemSubmitCid;
		}

		public override int GetMessageId()
		{
			return 1002053;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002053;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(itemSubmitCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyStartItemSubmit { ");
			stringBuilder.Append("itemSubmitCid=");
			stringBuilder.Append(itemSubmitCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ConfirmItemSubmitResult : MessageResult
	{
		private bool isPass;

		public ConfirmItemSubmitResult(Task<ConfirmItemSubmitResult> future)
			: base(future)
		{
		}

		public ConfirmItemSubmitResult(int code)
			: base(code)
		{
		}

		public new ConfirmItemSubmitResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ConfirmItemSubmitResult(int code, bool isPass)
		{
			base.code = code;
			this.isPass = isPass;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ConfirmItemSubmitResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002054;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002054;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_boolean(isPass);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_ConfirmItemSubmitResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", isPass=");
			stringBuilder.Append(isPass);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class AcceptQuestResult : MessageResult
	{
		public AcceptQuestResult(Task<AcceptQuestResult> future)
			: base(future)
		{
		}

		public AcceptQuestResult(int code)
			: base(code)
		{
		}

		public new AcceptQuestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<AcceptQuestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002055;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002055;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_AcceptQuestResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyDrop : MessageNotify
	{
		private int srcEntityId;

		private List<ItemShowPOD> items;

		public NotifyDrop(int srcEntityId, List<ItemShowPOD> items)
		{
			this.srcEntityId = srcEntityId;
			this.items = ((items == null) ? null : new List<ItemShowPOD>(items));
		}

		public override int GetMessageId()
		{
			return 1002056;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002056;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(srcEntityId);
			outputStream.Write_list_pod(items);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyDrop { ");
			stringBuilder.Append("srcEntityId=");
			stringBuilder.Append(srcEntityId);
			stringBuilder.Append(", items=");
			stringBuilder.Append(ListExtensions.ToString(items));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyClearHeroBuff : MessageNotify
	{
		private long pid;

		private long heroId;

		private bool isForceClearAll;

		public NotifyClearHeroBuff(long pid, long heroId, bool isForceClearAll)
		{
			this.pid = pid;
			this.heroId = heroId;
			this.isForceClearAll = isForceClearAll;
		}

		public override int GetMessageId()
		{
			return 1002057;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002057;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_long(pid);
			outputStream.Write_long(heroId);
			outputStream.Write_boolean(isForceClearAll);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyClearHeroBuff { ");
			stringBuilder.Append("pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", heroId=");
			stringBuilder.Append(heroId);
			stringBuilder.Append(", isForceClearAll=");
			stringBuilder.Append(isForceClearAll);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyTeamWipe : MessageNotify
	{
		private long pid;

		private long leaderHeroId;

		public NotifyTeamWipe(long pid, long leaderHeroId)
		{
			this.pid = pid;
			this.leaderHeroId = leaderHeroId;
		}

		public override int GetMessageId()
		{
			return 1002058;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002058;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_long(pid);
			outputStream.Write_long(leaderHeroId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyTeamWipe { ");
			stringBuilder.Append("pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", leaderHeroId=");
			stringBuilder.Append(leaderHeroId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyHeroesAttr : MessageNotify
	{
		private long pid;

		private List<LevelHeroAttrSyncPOD> heroAttrs;

		private AttrChangeReason reason;

		public NotifyHeroesAttr(long pid, List<LevelHeroAttrSyncPOD> heroAttrs, AttrChangeReason reason)
		{
			this.pid = pid;
			this.heroAttrs = ((heroAttrs == null) ? null : new List<LevelHeroAttrSyncPOD>(heroAttrs));
			this.reason = reason;
		}

		public override int GetMessageId()
		{
			return 1002059;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002059;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_long(pid);
			outputStream.Write_list_pod(heroAttrs);
			outputStream.Write_byte((sbyte)reason);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyHeroesAttr { ");
			stringBuilder.Append("pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", heroAttrs=");
			stringBuilder.Append(ListExtensions.ToString(heroAttrs));
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPlayOrStopEntityEffect : MessageNotify
	{
		private int singleEntityId;

		private List<int> multiEntityIds;

		private int effectResCid;

		private int bindPointCid;

		private bool isAdd;

		public NotifyPlayOrStopEntityEffect(int singleEntityId, List<int> multiEntityIds, int effectResCid, int bindPointCid, bool isAdd)
		{
			this.singleEntityId = singleEntityId;
			this.multiEntityIds = ((multiEntityIds == null) ? null : new List<int>(multiEntityIds));
			this.effectResCid = effectResCid;
			this.bindPointCid = bindPointCid;
			this.isAdd = isAdd;
		}

		public override int GetMessageId()
		{
			return 1002060;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002060;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(singleEntityId);
			outputStream.Write_list_int(multiEntityIds);
			outputStream.Write_int(effectResCid);
			outputStream.Write_int(bindPointCid);
			outputStream.Write_boolean(isAdd);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyPlayOrStopEntityEffect { ");
			stringBuilder.Append("singleEntityId=");
			stringBuilder.Append(singleEntityId);
			stringBuilder.Append(", multiEntityIds=");
			stringBuilder.Append(ListExtensions.ToString(multiEntityIds));
			stringBuilder.Append(", effectResCid=");
			stringBuilder.Append(effectResCid);
			stringBuilder.Append(", bindPointCid=");
			stringBuilder.Append(bindPointCid);
			stringBuilder.Append(", isAdd=");
			stringBuilder.Append(isAdd);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyRevive : MessageNotify
	{
		private long pid;

		public NotifyRevive(long pid)
		{
			this.pid = pid;
		}

		public override int GetMessageId()
		{
			return 1002061;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002061;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_long(pid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyRevive { ");
			stringBuilder.Append("pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RequestReviveResult : MessageResult
	{
		public RequestReviveResult(Task<RequestReviveResult> future)
			: base(future)
		{
		}

		public RequestReviveResult(int code)
			: base(code)
		{
		}

		public new RequestReviveResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RequestReviveResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002062;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002062;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_RequestReviveResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class MarkTrackingEntityResult : MessageResult
	{
		public MarkTrackingEntityResult(Task<MarkTrackingEntityResult> future)
			: base(future)
		{
		}

		public MarkTrackingEntityResult(int code)
			: base(code)
		{
		}

		public new MarkTrackingEntityResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<MarkTrackingEntityResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002063;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002063;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_MarkTrackingEntityResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPushEntity : MessageNotify
	{
		private int entityId;

		private int maxDistance;

		public NotifyPushEntity(int entityId, int maxDistance)
		{
			this.entityId = entityId;
			this.maxDistance = maxDistance;
		}

		public override int GetMessageId()
		{
			return 1002064;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002064;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(entityId);
			outputStream.Write_int(maxDistance);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyPushEntity { ");
			stringBuilder.Append("entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", maxDistance=");
			stringBuilder.Append(maxDistance);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SwitchPhasingResult : MessageResult
	{
		public SwitchPhasingResult(Task<SwitchPhasingResult> future)
			: base(future)
		{
		}

		public SwitchPhasingResult(int code)
			: base(code)
		{
		}

		public new SwitchPhasingResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SwitchPhasingResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1002065;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002065;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_SwitchPhasingResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStartMiniGame : MessageNotify
	{
		private MiniGameType type;

		private int miniGameCid;

		public NotifyStartMiniGame(MiniGameType type, int miniGameCid)
		{
			this.type = type;
			this.miniGameCid = miniGameCid;
		}

		public override int GetMessageId()
		{
			return 1002066;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002066;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_byte((sbyte)type);
			outputStream.Write_int(miniGameCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyStartMiniGame { ");
			stringBuilder.Append("type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", miniGameCid=");
			stringBuilder.Append(miniGameCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChangeEntityAudio : MessageNotify
	{
		private List<int> entities;

		private int loopAudioCid;

		private int shortLivedAudioCid;

		public NotifyChangeEntityAudio(List<int> entities, int loopAudioCid, int shortLivedAudioCid)
		{
			this.entities = ((entities == null) ? null : new List<int>(entities));
			this.loopAudioCid = loopAudioCid;
			this.shortLivedAudioCid = shortLivedAudioCid;
		}

		public override int GetMessageId()
		{
			return 1002067;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002067;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(entities);
			outputStream.Write_int(loopAudioCid);
			outputStream.Write_int(shortLivedAudioCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyChangeEntityAudio { ");
			stringBuilder.Append("entities=");
			stringBuilder.Append(ListExtensions.ToString(entities));
			stringBuilder.Append(", loopAudioCid=");
			stringBuilder.Append(loopAudioCid);
			stringBuilder.Append(", shortLivedAudioCid=");
			stringBuilder.Append(shortLivedAudioCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyFormationChange : MessageNotify
	{
		private long pid;

		private List<LevelHeroPOD> formationHeroes;

		private long leaderHeroId;

		private bool isFormationChange;

		public NotifyFormationChange(long pid, List<LevelHeroPOD> formationHeroes, long leaderHeroId, bool isFormationChange)
		{
			this.pid = pid;
			this.formationHeroes = ((formationHeroes == null) ? null : new List<LevelHeroPOD>(formationHeroes));
			this.leaderHeroId = leaderHeroId;
			this.isFormationChange = isFormationChange;
		}

		public override int GetMessageId()
		{
			return 1002068;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002068;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_long(pid);
			outputStream.Write_list_pod(formationHeroes);
			outputStream.Write_long(leaderHeroId);
			outputStream.Write_boolean(isFormationChange);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyFormationChange { ");
			stringBuilder.Append("pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", formationHeroes=");
			stringBuilder.Append(ListExtensions.ToString(formationHeroes));
			stringBuilder.Append(", leaderHeroId=");
			stringBuilder.Append(leaderHeroId);
			stringBuilder.Append(", isFormationChange=");
			stringBuilder.Append(isFormationChange);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChangeCustomEntityCid : MessageNotify
	{
		private List<int> entityIdList;

		private int entityCid;

		public NotifyChangeCustomEntityCid(List<int> entityIdList, int entityCid)
		{
			this.entityIdList = ((entityIdList == null) ? null : new List<int>(entityIdList));
			this.entityCid = entityCid;
		}

		public override int GetMessageId()
		{
			return 1002069;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002069;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(entityIdList);
			outputStream.Write_int(entityCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyChangeCustomEntityCid { ");
			stringBuilder.Append("entityIdList=");
			stringBuilder.Append(ListExtensions.ToString(entityIdList));
			stringBuilder.Append(", entityCid=");
			stringBuilder.Append(entityCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyChangeSceneAsset : MessageNotify
	{
		private int regionCid;

		private int sceneCid;

		public NotifyChangeSceneAsset(int regionCid, int sceneCid)
		{
			this.regionCid = regionCid;
			this.sceneCid = sceneCid;
		}

		public override int GetMessageId()
		{
			return 1002070;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002070;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(regionCid);
			outputStream.Write_int(sceneCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyChangeSceneAsset { ");
			stringBuilder.Append("regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", sceneCid=");
			stringBuilder.Append(sceneCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyMonsterAttack : MessageNotify
	{
		private long targetPid;

		private int enemyEntityId;

		public NotifyMonsterAttack(long targetPid, int enemyEntityId)
		{
			this.targetPid = targetPid;
			this.enemyEntityId = enemyEntityId;
		}

		public override int GetMessageId()
		{
			return 1002071;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002071;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_long(targetPid);
			outputStream.Write_int(enemyEntityId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyMonsterAttack { ");
			stringBuilder.Append("targetPid=");
			stringBuilder.Append(targetPid);
			stringBuilder.Append(", enemyEntityId=");
			stringBuilder.Append(enemyEntityId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyRefreshPushEntityGrid : MessageNotify
	{
		public override int GetMessageId()
		{
			return 1002072;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002072;
			sendPackage.StartWrite();
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyRefreshPushEntityGrid { ");
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyMonsterChasingState : MessageNotify
	{
		private int entityId;

		private long targetPid;

		private bool isChasing;

		public NotifyMonsterChasingState(int entityId, long targetPid, bool isChasing)
		{
			this.entityId = entityId;
			this.targetPid = targetPid;
			this.isChasing = isChasing;
		}

		public override int GetMessageId()
		{
			return 1002073;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002073;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(entityId);
			outputStream.Write_long(targetPid);
			outputStream.Write_boolean(isChasing);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyMonsterChasingState { ");
			stringBuilder.Append("entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", targetPid=");
			stringBuilder.Append(targetPid);
			stringBuilder.Append(", isChasing=");
			stringBuilder.Append(isChasing);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPlaySmallTheatre : MessageNotify
	{
		private int cid;

		public NotifyPlaySmallTheatre(int cid)
		{
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 1002074;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002074;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyPlaySmallTheatre { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyCameraShake : MessageNotify
	{
		private int index;

		private int duration;

		public NotifyCameraShake(int index, int duration)
		{
			this.index = index;
			this.duration = duration;
		}

		public override int GetMessageId()
		{
			return 1002075;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002075;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(index);
			outputStream.Write_int(duration);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyCameraShake { ");
			stringBuilder.Append("index=");
			stringBuilder.Append(index);
			stringBuilder.Append(", duration=");
			stringBuilder.Append(duration);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyShowEntityDescriptionUI : MessageNotify
	{
		private int cid;

		public NotifyShowEntityDescriptionUI(int cid)
		{
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 1002076;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002076;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyShowEntityDescriptionUI { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyMapUIEntityIconChange : MessageNotify
	{
		private List<int> entities;

		private int mapUIEntityCid;

		public NotifyMapUIEntityIconChange(List<int> entities, int mapUIEntityCid)
		{
			this.entities = ((entities == null) ? null : new List<int>(entities));
			this.mapUIEntityCid = mapUIEntityCid;
		}

		public override int GetMessageId()
		{
			return 1002077;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002077;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_list_int(entities);
			outputStream.Write_int(mapUIEntityCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyMapUIEntityIconChange { ");
			stringBuilder.Append("entities=");
			stringBuilder.Append(ListExtensions.ToString(entities));
			stringBuilder.Append(", mapUIEntityCid=");
			stringBuilder.Append(mapUIEntityCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStartGuideBattle : MessageNotify
	{
		private int cid;

		private int conectingLoadingType;

		public NotifyStartGuideBattle(int cid, int conectingLoadingType)
		{
			this.cid = cid;
			this.conectingLoadingType = conectingLoadingType;
		}

		public override int GetMessageId()
		{
			return 1002082;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002082;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(cid);
			outputStream.Write_int(conectingLoadingType);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifyStartGuideBattle { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", conectingLoadingType=");
			stringBuilder.Append(conectingLoadingType);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdatePlayerOccupation : MessageNotify
	{
		private long pid;

		private long status;

		public UpdatePlayerOccupation(long pid, long status)
		{
			this.pid = pid;
			this.status = status;
		}

		public override int GetMessageId()
		{
			return 1002083;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002083;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_long(pid);
			outputStream.Write_long(status);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_UpdatePlayerOccupation { ");
			stringBuilder.Append("pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", status=");
			stringBuilder.Append(status);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifySystemMessage : MessageNotify
	{
		private LogicSimulateSysMsgType type;

		private int paramNum;

		private int dynParam1;

		public NotifySystemMessage(LogicSimulateSysMsgType type, int paramNum, int dynParam1)
		{
			this.type = type;
			this.paramNum = paramNum;
			this.dynParam1 = dynParam1;
		}

		public override int GetMessageId()
		{
			return 1002084;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1002084;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_byte((sbyte)type);
			outputStream.Write_int(paramNum);
			outputStream.Write_int(dynParam1);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SC_NotifySystemMessage { ");
			stringBuilder.Append("type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", paramNum=");
			stringBuilder.Append(paramNum);
			stringBuilder.Append(", dynParam1=");
			stringBuilder.Append(dynParam1);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ReadyToStartRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1002002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.ReadyToStart");
			return stringBuilder.ToString();
		}
	}

	private class EnterRegionRequest : IReceiveMessage, IMessage
	{
		internal int regionCid;

		internal int portalId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			portalId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.EnterRegion");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", portalId=");
			stringBuilder.Append(portalId);
			return stringBuilder.ToString();
		}
	}

	private class MoveRequest : IReceiveMessage, IMessage
	{
		internal float x;

		internal float y;

		internal float z;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			x = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			y = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			z = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1002004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.Move");
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			return stringBuilder.ToString();
		}
	}

	private class InteractRequest : IReceiveMessage, IMessage
	{
		internal int entityId;

		internal int delayMilliseconds;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			delayMilliseconds = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.Interact");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", delayMilliseconds=");
			stringBuilder.Append(delayMilliseconds);
			return stringBuilder.ToString();
		}
	}

	private class LeaveRequest : IReceiveMessage, IMessage
	{
		internal int outRegionCid;

		internal int outPortalMcid;

		internal int anotherLevelCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			outRegionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			outPortalMcid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			anotherLevelCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.Leave");
			stringBuilder.Append(", outRegionCid=");
			stringBuilder.Append(outRegionCid);
			stringBuilder.Append(", outPortalMcid=");
			stringBuilder.Append(outPortalMcid);
			stringBuilder.Append(", anotherLevelCid=");
			stringBuilder.Append(anotherLevelCid);
			return stringBuilder.ToString();
		}
	}

	private class JumpRequest : IReceiveMessage, IMessage
	{
		internal int entityId;

		internal float dirX;

		internal float dirZ;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			dirX = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			dirZ = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1002007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.Jump");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", dirX=");
			stringBuilder.Append(dirX);
			stringBuilder.Append(", dirZ=");
			stringBuilder.Append(dirZ);
			return stringBuilder.ToString();
		}
	}

	private class SwitchPhysicNavModeRequest : IReceiveMessage, IMessage
	{
		internal bool isPhysical;

		internal float x;

		internal float y;

		internal float z;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			isPhysical = inputStream.HasRemaining() && inputStream.Read_boolean();
			x = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			y = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			z = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1002008;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SwitchPhysicNavMode");
			stringBuilder.Append(", isPhysical=");
			stringBuilder.Append(isPhysical);
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			return stringBuilder.ToString();
		}
	}

	private class TriggerInEntityStateRequest : IReceiveMessage, IMessage
	{
		internal int entityId;

		internal int state;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			state = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002009;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.TriggerInEntityState");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", state=");
			stringBuilder.Append(state);
			return stringBuilder.ToString();
		}
	}

	private class RepoStoryDialogSelectionRequest : IReceiveMessage, IMessage
	{
		internal List<int> selectionIndexes;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			selectionIndexes = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 1002010;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.RepoStoryDialogSelection");
			stringBuilder.Append(", selectionIndexes=");
			stringBuilder.Append(ListExtensions.ToString(selectionIndexes));
			return stringBuilder.ToString();
		}
	}

	private class GetMapEntitiesRequest : IReceiveMessage, IMessage
	{
		internal int regionCid;

		internal List<int> extraMcids;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			extraMcids = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 1002011;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.GetMapEntities");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", extraMcids=");
			stringBuilder.Append(ListExtensions.ToString(extraMcids));
			return stringBuilder.ToString();
		}
	}

	private class ConfirmItemSubmitRequest : IReceiveMessage, IMessage
	{
		internal List<long> itemIdList;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			itemIdList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 1002012;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.ConfirmItemSubmit");
			stringBuilder.Append(", itemIdList=");
			stringBuilder.Append(ListExtensions.ToString(itemIdList));
			return stringBuilder.ToString();
		}
	}

	private class AcceptQuestRequest : IReceiveMessage, IMessage
	{
		internal int entityId;

		internal int questCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			questCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002013;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.AcceptQuest");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", questCid=");
			stringBuilder.Append(questCid);
			return stringBuilder.ToString();
		}
	}

	private class RequestReviveRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1002014;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.RequestRevive");
			return stringBuilder.ToString();
		}
	}

	private class MarkTrackingEntityRequest : IReceiveMessage, IMessage
	{
		internal int entityId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002015;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.MarkTrackingEntity");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			return stringBuilder.ToString();
		}
	}

	private class PushEntityArriveRequest : IReceiveMessage, IMessage
	{
		internal int entityId;

		internal int x;

		internal int y;

		internal int z;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			x = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			y = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			z = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002016;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.PushEntityArrive");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			return stringBuilder.ToString();
		}
	}

	private class SwitchPhasingRequest : IReceiveMessage, IMessage
	{
		internal GameScenePhasing phasing;

		internal int mainPhasingPosX;

		internal int mainPhasingPosY;

		internal int mainPhasingPosZ;

		internal float rotationY;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			phasing = (GameScenePhasing)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			mainPhasingPosX = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			mainPhasingPosY = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			mainPhasingPosZ = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			rotationY = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1002017;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SwitchPhasing");
			stringBuilder.Append(", phasing=");
			stringBuilder.Append(phasing);
			stringBuilder.Append(", mainPhasingPosX=");
			stringBuilder.Append(mainPhasingPosX);
			stringBuilder.Append(", mainPhasingPosY=");
			stringBuilder.Append(mainPhasingPosY);
			stringBuilder.Append(", mainPhasingPosZ=");
			stringBuilder.Append(mainPhasingPosZ);
			stringBuilder.Append(", rotationY=");
			stringBuilder.Append(rotationY);
			return stringBuilder.ToString();
		}
	}

	private class GmTeleportRequest : IReceiveMessage, IMessage
	{
		internal int regionCid;

		internal float x;

		internal float y;

		internal float z;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			x = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			y = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			z = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1002018;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.GmTeleport");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			return stringBuilder.ToString();
		}
	}

	private class SwitchPhasingNoAwaitRequest : IReceiveMessage, IMessage
	{
		internal GameScenePhasing phasing;

		internal int mainPhasingPosX;

		internal int mainPhasingPosY;

		internal int mainPhasingPosZ;

		internal float rotationY;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			phasing = (GameScenePhasing)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			mainPhasingPosX = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			mainPhasingPosY = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			mainPhasingPosZ = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			rotationY = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1002078;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SwitchPhasingNoAwait");
			stringBuilder.Append(", phasing=");
			stringBuilder.Append(phasing);
			stringBuilder.Append(", mainPhasingPosX=");
			stringBuilder.Append(mainPhasingPosX);
			stringBuilder.Append(", mainPhasingPosY=");
			stringBuilder.Append(mainPhasingPosY);
			stringBuilder.Append(", mainPhasingPosZ=");
			stringBuilder.Append(mainPhasingPosZ);
			stringBuilder.Append(", rotationY=");
			stringBuilder.Append(rotationY);
			return stringBuilder.ToString();
		}
	}

	private class TryPauseLevelOnSingleModeRequest : IReceiveMessage, IMessage
	{
		internal bool isPause;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			isPause = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002079;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.TryPauseLevelOnSingleMode");
			stringBuilder.Append(", isPause=");
			stringBuilder.Append(isPause);
			return stringBuilder.ToString();
		}
	}

	private class RepoGuideBattleEndRequest : IReceiveMessage, IMessage
	{
		internal int successTeam;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			successTeam = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002080;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.RepoGuideBattleEnd");
			stringBuilder.Append(", successTeam=");
			stringBuilder.Append(successTeam);
			return stringBuilder.ToString();
		}
	}

	private class GmSetLevelParamRequest : IReceiveMessage, IMessage
	{
		internal int key;

		internal int value;

		internal int type;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			key = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			value = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			type = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002081;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.GmSetLevelParam");
			stringBuilder.Append(", key=");
			stringBuilder.Append(key);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1002002,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (ReadyToStartRequest)data;
					return CS_ReadyToStart(session);
				}
			},
			{
				1002003,
				(ISession session, IReceiveMessage data) =>
				{
					EnterRegionRequest enterRegionRequest = (EnterRegionRequest)data;
					return CS_EnterRegion(session, enterRegionRequest.regionCid, enterRegionRequest.portalId);
				}
			},
			{
				1002004,
				(ISession session, IReceiveMessage data) =>
				{
					MoveRequest moveRequest = (MoveRequest)data;
					CS_Move(session, moveRequest.x, moveRequest.y, moveRequest.z);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002005,
				(ISession session, IReceiveMessage data) =>
				{
					InteractRequest interactRequest = (InteractRequest)data;
					return CS_Interact(session, interactRequest.entityId, interactRequest.delayMilliseconds);
				}
			},
			{
				1002006,
				(ISession session, IReceiveMessage data) =>
				{
					LeaveRequest leaveRequest = (LeaveRequest)data;
					return CS_Leave(session, leaveRequest.outRegionCid, leaveRequest.outPortalMcid, leaveRequest.anotherLevelCid);
				}
			},
			{
				1002007,
				(ISession session, IReceiveMessage data) =>
				{
					JumpRequest jumpRequest = (JumpRequest)data;
					return CS_Jump(session, jumpRequest.entityId, jumpRequest.dirX, jumpRequest.dirZ);
				}
			},
			{
				1002008,
				(ISession session, IReceiveMessage data) =>
				{
					SwitchPhysicNavModeRequest switchPhysicNavModeRequest = (SwitchPhysicNavModeRequest)data;
					CS_SwitchPhysicNavMode(session, switchPhysicNavModeRequest.isPhysical, switchPhysicNavModeRequest.x, switchPhysicNavModeRequest.y, switchPhysicNavModeRequest.z);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002009,
				(ISession session, IReceiveMessage data) =>
				{
					TriggerInEntityStateRequest triggerInEntityStateRequest = (TriggerInEntityStateRequest)data;
					CS_TriggerInEntityState(session, triggerInEntityStateRequest.entityId, triggerInEntityStateRequest.state);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002010,
				(ISession session, IReceiveMessage data) =>
				{
					RepoStoryDialogSelectionRequest repoStoryDialogSelectionRequest = (RepoStoryDialogSelectionRequest)data;
					return CS_RepoStoryDialogSelection(session, repoStoryDialogSelectionRequest.selectionIndexes);
				}
			},
			{
				1002011,
				(ISession session, IReceiveMessage data) =>
				{
					GetMapEntitiesRequest getMapEntitiesRequest = (GetMapEntitiesRequest)data;
					return CS_GetMapEntities(session, getMapEntitiesRequest.regionCid, getMapEntitiesRequest.extraMcids);
				}
			},
			{
				1002012,
				(ISession session, IReceiveMessage data) =>
				{
					ConfirmItemSubmitRequest confirmItemSubmitRequest = (ConfirmItemSubmitRequest)data;
					return CS_ConfirmItemSubmit(session, confirmItemSubmitRequest.itemIdList);
				}
			},
			{
				1002013,
				(ISession session, IReceiveMessage data) =>
				{
					AcceptQuestRequest acceptQuestRequest = (AcceptQuestRequest)data;
					return CS_AcceptQuest(session, acceptQuestRequest.entityId, acceptQuestRequest.questCid);
				}
			},
			{
				1002014,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (RequestReviveRequest)data;
					return CS_RequestRevive(session);
				}
			},
			{
				1002015,
				(ISession session, IReceiveMessage data) =>
				{
					MarkTrackingEntityRequest markTrackingEntityRequest = (MarkTrackingEntityRequest)data;
					return CS_MarkTrackingEntity(session, markTrackingEntityRequest.entityId);
				}
			},
			{
				1002016,
				(ISession session, IReceiveMessage data) =>
				{
					PushEntityArriveRequest pushEntityArriveRequest = (PushEntityArriveRequest)data;
					CS_PushEntityArrive(session, pushEntityArriveRequest.entityId, pushEntityArriveRequest.x, pushEntityArriveRequest.y, pushEntityArriveRequest.z);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002017,
				(ISession session, IReceiveMessage data) =>
				{
					SwitchPhasingRequest switchPhasingRequest = (SwitchPhasingRequest)data;
					return CS_SwitchPhasing(session, switchPhasingRequest.phasing, switchPhasingRequest.mainPhasingPosX, switchPhasingRequest.mainPhasingPosY, switchPhasingRequest.mainPhasingPosZ, switchPhasingRequest.rotationY);
				}
			},
			{
				1002018,
				(ISession session, IReceiveMessage data) =>
				{
					GmTeleportRequest gmTeleportRequest = (GmTeleportRequest)data;
					CS_GmTeleport(session, gmTeleportRequest.regionCid, gmTeleportRequest.x, gmTeleportRequest.y, gmTeleportRequest.z);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002078,
				(ISession session, IReceiveMessage data) =>
				{
					SwitchPhasingNoAwaitRequest switchPhasingNoAwaitRequest = (SwitchPhasingNoAwaitRequest)data;
					CS_SwitchPhasingNoAwait(session, switchPhasingNoAwaitRequest.phasing, switchPhasingNoAwaitRequest.mainPhasingPosX, switchPhasingNoAwaitRequest.mainPhasingPosY, switchPhasingNoAwaitRequest.mainPhasingPosZ, switchPhasingNoAwaitRequest.rotationY);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002079,
				(ISession session, IReceiveMessage data) =>
				{
					TryPauseLevelOnSingleModeRequest tryPauseLevelOnSingleModeRequest = (TryPauseLevelOnSingleModeRequest)data;
					CS_TryPauseLevelOnSingleMode(session, tryPauseLevelOnSingleModeRequest.isPause);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002080,
				(ISession session, IReceiveMessage data) =>
				{
					RepoGuideBattleEndRequest repoGuideBattleEndRequest = (RepoGuideBattleEndRequest)data;
					CS_RepoGuideBattleEnd(session, repoGuideBattleEndRequest.successTeam);
					return VoidMessageResult.Instance;
				}
			},
			{
				1002081,
				(ISession session, IReceiveMessage data) =>
				{
					GmSetLevelParamRequest gmSetLevelParamRequest = (GmSetLevelParamRequest)data;
					CS_GmSetLevelParam(session, gmSetLevelParamRequest.key, gmSetLevelParamRequest.value, gmSetLevelParamRequest.type);
					return VoidMessageResult.Instance;
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1002002,
				() => new ReadyToStartRequest()
			},
			{
				1002003,
				() => new EnterRegionRequest()
			},
			{
				1002004,
				() => new MoveRequest()
			},
			{
				1002005,
				() => new InteractRequest()
			},
			{
				1002006,
				() => new LeaveRequest()
			},
			{
				1002007,
				() => new JumpRequest()
			},
			{
				1002008,
				() => new SwitchPhysicNavModeRequest()
			},
			{
				1002009,
				() => new TriggerInEntityStateRequest()
			},
			{
				1002010,
				() => new RepoStoryDialogSelectionRequest()
			},
			{
				1002011,
				() => new GetMapEntitiesRequest()
			},
			{
				1002012,
				() => new ConfirmItemSubmitRequest()
			},
			{
				1002013,
				() => new AcceptQuestRequest()
			},
			{
				1002014,
				() => new RequestReviveRequest()
			},
			{
				1002015,
				() => new MarkTrackingEntityRequest()
			},
			{
				1002016,
				() => new PushEntityArriveRequest()
			},
			{
				1002017,
				() => new SwitchPhasingRequest()
			},
			{
				1002018,
				() => new GmTeleportRequest()
			},
			{
				1002078,
				() => new SwitchPhasingNoAwaitRequest()
			},
			{
				1002079,
				() => new TryPauseLevelOnSingleModeRequest()
			},
			{
				1002080,
				() => new RepoGuideBattleEndRequest()
			},
			{
				1002081,
				() => new GmSetLevelParamRequest()
			}
		};
	}

	protected ReadyToStartResult CS_ReadyToStart(ISession session);

	protected EnterRegionResult CS_EnterRegion(ISession session, int regionCid, int portalId);

	protected bool CS_Move(ISession session, float x, float y, float z);

	protected InteractResult CS_Interact(ISession session, int entityId, int delayMilliseconds);

	protected LeaveResult CS_Leave(ISession session, int outRegionCid, int outPortalMcid, int anotherLevelCid);

	protected JumpResult CS_Jump(ISession session, int entityId, float dirX, float dirZ);

	protected bool CS_SwitchPhysicNavMode(ISession session, bool isPhysical, float x, float y, float z);

	protected bool CS_TriggerInEntityState(ISession session, int entityId, int state);

	protected RepoStoryDialogSelectionResult CS_RepoStoryDialogSelection(ISession session, List<int> selectionIndexes);

	protected GetMapEntitiesResult CS_GetMapEntities(ISession session, int regionCid, List<int> extraMcids);

	protected ConfirmItemSubmitResult CS_ConfirmItemSubmit(ISession session, List<long> itemIdList);

	protected AcceptQuestResult CS_AcceptQuest(ISession session, int entityId, int questCid);

	protected RequestReviveResult CS_RequestRevive(ISession session);

	protected MarkTrackingEntityResult CS_MarkTrackingEntity(ISession session, int entityId);

	protected bool CS_PushEntityArrive(ISession session, int entityId, int x, int y, int z);

	protected SwitchPhasingResult CS_SwitchPhasing(ISession session, GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY);

	protected bool CS_GmTeleport(ISession session, int regionCid, float x, float y, float z);

	protected bool CS_SwitchPhasingNoAwait(ISession session, GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY);

	protected bool CS_TryPauseLevelOnSingleMode(ISession session, bool isPause);

	protected bool CS_RepoGuideBattleEnd(ISession session, int successTeam);

	protected bool CS_GmSetLevelParam(ISession session, int key, int value, int type);

	bool SC_NotifyEnter(ISession session, EnterLevelPOD level)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyEnter(level));
	}

	void SC_NotifyEnter_Broadcast(List<ISession> sessions, EnterLevelPOD level)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyEnter(level));
	}

	ReadyToStartResult SC_ReadyToStartResult(Task<ReadyToStartResult> future)
	{
		return new ReadyToStartResult(future);
	}

	ReadyToStartResult SC_ReadyToStartResult(int code)
	{
		return new ReadyToStartResult(code);
	}

	bool SC_NotifyStart(ISession session)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStart());
	}

	void SC_NotifyStart_Broadcast(List<ISession> sessions)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStart());
	}

	bool SC_NotifyLeave(ISession session, int outRegionCid, int outPortalMcid, int anotherLevelCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyLeave(outRegionCid, outPortalMcid, anotherLevelCid));
	}

	void SC_NotifyLeave_Broadcast(List<ISession> sessions, int outRegionCid, int outPortalMcid, int anotherLevelCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyLeave(outRegionCid, outPortalMcid, anotherLevelCid));
	}

	EnterRegionResult SC_EnterRegionResult(Task<EnterRegionResult> future)
	{
		return new EnterRegionResult(future);
	}

	EnterRegionResult SC_EnterRegionResult(int code, int regionCid, int portalId)
	{
		return new EnterRegionResult(code, regionCid, portalId);
	}

	EnterRegionResult SC_EnterRegionResult(int code)
	{
		return new EnterRegionResult(code);
	}

	bool SC_NotifyEnterRegion(ISession session, LevelRegionPOD region)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyEnterRegion(region));
	}

	void SC_NotifyEnterRegion_Broadcast(List<ISession> sessions, LevelRegionPOD region)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyEnterRegion(region));
	}

	bool SC_NotifySyncMove(ISession session, LevelMoveReason reason, int entityId, LevelEntityType entityType, float x, float y, float z, List<float> targetPosList, float speedRatio, byte dirType)
	{
		return NetProtocolHelper.SendMessage(session, new NotifySyncMove(reason, entityId, entityType, x, y, z, targetPosList, speedRatio, dirType));
	}

	void SC_NotifySyncMove_Broadcast(List<ISession> sessions, LevelMoveReason reason, int entityId, LevelEntityType entityType, float x, float y, float z, List<float> targetPosList, float speedRatio, byte dirType)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifySyncMove(reason, entityId, entityType, x, y, z, targetPosList, speedRatio, dirType));
	}

	bool SC_UpdateEntities(ISession session, List<LevelEntityPOD> modifiedList, List<int> removedList, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos)
	{
		return NetProtocolHelper.SendMessage(session, new UpdateEntities(modifiedList, removedList, showHideAction, stopMoveAndSyncPos));
	}

	void SC_UpdateEntities_Broadcast(List<ISession> sessions, List<LevelEntityPOD> modifiedList, List<int> removedList, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdateEntities(modifiedList, removedList, showHideAction, stopMoveAndSyncPos));
	}

	InteractResult SC_InteractResult(Task<InteractResult> future)
	{
		return new InteractResult(future);
	}

	InteractResult SC_InteractResult(int code, bool anyExecDone)
	{
		return new InteractResult(code, anyExecDone);
	}

	InteractResult SC_InteractResult(int code)
	{
		return new InteractResult(code);
	}

	LeaveResult SC_LeaveResult(Task<LeaveResult> future)
	{
		return new LeaveResult(future);
	}

	LeaveResult SC_LeaveResult(int code)
	{
		return new LeaveResult(code);
	}

	JumpResult SC_JumpResult(Task<JumpResult> future)
	{
		return new JumpResult(future);
	}

	JumpResult SC_JumpResult(int code, float x, float y, float z)
	{
		return new JumpResult(code, x, y, z);
	}

	JumpResult SC_JumpResult(int code)
	{
		return new JumpResult(code);
	}

	bool SC_NotifyBattleSettlement(ISession session, BattleSettlementPOD settlementPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyBattleSettlement(settlementPOD));
	}

	void SC_NotifyBattleSettlement_Broadcast(List<ISession> sessions, BattleSettlementPOD settlementPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyBattleSettlement(settlementPOD));
	}

	bool SC_NotifyShowSpeechBubble(ISession session, List<int> entityIds, int bubbleGroupId, List<int> validBubbleIds)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyShowSpeechBubble(entityIds, bubbleGroupId, validBubbleIds));
	}

	void SC_NotifyShowSpeechBubble_Broadcast(List<ISession> sessions, List<int> entityIds, int bubbleGroupId, List<int> validBubbleIds)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyShowSpeechBubble(entityIds, bubbleGroupId, validBubbleIds));
	}

	bool SC_UpdateEntityActivation(ISession session, List<int> entityIdList, bool isActive, int animActionId, bool isSetRotation, int rotationY)
	{
		return NetProtocolHelper.SendMessage(session, new UpdateEntityActivation(entityIdList, isActive, animActionId, isSetRotation, rotationY));
	}

	void SC_UpdateEntityActivation_Broadcast(List<ISession> sessions, List<int> entityIdList, bool isActive, int animActionId, bool isSetRotation, int rotationY)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdateEntityActivation(entityIdList, isActive, animActionId, isSetRotation, rotationY));
	}

	bool SC_NotifyActivateElevator(ISession session, int elevatorEntityId, int targetFloor, bool isRidingMode, bool isMoveState)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyActivateElevator(elevatorEntityId, targetFloor, isRidingMode, isMoveState));
	}

	void SC_NotifyActivateElevator_Broadcast(List<ISession> sessions, int elevatorEntityId, int targetFloor, bool isRidingMode, bool isMoveState)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyActivateElevator(elevatorEntityId, targetFloor, isRidingMode, isMoveState));
	}

	bool SC_NotifyStartCameraMotion(ISession session, int levelScreenSwitchCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStartCameraMotion(levelScreenSwitchCid));
	}

	void SC_NotifyStartCameraMotion_Broadcast(List<ISession> sessions, int levelScreenSwitchCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStartCameraMotion(levelScreenSwitchCid));
	}

	bool SC_NotifyEntityObstacleChange(ISession session, List<int> entityIds, bool isObstacleActive)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyEntityObstacleChange(entityIds, isObstacleActive));
	}

	void SC_NotifyEntityObstacleChange_Broadcast(List<ISession> sessions, List<int> entityIds, bool isObstacleActive)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyEntityObstacleChange(entityIds, isObstacleActive));
	}

	bool SC_NotifyPlayEntityAnimAction(ISession session, List<int> entityIds, int actionId, bool isOneTime)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPlayEntityAnimAction(entityIds, actionId, isOneTime));
	}

	void SC_NotifyPlayEntityAnimAction_Broadcast(List<ISession> sessions, List<int> entityIds, int actionId, bool isOneTime)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPlayEntityAnimAction(entityIds, actionId, isOneTime));
	}

	bool SC_NotifyLevelTimeShowChange(ISession session, int timeHour)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyLevelTimeShowChange(timeHour));
	}

	void SC_NotifyLevelTimeShowChange_Broadcast(List<ISession> sessions, int timeHour)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyLevelTimeShowChange(timeHour));
	}

	bool SC_NotifyChangeSceneEffect(ISession session, int entityId, int sceneEffectId, bool isAdd)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChangeSceneEffect(entityId, sceneEffectId, isAdd));
	}

	void SC_NotifyChangeSceneEffect_Broadcast(List<ISession> sessions, int entityId, int sceneEffectId, bool isAdd)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChangeSceneEffect(entityId, sceneEffectId, isAdd));
	}

	bool SC_UpdateEntityRotationY(ISession session, int entityId, LevelEntityType entityType, int rotationY, bool isInstantly)
	{
		return NetProtocolHelper.SendMessage(session, new UpdateEntityRotationY(entityId, entityType, rotationY, isInstantly));
	}

	void SC_UpdateEntityRotationY_Broadcast(List<ISession> sessions, int entityId, LevelEntityType entityType, int rotationY, bool isInstantly)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdateEntityRotationY(entityId, entityType, rotationY, isInstantly));
	}

	bool SC_NotifyActiveCheckPoint(ISession session, int entityId, bool isActive)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyActiveCheckPoint(entityId, isActive));
	}

	void SC_NotifyActiveCheckPoint_Broadcast(List<ISession> sessions, int entityId, bool isActive)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyActiveCheckPoint(entityId, isActive));
	}

	bool SC_NotifyBuffChange(ISession session, List<LevelBuffChangePOD> changes)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyBuffChange(changes));
	}

	void SC_NotifyBuffChange_Broadcast(List<ISession> sessions, List<LevelBuffChangePOD> changes)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyBuffChange(changes));
	}

	bool SC_NotifyCustomBgmChange(ISession session, int bgmAudioCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyCustomBgmChange(bgmAudioCid));
	}

	void SC_NotifyCustomBgmChange_Broadcast(List<ISession> sessions, int bgmAudioCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyCustomBgmChange(bgmAudioCid));
	}

	bool SC_NotifyStartStoryDialog(ISession session, int cid, int jumpCid, int entityId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStartStoryDialog(cid, jumpCid, entityId));
	}

	void SC_NotifyStartStoryDialog_Broadcast(List<ISession> sessions, int cid, int jumpCid, int entityId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStartStoryDialog(cid, jumpCid, entityId));
	}

	RepoStoryDialogSelectionResult SC_RepoStoryDialogSelectionResult(Task<RepoStoryDialogSelectionResult> future)
	{
		return new RepoStoryDialogSelectionResult(future);
	}

	RepoStoryDialogSelectionResult SC_RepoStoryDialogSelectionResult(int code)
	{
		return new RepoStoryDialogSelectionResult(code);
	}

	bool SC_NotifyChangeLevelParam(ISession session, int key, int value)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChangeLevelParam(key, value));
	}

	void SC_NotifyChangeLevelParam_Broadcast(List<ISession> sessions, int key, int value)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChangeLevelParam(key, value));
	}

	bool SC_NotifyHeroFollowerChange(ISession session, int id)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyHeroFollowerChange(id));
	}

	void SC_NotifyHeroFollowerChange_Broadcast(List<ISession> sessions, int id)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyHeroFollowerChange(id));
	}

	bool SC_NotifyChangePlayerCamera(ISession session, int cameraCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChangePlayerCamera(cameraCid));
	}

	void SC_NotifyChangePlayerCamera_Broadcast(List<ISession> sessions, int cameraCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChangePlayerCamera(cameraCid));
	}

	bool SC_NotifyChangeWeather(ISession session, int id, int weatherType)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChangeWeather(id, weatherType));
	}

	void SC_NotifyChangeWeather_Broadcast(List<ISession> sessions, int id, int weatherType)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChangeWeather(id, weatherType));
	}

	GetMapEntitiesResult SC_GetMapEntitiesResult(Task<GetMapEntitiesResult> future)
	{
		return new GetMapEntitiesResult(future);
	}

	GetMapEntitiesResult SC_GetMapEntitiesResult(int code, List<LevelEntityMapPOD> entities)
	{
		return new GetMapEntitiesResult(code, entities);
	}

	GetMapEntitiesResult SC_GetMapEntitiesResult(int code)
	{
		return new GetMapEntitiesResult(code);
	}

	bool SC_UpdateEntityAlert(ISession session, int entityId, int targetEntityId, int alertValue)
	{
		return NetProtocolHelper.SendMessage(session, new UpdateEntityAlert(entityId, targetEntityId, alertValue));
	}

	void SC_UpdateEntityAlert_Broadcast(List<ISession> sessions, int entityId, int targetEntityId, int alertValue)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdateEntityAlert(entityId, targetEntityId, alertValue));
	}

	bool SC_UpdateHeroCarrier(ISession session, int heroEntityId, int entityId, bool forbiddenMove, bool isRemoved)
	{
		return NetProtocolHelper.SendMessage(session, new UpdateHeroCarrier(heroEntityId, entityId, forbiddenMove, isRemoved));
	}

	void SC_UpdateHeroCarrier_Broadcast(List<ISession> sessions, int heroEntityId, int entityId, bool forbiddenMove, bool isRemoved)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdateHeroCarrier(heroEntityId, entityId, forbiddenMove, isRemoved));
	}

	bool SC_NotifyLeaderHeroChanged(ISession session, int heroEntityId, LevelHeroPOD leaderHeroPOD, int dirEuler)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyLeaderHeroChanged(heroEntityId, leaderHeroPOD, dirEuler));
	}

	void SC_NotifyLeaderHeroChanged_Broadcast(List<ISession> sessions, int heroEntityId, LevelHeroPOD leaderHeroPOD, int dirEuler)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyLeaderHeroChanged(heroEntityId, leaderHeroPOD, dirEuler));
	}

	bool SC_NotifyStartItemSubmit(ISession session, int itemSubmitCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStartItemSubmit(itemSubmitCid));
	}

	void SC_NotifyStartItemSubmit_Broadcast(List<ISession> sessions, int itemSubmitCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStartItemSubmit(itemSubmitCid));
	}

	ConfirmItemSubmitResult SC_ConfirmItemSubmitResult(Task<ConfirmItemSubmitResult> future)
	{
		return new ConfirmItemSubmitResult(future);
	}

	ConfirmItemSubmitResult SC_ConfirmItemSubmitResult(int code, bool isPass)
	{
		return new ConfirmItemSubmitResult(code, isPass);
	}

	ConfirmItemSubmitResult SC_ConfirmItemSubmitResult(int code)
	{
		return new ConfirmItemSubmitResult(code);
	}

	AcceptQuestResult SC_AcceptQuestResult(Task<AcceptQuestResult> future)
	{
		return new AcceptQuestResult(future);
	}

	AcceptQuestResult SC_AcceptQuestResult(int code)
	{
		return new AcceptQuestResult(code);
	}

	bool SC_NotifyDrop(ISession session, int srcEntityId, List<ItemShowPOD> items)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyDrop(srcEntityId, items));
	}

	void SC_NotifyDrop_Broadcast(List<ISession> sessions, int srcEntityId, List<ItemShowPOD> items)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyDrop(srcEntityId, items));
	}

	bool SC_NotifyClearHeroBuff(ISession session, long pid, long heroId, bool isForceClearAll)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyClearHeroBuff(pid, heroId, isForceClearAll));
	}

	void SC_NotifyClearHeroBuff_Broadcast(List<ISession> sessions, long pid, long heroId, bool isForceClearAll)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyClearHeroBuff(pid, heroId, isForceClearAll));
	}

	bool SC_NotifyTeamWipe(ISession session, long pid, long leaderHeroId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyTeamWipe(pid, leaderHeroId));
	}

	void SC_NotifyTeamWipe_Broadcast(List<ISession> sessions, long pid, long leaderHeroId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyTeamWipe(pid, leaderHeroId));
	}

	bool SC_NotifyHeroesAttr(ISession session, long pid, List<LevelHeroAttrSyncPOD> heroAttrs, AttrChangeReason reason)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyHeroesAttr(pid, heroAttrs, reason));
	}

	void SC_NotifyHeroesAttr_Broadcast(List<ISession> sessions, long pid, List<LevelHeroAttrSyncPOD> heroAttrs, AttrChangeReason reason)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyHeroesAttr(pid, heroAttrs, reason));
	}

	bool SC_NotifyPlayOrStopEntityEffect(ISession session, int singleEntityId, List<int> multiEntityIds, int effectResCid, int bindPointCid, bool isAdd)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPlayOrStopEntityEffect(singleEntityId, multiEntityIds, effectResCid, bindPointCid, isAdd));
	}

	void SC_NotifyPlayOrStopEntityEffect_Broadcast(List<ISession> sessions, int singleEntityId, List<int> multiEntityIds, int effectResCid, int bindPointCid, bool isAdd)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPlayOrStopEntityEffect(singleEntityId, multiEntityIds, effectResCid, bindPointCid, isAdd));
	}

	bool SC_NotifyRevive(ISession session, long pid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRevive(pid));
	}

	void SC_NotifyRevive_Broadcast(List<ISession> sessions, long pid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRevive(pid));
	}

	RequestReviveResult SC_RequestReviveResult(Task<RequestReviveResult> future)
	{
		return new RequestReviveResult(future);
	}

	RequestReviveResult SC_RequestReviveResult(int code)
	{
		return new RequestReviveResult(code);
	}

	MarkTrackingEntityResult SC_MarkTrackingEntityResult(Task<MarkTrackingEntityResult> future)
	{
		return new MarkTrackingEntityResult(future);
	}

	MarkTrackingEntityResult SC_MarkTrackingEntityResult(int code)
	{
		return new MarkTrackingEntityResult(code);
	}

	bool SC_NotifyPushEntity(ISession session, int entityId, int maxDistance)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPushEntity(entityId, maxDistance));
	}

	void SC_NotifyPushEntity_Broadcast(List<ISession> sessions, int entityId, int maxDistance)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPushEntity(entityId, maxDistance));
	}

	SwitchPhasingResult SC_SwitchPhasingResult(Task<SwitchPhasingResult> future)
	{
		return new SwitchPhasingResult(future);
	}

	SwitchPhasingResult SC_SwitchPhasingResult(int code)
	{
		return new SwitchPhasingResult(code);
	}

	bool SC_NotifyStartMiniGame(ISession session, MiniGameType type, int miniGameCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStartMiniGame(type, miniGameCid));
	}

	void SC_NotifyStartMiniGame_Broadcast(List<ISession> sessions, MiniGameType type, int miniGameCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStartMiniGame(type, miniGameCid));
	}

	bool SC_NotifyChangeEntityAudio(ISession session, List<int> entities, int loopAudioCid, int shortLivedAudioCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChangeEntityAudio(entities, loopAudioCid, shortLivedAudioCid));
	}

	void SC_NotifyChangeEntityAudio_Broadcast(List<ISession> sessions, List<int> entities, int loopAudioCid, int shortLivedAudioCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChangeEntityAudio(entities, loopAudioCid, shortLivedAudioCid));
	}

	bool SC_NotifyFormationChange(ISession session, long pid, List<LevelHeroPOD> formationHeroes, long leaderHeroId, bool isFormationChange)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyFormationChange(pid, formationHeroes, leaderHeroId, isFormationChange));
	}

	void SC_NotifyFormationChange_Broadcast(List<ISession> sessions, long pid, List<LevelHeroPOD> formationHeroes, long leaderHeroId, bool isFormationChange)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyFormationChange(pid, formationHeroes, leaderHeroId, isFormationChange));
	}

	bool SC_NotifyChangeCustomEntityCid(ISession session, List<int> entityIdList, int entityCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChangeCustomEntityCid(entityIdList, entityCid));
	}

	void SC_NotifyChangeCustomEntityCid_Broadcast(List<ISession> sessions, List<int> entityIdList, int entityCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChangeCustomEntityCid(entityIdList, entityCid));
	}

	bool SC_NotifyChangeSceneAsset(ISession session, int regionCid, int sceneCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyChangeSceneAsset(regionCid, sceneCid));
	}

	void SC_NotifyChangeSceneAsset_Broadcast(List<ISession> sessions, int regionCid, int sceneCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyChangeSceneAsset(regionCid, sceneCid));
	}

	bool SC_NotifyMonsterAttack(ISession session, long targetPid, int enemyEntityId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyMonsterAttack(targetPid, enemyEntityId));
	}

	void SC_NotifyMonsterAttack_Broadcast(List<ISession> sessions, long targetPid, int enemyEntityId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyMonsterAttack(targetPid, enemyEntityId));
	}

	bool SC_NotifyRefreshPushEntityGrid(ISession session)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRefreshPushEntityGrid());
	}

	void SC_NotifyRefreshPushEntityGrid_Broadcast(List<ISession> sessions)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRefreshPushEntityGrid());
	}

	bool SC_NotifyMonsterChasingState(ISession session, int entityId, long targetPid, bool isChasing)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyMonsterChasingState(entityId, targetPid, isChasing));
	}

	void SC_NotifyMonsterChasingState_Broadcast(List<ISession> sessions, int entityId, long targetPid, bool isChasing)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyMonsterChasingState(entityId, targetPid, isChasing));
	}

	bool SC_NotifyPlaySmallTheatre(ISession session, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPlaySmallTheatre(cid));
	}

	void SC_NotifyPlaySmallTheatre_Broadcast(List<ISession> sessions, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPlaySmallTheatre(cid));
	}

	bool SC_NotifyCameraShake(ISession session, int index, int duration)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyCameraShake(index, duration));
	}

	void SC_NotifyCameraShake_Broadcast(List<ISession> sessions, int index, int duration)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyCameraShake(index, duration));
	}

	bool SC_NotifyShowEntityDescriptionUI(ISession session, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyShowEntityDescriptionUI(cid));
	}

	void SC_NotifyShowEntityDescriptionUI_Broadcast(List<ISession> sessions, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyShowEntityDescriptionUI(cid));
	}

	bool SC_NotifyMapUIEntityIconChange(ISession session, List<int> entities, int mapUIEntityCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyMapUIEntityIconChange(entities, mapUIEntityCid));
	}

	void SC_NotifyMapUIEntityIconChange_Broadcast(List<ISession> sessions, List<int> entities, int mapUIEntityCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyMapUIEntityIconChange(entities, mapUIEntityCid));
	}

	bool SC_NotifyStartGuideBattle(ISession session, int cid, int conectingLoadingType)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStartGuideBattle(cid, conectingLoadingType));
	}

	void SC_NotifyStartGuideBattle_Broadcast(List<ISession> sessions, int cid, int conectingLoadingType)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStartGuideBattle(cid, conectingLoadingType));
	}

	bool SC_UpdatePlayerOccupation(ISession session, long pid, long status)
	{
		return NetProtocolHelper.SendMessage(session, new UpdatePlayerOccupation(pid, status));
	}

	void SC_UpdatePlayerOccupation_Broadcast(List<ISession> sessions, long pid, long status)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdatePlayerOccupation(pid, status));
	}

	bool SC_NotifySystemMessage(ISession session, LogicSimulateSysMsgType type, int paramNum, int dynParam1)
	{
		return NetProtocolHelper.SendMessage(session, new NotifySystemMessage(type, paramNum, dynParam1));
	}

	void SC_NotifySystemMessage_Broadcast(List<ISession> sessions, LogicSimulateSysMsgType type, int paramNum, int dynParam1)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifySystemMessage(type, paramNum, dynParam1));
	}
}
