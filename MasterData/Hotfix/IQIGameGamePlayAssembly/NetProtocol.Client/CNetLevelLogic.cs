using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetLevelLogic : INetClientModule
{
	public struct NotifyEnterData : IReceiveMessage, IMessage
	{
		public EnterLevelPOD level;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			level = (inputStream.HasRemaining() ? inputStream.Read_pod(EnterLevelPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1002019;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyEnter");
			stringBuilder.Append(", level=");
			stringBuilder.Append(level);
			return stringBuilder.ToString();
		}
	}

	public struct ReadyToStartResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002020;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.ReadyToStartResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct NotifyStartData : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage _package)
		{
			_ = _package.InputStream;
		}

		public int GetMessageId()
		{
			return 1002021;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyStart");
			return stringBuilder.ToString();
		}
	}

	public struct NotifyLeaveData : IReceiveMessage, IMessage
	{
		public int outRegionCid;

		public int outPortalMcid;

		public int anotherLevelCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			outRegionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			outPortalMcid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			anotherLevelCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002022;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyLeave");
			stringBuilder.Append(", outRegionCid=");
			stringBuilder.Append(outRegionCid);
			stringBuilder.Append(", outPortalMcid=");
			stringBuilder.Append(outPortalMcid);
			stringBuilder.Append(", anotherLevelCid=");
			stringBuilder.Append(anotherLevelCid);
			return stringBuilder.ToString();
		}
	}

	public struct EnterRegionResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int regionCid;

		public int portalId;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			portalId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002023;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.EnterRegionResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", portalId=");
			stringBuilder.Append(portalId);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyEnterRegionData : IReceiveMessage, IMessage
	{
		public LevelRegionPOD region;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			region = (inputStream.HasRemaining() ? inputStream.Read_pod(LevelRegionPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1002024;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyEnterRegion");
			stringBuilder.Append(", region=");
			stringBuilder.Append(region);
			return stringBuilder.ToString();
		}
	}

	public struct NotifySyncMoveData : IReceiveMessage, IMessage
	{
		public LevelMoveReason reason;

		public int entityId;

		public LevelEntityType entityType;

		public float x;

		public float y;

		public float z;

		public List<float> targetPosList;

		public float speedRatio;

		public byte dirType;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			reason = (LevelMoveReason)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			entityType = (LevelEntityType)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			x = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			y = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			z = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			targetPosList = (inputStream.HasRemaining() ? inputStream.Read_list_float() : null);
			speedRatio = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			dirType = (byte)(inputStream.HasRemaining() ? inputStream.Read_ubyte() : 0);
		}

		public int GetMessageId()
		{
			return 1002025;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifySyncMove");
			stringBuilder.Append(", reason=");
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
			return stringBuilder.ToString();
		}
	}

	public struct UpdateEntitiesData : IReceiveMessage, IMessage
	{
		public List<LevelEntityPOD> modifiedList;

		public List<int> removedList;

		public LevelEntityShowHideAction showHideAction;

		public bool stopMoveAndSyncPos;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			modifiedList = (inputStream.HasRemaining() ? inputStream.Read_list_pod(LevelEntityPOD.DynamicFactory) : null);
			removedList = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			showHideAction = (LevelEntityShowHideAction)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			stopMoveAndSyncPos = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002026;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.UpdateEntities");
			stringBuilder.Append(", modifiedList=");
			stringBuilder.Append(ListExtensions.ToString(modifiedList));
			stringBuilder.Append(", removedList=");
			stringBuilder.Append(ListExtensions.ToString(removedList));
			stringBuilder.Append(", showHideAction=");
			stringBuilder.Append(showHideAction);
			stringBuilder.Append(", stopMoveAndSyncPos=");
			stringBuilder.Append(stopMoveAndSyncPos);
			return stringBuilder.ToString();
		}
	}

	public struct InteractResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public bool anyExecDone;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			anyExecDone = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002027;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.InteractResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", anyExecDone=");
			stringBuilder.Append(anyExecDone);
			return stringBuilder.ToString();
		}
	}

	public struct LeaveResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002028;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.LeaveResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct JumpResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public float x;

		public float y;

		public float z;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			x = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			y = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			z = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
		}

		public int GetMessageId()
		{
			return 1002029;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.JumpResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", x=");
			stringBuilder.Append(x);
			stringBuilder.Append(", y=");
			stringBuilder.Append(y);
			stringBuilder.Append(", z=");
			stringBuilder.Append(z);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyBattleSettlementData : IReceiveMessage, IMessage
	{
		public BattleSettlementPOD settlementPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			settlementPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleSettlementPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1002030;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyBattleSettlement");
			stringBuilder.Append(", settlementPOD=");
			stringBuilder.Append(settlementPOD);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyShowSpeechBubbleData : IReceiveMessage, IMessage
	{
		public List<int> entityIds;

		public int bubbleGroupId;

		public List<int> validBubbleIds;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityIds = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			bubbleGroupId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			validBubbleIds = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 1002031;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyShowSpeechBubble");
			stringBuilder.Append(", entityIds=");
			stringBuilder.Append(ListExtensions.ToString(entityIds));
			stringBuilder.Append(", bubbleGroupId=");
			stringBuilder.Append(bubbleGroupId);
			stringBuilder.Append(", validBubbleIds=");
			stringBuilder.Append(ListExtensions.ToString(validBubbleIds));
			return stringBuilder.ToString();
		}
	}

	public struct UpdateEntityActivationData : IReceiveMessage, IMessage
	{
		public List<int> entityIdList;

		public bool isActive;

		public int animActionId;

		public bool isSetRotation;

		public int rotationY;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityIdList = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			isActive = inputStream.HasRemaining() && inputStream.Read_boolean();
			animActionId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isSetRotation = inputStream.HasRemaining() && inputStream.Read_boolean();
			rotationY = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002032;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.UpdateEntityActivation");
			stringBuilder.Append(", entityIdList=");
			stringBuilder.Append(ListExtensions.ToString(entityIdList));
			stringBuilder.Append(", isActive=");
			stringBuilder.Append(isActive);
			stringBuilder.Append(", animActionId=");
			stringBuilder.Append(animActionId);
			stringBuilder.Append(", isSetRotation=");
			stringBuilder.Append(isSetRotation);
			stringBuilder.Append(", rotationY=");
			stringBuilder.Append(rotationY);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyActivateElevatorData : IReceiveMessage, IMessage
	{
		public int elevatorEntityId;

		public int targetFloor;

		public bool isRidingMode;

		public bool isMoveState;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			elevatorEntityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			targetFloor = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isRidingMode = inputStream.HasRemaining() && inputStream.Read_boolean();
			isMoveState = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002033;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyActivateElevator");
			stringBuilder.Append(", elevatorEntityId=");
			stringBuilder.Append(elevatorEntityId);
			stringBuilder.Append(", targetFloor=");
			stringBuilder.Append(targetFloor);
			stringBuilder.Append(", isRidingMode=");
			stringBuilder.Append(isRidingMode);
			stringBuilder.Append(", isMoveState=");
			stringBuilder.Append(isMoveState);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyStartCameraMotionData : IReceiveMessage, IMessage
	{
		public int levelScreenSwitchCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			levelScreenSwitchCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002034;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyStartCameraMotion");
			stringBuilder.Append(", levelScreenSwitchCid=");
			stringBuilder.Append(levelScreenSwitchCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyEntityObstacleChangeData : IReceiveMessage, IMessage
	{
		public List<int> entityIds;

		public bool isObstacleActive;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityIds = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			isObstacleActive = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002035;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyEntityObstacleChange");
			stringBuilder.Append(", entityIds=");
			stringBuilder.Append(ListExtensions.ToString(entityIds));
			stringBuilder.Append(", isObstacleActive=");
			stringBuilder.Append(isObstacleActive);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPlayEntityAnimActionData : IReceiveMessage, IMessage
	{
		public List<int> entityIds;

		public int actionId;

		public bool isOneTime;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityIds = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			actionId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isOneTime = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002036;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyPlayEntityAnimAction");
			stringBuilder.Append(", entityIds=");
			stringBuilder.Append(ListExtensions.ToString(entityIds));
			stringBuilder.Append(", actionId=");
			stringBuilder.Append(actionId);
			stringBuilder.Append(", isOneTime=");
			stringBuilder.Append(isOneTime);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyLevelTimeShowChangeData : IReceiveMessage, IMessage
	{
		public int timeHour;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			timeHour = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002037;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyLevelTimeShowChange");
			stringBuilder.Append(", timeHour=");
			stringBuilder.Append(timeHour);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChangeSceneEffectData : IReceiveMessage, IMessage
	{
		public int entityId;

		public int sceneEffectId;

		public bool isAdd;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			sceneEffectId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isAdd = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002038;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyChangeSceneEffect");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", sceneEffectId=");
			stringBuilder.Append(sceneEffectId);
			stringBuilder.Append(", isAdd=");
			stringBuilder.Append(isAdd);
			return stringBuilder.ToString();
		}
	}

	public struct UpdateEntityRotationYData : IReceiveMessage, IMessage
	{
		public int entityId;

		public LevelEntityType entityType;

		public int rotationY;

		public bool isInstantly;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			entityType = (LevelEntityType)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			rotationY = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isInstantly = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002039;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.UpdateEntityRotationY");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", entityType=");
			stringBuilder.Append(entityType);
			stringBuilder.Append(", rotationY=");
			stringBuilder.Append(rotationY);
			stringBuilder.Append(", isInstantly=");
			stringBuilder.Append(isInstantly);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyActiveCheckPointData : IReceiveMessage, IMessage
	{
		public int entityId;

		public bool isActive;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isActive = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002040;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyActiveCheckPoint");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", isActive=");
			stringBuilder.Append(isActive);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyBuffChangeData : IReceiveMessage, IMessage
	{
		public List<LevelBuffChangePOD> changes;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			changes = (inputStream.HasRemaining() ? inputStream.Read_list_pod(LevelBuffChangePOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1002041;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyBuffChange");
			stringBuilder.Append(", changes=");
			stringBuilder.Append(ListExtensions.ToString(changes));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyCustomBgmChangeData : IReceiveMessage, IMessage
	{
		public int bgmAudioCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			bgmAudioCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002042;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyCustomBgmChange");
			stringBuilder.Append(", bgmAudioCid=");
			stringBuilder.Append(bgmAudioCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyStartStoryDialogData : IReceiveMessage, IMessage
	{
		public int cid;

		public int jumpCid;

		public int entityId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			jumpCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002043;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyStartStoryDialog");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", jumpCid=");
			stringBuilder.Append(jumpCid);
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			return stringBuilder.ToString();
		}
	}

	public struct RepoStoryDialogSelectionResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002044;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.RepoStoryDialogSelectionResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChangeLevelParamData : IReceiveMessage, IMessage
	{
		public int key;

		public int value;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			key = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			value = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002045;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyChangeLevelParam");
			stringBuilder.Append(", key=");
			stringBuilder.Append(key);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyHeroFollowerChangeData : IReceiveMessage, IMessage
	{
		public int id;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002046;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyHeroFollowerChange");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChangePlayerCameraData : IReceiveMessage, IMessage
	{
		public int cameraCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cameraCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002047;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyChangePlayerCamera");
			stringBuilder.Append(", cameraCid=");
			stringBuilder.Append(cameraCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChangeWeatherData : IReceiveMessage, IMessage
	{
		public int id;

		public int weatherType;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			weatherType = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002048;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyChangeWeather");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", weatherType=");
			stringBuilder.Append(weatherType);
			return stringBuilder.ToString();
		}
	}

	public struct GetMapEntitiesResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<LevelEntityMapPOD> entities;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			entities = (inputStream.HasRemaining() ? inputStream.Read_list_pod(LevelEntityMapPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1002049;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.GetMapEntitiesResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", entities=");
			stringBuilder.Append(ListExtensions.ToString(entities));
			return stringBuilder.ToString();
		}
	}

	public struct UpdateEntityAlertData : IReceiveMessage, IMessage
	{
		public int entityId;

		public int targetEntityId;

		public int alertValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			targetEntityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			alertValue = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002050;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.UpdateEntityAlert");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", targetEntityId=");
			stringBuilder.Append(targetEntityId);
			stringBuilder.Append(", alertValue=");
			stringBuilder.Append(alertValue);
			return stringBuilder.ToString();
		}
	}

	public struct UpdateHeroCarrierData : IReceiveMessage, IMessage
	{
		public int heroEntityId;

		public int entityId;

		public bool forbiddenMove;

		public bool isRemoved;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			heroEntityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			forbiddenMove = inputStream.HasRemaining() && inputStream.Read_boolean();
			isRemoved = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002051;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.UpdateHeroCarrier");
			stringBuilder.Append(", heroEntityId=");
			stringBuilder.Append(heroEntityId);
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", forbiddenMove=");
			stringBuilder.Append(forbiddenMove);
			stringBuilder.Append(", isRemoved=");
			stringBuilder.Append(isRemoved);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyLeaderHeroChangedData : IReceiveMessage, IMessage
	{
		public int heroEntityId;

		public LevelHeroPOD leaderHeroPOD;

		public int dirEuler;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			heroEntityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			leaderHeroPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(LevelHeroPOD.DynamicFactory) : null);
			dirEuler = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002052;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyLeaderHeroChanged");
			stringBuilder.Append(", heroEntityId=");
			stringBuilder.Append(heroEntityId);
			stringBuilder.Append(", leaderHeroPOD=");
			stringBuilder.Append(leaderHeroPOD);
			stringBuilder.Append(", dirEuler=");
			stringBuilder.Append(dirEuler);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyStartItemSubmitData : IReceiveMessage, IMessage
	{
		public int itemSubmitCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			itemSubmitCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002053;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyStartItemSubmit");
			stringBuilder.Append(", itemSubmitCid=");
			stringBuilder.Append(itemSubmitCid);
			return stringBuilder.ToString();
		}
	}

	public struct ConfirmItemSubmitResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public bool isPass;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isPass = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002054;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.ConfirmItemSubmitResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", isPass=");
			stringBuilder.Append(isPass);
			return stringBuilder.ToString();
		}
	}

	public struct AcceptQuestResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002055;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.AcceptQuestResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyDropData : IReceiveMessage, IMessage
	{
		public int srcEntityId;

		public List<ItemShowPOD> items;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			srcEntityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			items = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1002056;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyDrop");
			stringBuilder.Append(", srcEntityId=");
			stringBuilder.Append(srcEntityId);
			stringBuilder.Append(", items=");
			stringBuilder.Append(ListExtensions.ToString(items));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyClearHeroBuffData : IReceiveMessage, IMessage
	{
		public long pid;

		public long heroId;

		public bool isForceClearAll;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			heroId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			isForceClearAll = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002057;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyClearHeroBuff");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", heroId=");
			stringBuilder.Append(heroId);
			stringBuilder.Append(", isForceClearAll=");
			stringBuilder.Append(isForceClearAll);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyTeamWipeData : IReceiveMessage, IMessage
	{
		public long pid;

		public long leaderHeroId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			leaderHeroId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1002058;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyTeamWipe");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", leaderHeroId=");
			stringBuilder.Append(leaderHeroId);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyHeroesAttrData : IReceiveMessage, IMessage
	{
		public long pid;

		public List<LevelHeroAttrSyncPOD> heroAttrs;

		public AttrChangeReason reason;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			heroAttrs = (inputStream.HasRemaining() ? inputStream.Read_list_pod(LevelHeroAttrSyncPOD.DynamicFactory) : null);
			reason = (AttrChangeReason)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
		}

		public int GetMessageId()
		{
			return 1002059;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyHeroesAttr");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", heroAttrs=");
			stringBuilder.Append(ListExtensions.ToString(heroAttrs));
			stringBuilder.Append(", reason=");
			stringBuilder.Append(reason);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPlayOrStopEntityEffectData : IReceiveMessage, IMessage
	{
		public int singleEntityId;

		public List<int> multiEntityIds;

		public int effectResCid;

		public int bindPointCid;

		public bool isAdd;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			singleEntityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			multiEntityIds = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			effectResCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			bindPointCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			isAdd = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002060;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyPlayOrStopEntityEffect");
			stringBuilder.Append(", singleEntityId=");
			stringBuilder.Append(singleEntityId);
			stringBuilder.Append(", multiEntityIds=");
			stringBuilder.Append(ListExtensions.ToString(multiEntityIds));
			stringBuilder.Append(", effectResCid=");
			stringBuilder.Append(effectResCid);
			stringBuilder.Append(", bindPointCid=");
			stringBuilder.Append(bindPointCid);
			stringBuilder.Append(", isAdd=");
			stringBuilder.Append(isAdd);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyReviveData : IReceiveMessage, IMessage
	{
		public long pid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1002061;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyRevive");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			return stringBuilder.ToString();
		}
	}

	public struct RequestReviveResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002062;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.RequestReviveResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct MarkTrackingEntityResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002063;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.MarkTrackingEntityResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPushEntityData : IReceiveMessage, IMessage
	{
		public int entityId;

		public int maxDistance;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			maxDistance = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002064;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyPushEntity");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", maxDistance=");
			stringBuilder.Append(maxDistance);
			return stringBuilder.ToString();
		}
	}

	public struct SwitchPhasingResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002065;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.SwitchPhasingResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyStartMiniGameData : IReceiveMessage, IMessage
	{
		public MiniGameType type;

		public int miniGameCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			type = (MiniGameType)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			miniGameCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002066;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyStartMiniGame");
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", miniGameCid=");
			stringBuilder.Append(miniGameCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChangeEntityAudioData : IReceiveMessage, IMessage
	{
		public List<int> entities;

		public int loopAudioCid;

		public int shortLivedAudioCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entities = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			loopAudioCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			shortLivedAudioCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002067;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyChangeEntityAudio");
			stringBuilder.Append(", entities=");
			stringBuilder.Append(ListExtensions.ToString(entities));
			stringBuilder.Append(", loopAudioCid=");
			stringBuilder.Append(loopAudioCid);
			stringBuilder.Append(", shortLivedAudioCid=");
			stringBuilder.Append(shortLivedAudioCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyFormationChangeData : IReceiveMessage, IMessage
	{
		public long pid;

		public List<LevelHeroPOD> formationHeroes;

		public long leaderHeroId;

		public bool isFormationChange;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			formationHeroes = (inputStream.HasRemaining() ? inputStream.Read_list_pod(LevelHeroPOD.DynamicFactory) : null);
			leaderHeroId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			isFormationChange = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002068;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyFormationChange");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", formationHeroes=");
			stringBuilder.Append(ListExtensions.ToString(formationHeroes));
			stringBuilder.Append(", leaderHeroId=");
			stringBuilder.Append(leaderHeroId);
			stringBuilder.Append(", isFormationChange=");
			stringBuilder.Append(isFormationChange);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChangeCustomEntityCidData : IReceiveMessage, IMessage
	{
		public List<int> entityIdList;

		public int entityCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityIdList = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			entityCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002069;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyChangeCustomEntityCid");
			stringBuilder.Append(", entityIdList=");
			stringBuilder.Append(ListExtensions.ToString(entityIdList));
			stringBuilder.Append(", entityCid=");
			stringBuilder.Append(entityCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyChangeSceneAssetData : IReceiveMessage, IMessage
	{
		public int regionCid;

		public int sceneCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			regionCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			sceneCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002070;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyChangeSceneAsset");
			stringBuilder.Append(", regionCid=");
			stringBuilder.Append(regionCid);
			stringBuilder.Append(", sceneCid=");
			stringBuilder.Append(sceneCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyMonsterAttackData : IReceiveMessage, IMessage
	{
		public long targetPid;

		public int enemyEntityId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			targetPid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			enemyEntityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002071;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyMonsterAttack");
			stringBuilder.Append(", targetPid=");
			stringBuilder.Append(targetPid);
			stringBuilder.Append(", enemyEntityId=");
			stringBuilder.Append(enemyEntityId);
			return stringBuilder.ToString();
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct NotifyRefreshPushEntityGridData : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage _package)
		{
			_ = _package.InputStream;
		}

		public int GetMessageId()
		{
			return 1002072;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyRefreshPushEntityGrid");
			return stringBuilder.ToString();
		}
	}

	public struct NotifyMonsterChasingStateData : IReceiveMessage, IMessage
	{
		public int entityId;

		public long targetPid;

		public bool isChasing;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entityId = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			targetPid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			isChasing = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1002073;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyMonsterChasingState");
			stringBuilder.Append(", entityId=");
			stringBuilder.Append(entityId);
			stringBuilder.Append(", targetPid=");
			stringBuilder.Append(targetPid);
			stringBuilder.Append(", isChasing=");
			stringBuilder.Append(isChasing);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPlaySmallTheatreData : IReceiveMessage, IMessage
	{
		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002074;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyPlaySmallTheatre");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyCameraShakeData : IReceiveMessage, IMessage
	{
		public int index;

		public int duration;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			index = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			duration = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002075;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyCameraShake");
			stringBuilder.Append(", index=");
			stringBuilder.Append(index);
			stringBuilder.Append(", duration=");
			stringBuilder.Append(duration);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyShowEntityDescriptionUIData : IReceiveMessage, IMessage
	{
		public int cid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002076;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyShowEntityDescriptionUI");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyMapUIEntityIconChangeData : IReceiveMessage, IMessage
	{
		public List<int> entities;

		public int mapUIEntityCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			entities = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			mapUIEntityCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002077;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyMapUIEntityIconChange");
			stringBuilder.Append(", entities=");
			stringBuilder.Append(ListExtensions.ToString(entities));
			stringBuilder.Append(", mapUIEntityCid=");
			stringBuilder.Append(mapUIEntityCid);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyStartGuideBattleData : IReceiveMessage, IMessage
	{
		public int cid;

		public int conectingLoadingType;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			conectingLoadingType = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002082;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifyStartGuideBattle");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", conectingLoadingType=");
			stringBuilder.Append(conectingLoadingType);
			return stringBuilder.ToString();
		}
	}

	public struct UpdatePlayerOccupationData : IReceiveMessage, IMessage
	{
		public long pid;

		public long status;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			status = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1002083;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.UpdatePlayerOccupation");
			stringBuilder.Append(", pid=");
			stringBuilder.Append(pid);
			stringBuilder.Append(", status=");
			stringBuilder.Append(status);
			return stringBuilder.ToString();
		}
	}

	public struct NotifySystemMessageData : IReceiveMessage, IMessage
	{
		public LogicSimulateSysMsgType type;

		public int paramNum;

		public int dynParam1;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			type = (LogicSimulateSysMsgType)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			paramNum = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			dynParam1 = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1002084;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LevelLogic.NotifySystemMessage");
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", paramNum=");
			stringBuilder.Append(paramNum);
			stringBuilder.Append(", dynParam1=");
			stringBuilder.Append(dynParam1);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction NotifyEnter_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyEnterData> messageWrapper = (MessageWrapper<NotifyEnterData>)wrapper;
			SC_NotifyEnter(session, messageWrapper.message.level);
			MessageWrapperPool<NotifyEnterData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction ReadyToStartResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReadyToStartResultData> messageWrapper = (MessageWrapper<ReadyToStartResultData>)wrapper;
			SC_ReadyToStartResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReadyToStartResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyStart_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartData> messageWrapper = (MessageWrapper<NotifyStartData>)wrapper;
			SC_NotifyStart(session);
			MessageWrapperPool<NotifyStartData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyLeave_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyLeaveData> messageWrapper = (MessageWrapper<NotifyLeaveData>)wrapper;
			SC_NotifyLeave(session, messageWrapper.message.outRegionCid, messageWrapper.message.outPortalMcid, messageWrapper.message.anotherLevelCid);
			MessageWrapperPool<NotifyLeaveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction EnterRegionResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<EnterRegionResultData> messageWrapper = (MessageWrapper<EnterRegionResultData>)wrapper;
			SC_EnterRegionResult(session, ref messageWrapper.message);
			MessageWrapperPool<EnterRegionResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyEnterRegion_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyEnterRegionData> messageWrapper = (MessageWrapper<NotifyEnterRegionData>)wrapper;
			SC_NotifyEnterRegion(session, messageWrapper.message.region);
			MessageWrapperPool<NotifyEnterRegionData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifySyncMove_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifySyncMoveData> messageWrapper = (MessageWrapper<NotifySyncMoveData>)wrapper;
			SC_NotifySyncMove(session, messageWrapper.message.reason, messageWrapper.message.entityId, messageWrapper.message.entityType, messageWrapper.message.x, messageWrapper.message.y, messageWrapper.message.z, messageWrapper.message.targetPosList, messageWrapper.message.speedRatio, messageWrapper.message.dirType);
			MessageWrapperPool<NotifySyncMoveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction UpdateEntities_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdateEntitiesData> messageWrapper = (MessageWrapper<UpdateEntitiesData>)wrapper;
			SC_UpdateEntities(session, messageWrapper.message.modifiedList, messageWrapper.message.removedList, messageWrapper.message.showHideAction, messageWrapper.message.stopMoveAndSyncPos);
			MessageWrapperPool<UpdateEntitiesData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction InteractResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<InteractResultData> messageWrapper = (MessageWrapper<InteractResultData>)wrapper;
			SC_InteractResult(session, ref messageWrapper.message);
			MessageWrapperPool<InteractResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction LeaveResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LeaveResultData> messageWrapper = (MessageWrapper<LeaveResultData>)wrapper;
			SC_LeaveResult(session, ref messageWrapper.message);
			MessageWrapperPool<LeaveResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction JumpResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<JumpResultData> messageWrapper = (MessageWrapper<JumpResultData>)wrapper;
			SC_JumpResult(session, ref messageWrapper.message);
			MessageWrapperPool<JumpResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyBattleSettlement_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyBattleSettlementData> messageWrapper = (MessageWrapper<NotifyBattleSettlementData>)wrapper;
			SC_NotifyBattleSettlement(session, messageWrapper.message.settlementPOD);
			MessageWrapperPool<NotifyBattleSettlementData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyShowSpeechBubble_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyShowSpeechBubbleData> messageWrapper = (MessageWrapper<NotifyShowSpeechBubbleData>)wrapper;
			SC_NotifyShowSpeechBubble(session, messageWrapper.message.entityIds, messageWrapper.message.bubbleGroupId, messageWrapper.message.validBubbleIds);
			MessageWrapperPool<NotifyShowSpeechBubbleData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction UpdateEntityActivation_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdateEntityActivationData> messageWrapper = (MessageWrapper<UpdateEntityActivationData>)wrapper;
			SC_UpdateEntityActivation(session, messageWrapper.message.entityIdList, messageWrapper.message.isActive, messageWrapper.message.animActionId, messageWrapper.message.isSetRotation, messageWrapper.message.rotationY);
			MessageWrapperPool<UpdateEntityActivationData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyActivateElevator_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyActivateElevatorData> messageWrapper = (MessageWrapper<NotifyActivateElevatorData>)wrapper;
			SC_NotifyActivateElevator(session, messageWrapper.message.elevatorEntityId, messageWrapper.message.targetFloor, messageWrapper.message.isRidingMode, messageWrapper.message.isMoveState);
			MessageWrapperPool<NotifyActivateElevatorData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyStartCameraMotion_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartCameraMotionData> messageWrapper = (MessageWrapper<NotifyStartCameraMotionData>)wrapper;
			SC_NotifyStartCameraMotion(session, messageWrapper.message.levelScreenSwitchCid);
			MessageWrapperPool<NotifyStartCameraMotionData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyEntityObstacleChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyEntityObstacleChangeData> messageWrapper = (MessageWrapper<NotifyEntityObstacleChangeData>)wrapper;
			SC_NotifyEntityObstacleChange(session, messageWrapper.message.entityIds, messageWrapper.message.isObstacleActive);
			MessageWrapperPool<NotifyEntityObstacleChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyPlayEntityAnimAction_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPlayEntityAnimActionData> messageWrapper = (MessageWrapper<NotifyPlayEntityAnimActionData>)wrapper;
			SC_NotifyPlayEntityAnimAction(session, messageWrapper.message.entityIds, messageWrapper.message.actionId, messageWrapper.message.isOneTime);
			MessageWrapperPool<NotifyPlayEntityAnimActionData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyLevelTimeShowChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyLevelTimeShowChangeData> messageWrapper = (MessageWrapper<NotifyLevelTimeShowChangeData>)wrapper;
			SC_NotifyLevelTimeShowChange(session, messageWrapper.message.timeHour);
			MessageWrapperPool<NotifyLevelTimeShowChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyChangeSceneEffect_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChangeSceneEffectData> messageWrapper = (MessageWrapper<NotifyChangeSceneEffectData>)wrapper;
			SC_NotifyChangeSceneEffect(session, messageWrapper.message.entityId, messageWrapper.message.sceneEffectId, messageWrapper.message.isAdd);
			MessageWrapperPool<NotifyChangeSceneEffectData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction UpdateEntityRotationY_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdateEntityRotationYData> messageWrapper = (MessageWrapper<UpdateEntityRotationYData>)wrapper;
			SC_UpdateEntityRotationY(session, messageWrapper.message.entityId, messageWrapper.message.entityType, messageWrapper.message.rotationY, messageWrapper.message.isInstantly);
			MessageWrapperPool<UpdateEntityRotationYData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyActiveCheckPoint_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyActiveCheckPointData> messageWrapper = (MessageWrapper<NotifyActiveCheckPointData>)wrapper;
			SC_NotifyActiveCheckPoint(session, messageWrapper.message.entityId, messageWrapper.message.isActive);
			MessageWrapperPool<NotifyActiveCheckPointData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyBuffChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyBuffChangeData> messageWrapper = (MessageWrapper<NotifyBuffChangeData>)wrapper;
			SC_NotifyBuffChange(session, messageWrapper.message.changes);
			MessageWrapperPool<NotifyBuffChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyCustomBgmChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyCustomBgmChangeData> messageWrapper = (MessageWrapper<NotifyCustomBgmChangeData>)wrapper;
			SC_NotifyCustomBgmChange(session, messageWrapper.message.bgmAudioCid);
			MessageWrapperPool<NotifyCustomBgmChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyStartStoryDialog_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartStoryDialogData> messageWrapper = (MessageWrapper<NotifyStartStoryDialogData>)wrapper;
			SC_NotifyStartStoryDialog(session, messageWrapper.message.cid, messageWrapper.message.jumpCid, messageWrapper.message.entityId);
			MessageWrapperPool<NotifyStartStoryDialogData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction RepoStoryDialogSelectionResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RepoStoryDialogSelectionResultData> messageWrapper = (MessageWrapper<RepoStoryDialogSelectionResultData>)wrapper;
			SC_RepoStoryDialogSelectionResult(session, ref messageWrapper.message);
			MessageWrapperPool<RepoStoryDialogSelectionResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyChangeLevelParam_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChangeLevelParamData> messageWrapper = (MessageWrapper<NotifyChangeLevelParamData>)wrapper;
			SC_NotifyChangeLevelParam(session, messageWrapper.message.key, messageWrapper.message.value);
			MessageWrapperPool<NotifyChangeLevelParamData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyHeroFollowerChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyHeroFollowerChangeData> messageWrapper = (MessageWrapper<NotifyHeroFollowerChangeData>)wrapper;
			SC_NotifyHeroFollowerChange(session, messageWrapper.message.id);
			MessageWrapperPool<NotifyHeroFollowerChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyChangePlayerCamera_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChangePlayerCameraData> messageWrapper = (MessageWrapper<NotifyChangePlayerCameraData>)wrapper;
			SC_NotifyChangePlayerCamera(session, messageWrapper.message.cameraCid);
			MessageWrapperPool<NotifyChangePlayerCameraData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyChangeWeather_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChangeWeatherData> messageWrapper = (MessageWrapper<NotifyChangeWeatherData>)wrapper;
			SC_NotifyChangeWeather(session, messageWrapper.message.id, messageWrapper.message.weatherType);
			MessageWrapperPool<NotifyChangeWeatherData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction GetMapEntitiesResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetMapEntitiesResultData> messageWrapper = (MessageWrapper<GetMapEntitiesResultData>)wrapper;
			SC_GetMapEntitiesResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetMapEntitiesResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction UpdateEntityAlert_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdateEntityAlertData> messageWrapper = (MessageWrapper<UpdateEntityAlertData>)wrapper;
			SC_UpdateEntityAlert(session, messageWrapper.message.entityId, messageWrapper.message.targetEntityId, messageWrapper.message.alertValue);
			MessageWrapperPool<UpdateEntityAlertData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction UpdateHeroCarrier_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdateHeroCarrierData> messageWrapper = (MessageWrapper<UpdateHeroCarrierData>)wrapper;
			SC_UpdateHeroCarrier(session, messageWrapper.message.heroEntityId, messageWrapper.message.entityId, messageWrapper.message.forbiddenMove, messageWrapper.message.isRemoved);
			MessageWrapperPool<UpdateHeroCarrierData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyLeaderHeroChanged_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyLeaderHeroChangedData> messageWrapper = (MessageWrapper<NotifyLeaderHeroChangedData>)wrapper;
			SC_NotifyLeaderHeroChanged(session, messageWrapper.message.heroEntityId, messageWrapper.message.leaderHeroPOD, messageWrapper.message.dirEuler);
			MessageWrapperPool<NotifyLeaderHeroChangedData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyStartItemSubmit_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartItemSubmitData> messageWrapper = (MessageWrapper<NotifyStartItemSubmitData>)wrapper;
			SC_NotifyStartItemSubmit(session, messageWrapper.message.itemSubmitCid);
			MessageWrapperPool<NotifyStartItemSubmitData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction ConfirmItemSubmitResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ConfirmItemSubmitResultData> messageWrapper = (MessageWrapper<ConfirmItemSubmitResultData>)wrapper;
			SC_ConfirmItemSubmitResult(session, ref messageWrapper.message);
			MessageWrapperPool<ConfirmItemSubmitResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction AcceptQuestResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<AcceptQuestResultData> messageWrapper = (MessageWrapper<AcceptQuestResultData>)wrapper;
			SC_AcceptQuestResult(session, ref messageWrapper.message);
			MessageWrapperPool<AcceptQuestResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyDrop_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyDropData> messageWrapper = (MessageWrapper<NotifyDropData>)wrapper;
			SC_NotifyDrop(session, messageWrapper.message.srcEntityId, messageWrapper.message.items);
			MessageWrapperPool<NotifyDropData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyClearHeroBuff_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyClearHeroBuffData> messageWrapper = (MessageWrapper<NotifyClearHeroBuffData>)wrapper;
			SC_NotifyClearHeroBuff(session, messageWrapper.message.pid, messageWrapper.message.heroId, messageWrapper.message.isForceClearAll);
			MessageWrapperPool<NotifyClearHeroBuffData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyTeamWipe_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyTeamWipeData> messageWrapper = (MessageWrapper<NotifyTeamWipeData>)wrapper;
			SC_NotifyTeamWipe(session, messageWrapper.message.pid, messageWrapper.message.leaderHeroId);
			MessageWrapperPool<NotifyTeamWipeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyHeroesAttr_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyHeroesAttrData> messageWrapper = (MessageWrapper<NotifyHeroesAttrData>)wrapper;
			SC_NotifyHeroesAttr(session, messageWrapper.message.pid, messageWrapper.message.heroAttrs, messageWrapper.message.reason);
			MessageWrapperPool<NotifyHeroesAttrData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyPlayOrStopEntityEffect_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPlayOrStopEntityEffectData> messageWrapper = (MessageWrapper<NotifyPlayOrStopEntityEffectData>)wrapper;
			SC_NotifyPlayOrStopEntityEffect(session, messageWrapper.message.singleEntityId, messageWrapper.message.multiEntityIds, messageWrapper.message.effectResCid, messageWrapper.message.bindPointCid, messageWrapper.message.isAdd);
			MessageWrapperPool<NotifyPlayOrStopEntityEffectData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyRevive_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyReviveData> messageWrapper = (MessageWrapper<NotifyReviveData>)wrapper;
			SC_NotifyRevive(session, messageWrapper.message.pid);
			MessageWrapperPool<NotifyReviveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction RequestReviveResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RequestReviveResultData> messageWrapper = (MessageWrapper<RequestReviveResultData>)wrapper;
			SC_RequestReviveResult(session, ref messageWrapper.message);
			MessageWrapperPool<RequestReviveResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction MarkTrackingEntityResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<MarkTrackingEntityResultData> messageWrapper = (MessageWrapper<MarkTrackingEntityResultData>)wrapper;
			SC_MarkTrackingEntityResult(session, ref messageWrapper.message);
			MessageWrapperPool<MarkTrackingEntityResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyPushEntity_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPushEntityData> messageWrapper = (MessageWrapper<NotifyPushEntityData>)wrapper;
			SC_NotifyPushEntity(session, messageWrapper.message.entityId, messageWrapper.message.maxDistance);
			MessageWrapperPool<NotifyPushEntityData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction SwitchPhasingResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SwitchPhasingResultData> messageWrapper = (MessageWrapper<SwitchPhasingResultData>)wrapper;
			SC_SwitchPhasingResult(session, ref messageWrapper.message);
			MessageWrapperPool<SwitchPhasingResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyStartMiniGame_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartMiniGameData> messageWrapper = (MessageWrapper<NotifyStartMiniGameData>)wrapper;
			SC_NotifyStartMiniGame(session, messageWrapper.message.type, messageWrapper.message.miniGameCid);
			MessageWrapperPool<NotifyStartMiniGameData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyChangeEntityAudio_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChangeEntityAudioData> messageWrapper = (MessageWrapper<NotifyChangeEntityAudioData>)wrapper;
			SC_NotifyChangeEntityAudio(session, messageWrapper.message.entities, messageWrapper.message.loopAudioCid, messageWrapper.message.shortLivedAudioCid);
			MessageWrapperPool<NotifyChangeEntityAudioData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyFormationChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyFormationChangeData> messageWrapper = (MessageWrapper<NotifyFormationChangeData>)wrapper;
			SC_NotifyFormationChange(session, messageWrapper.message.pid, messageWrapper.message.formationHeroes, messageWrapper.message.leaderHeroId, messageWrapper.message.isFormationChange);
			MessageWrapperPool<NotifyFormationChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyChangeCustomEntityCid_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChangeCustomEntityCidData> messageWrapper = (MessageWrapper<NotifyChangeCustomEntityCidData>)wrapper;
			SC_NotifyChangeCustomEntityCid(session, messageWrapper.message.entityIdList, messageWrapper.message.entityCid);
			MessageWrapperPool<NotifyChangeCustomEntityCidData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyChangeSceneAsset_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyChangeSceneAssetData> messageWrapper = (MessageWrapper<NotifyChangeSceneAssetData>)wrapper;
			SC_NotifyChangeSceneAsset(session, messageWrapper.message.regionCid, messageWrapper.message.sceneCid);
			MessageWrapperPool<NotifyChangeSceneAssetData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyMonsterAttack_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyMonsterAttackData> messageWrapper = (MessageWrapper<NotifyMonsterAttackData>)wrapper;
			SC_NotifyMonsterAttack(session, messageWrapper.message.targetPid, messageWrapper.message.enemyEntityId);
			MessageWrapperPool<NotifyMonsterAttackData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyRefreshPushEntityGrid_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyRefreshPushEntityGridData> messageWrapper = (MessageWrapper<NotifyRefreshPushEntityGridData>)wrapper;
			SC_NotifyRefreshPushEntityGrid(session);
			MessageWrapperPool<NotifyRefreshPushEntityGridData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyMonsterChasingState_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyMonsterChasingStateData> messageWrapper = (MessageWrapper<NotifyMonsterChasingStateData>)wrapper;
			SC_NotifyMonsterChasingState(session, messageWrapper.message.entityId, messageWrapper.message.targetPid, messageWrapper.message.isChasing);
			MessageWrapperPool<NotifyMonsterChasingStateData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyPlaySmallTheatre_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPlaySmallTheatreData> messageWrapper = (MessageWrapper<NotifyPlaySmallTheatreData>)wrapper;
			SC_NotifyPlaySmallTheatre(session, messageWrapper.message.cid);
			MessageWrapperPool<NotifyPlaySmallTheatreData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyCameraShake_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyCameraShakeData> messageWrapper = (MessageWrapper<NotifyCameraShakeData>)wrapper;
			SC_NotifyCameraShake(session, messageWrapper.message.index, messageWrapper.message.duration);
			MessageWrapperPool<NotifyCameraShakeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyShowEntityDescriptionUI_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyShowEntityDescriptionUIData> messageWrapper = (MessageWrapper<NotifyShowEntityDescriptionUIData>)wrapper;
			SC_NotifyShowEntityDescriptionUI(session, messageWrapper.message.cid);
			MessageWrapperPool<NotifyShowEntityDescriptionUIData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyMapUIEntityIconChange_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyMapUIEntityIconChangeData> messageWrapper = (MessageWrapper<NotifyMapUIEntityIconChangeData>)wrapper;
			SC_NotifyMapUIEntityIconChange(session, messageWrapper.message.entities, messageWrapper.message.mapUIEntityCid);
			MessageWrapperPool<NotifyMapUIEntityIconChangeData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyStartGuideBattle_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartGuideBattleData> messageWrapper = (MessageWrapper<NotifyStartGuideBattleData>)wrapper;
			SC_NotifyStartGuideBattle(session, messageWrapper.message.cid, messageWrapper.message.conectingLoadingType);
			MessageWrapperPool<NotifyStartGuideBattleData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction UpdatePlayerOccupation_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpdatePlayerOccupationData> messageWrapper = (MessageWrapper<UpdatePlayerOccupationData>)wrapper;
			SC_UpdatePlayerOccupation(session, messageWrapper.message.pid, messageWrapper.message.status);
			MessageWrapperPool<UpdatePlayerOccupationData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifySystemMessage_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifySystemMessageData> messageWrapper = (MessageWrapper<NotifySystemMessageData>)wrapper;
			SC_NotifySystemMessage(session, messageWrapper.message.type, messageWrapper.message.paramNum, messageWrapper.message.dynParam1);
			MessageWrapperPool<NotifySystemMessageData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1002019,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyEnterData> messageWrapper = MessageWrapperPool<NotifyEnterData>.Get();
					messageWrapper.Init(session, NotifyEnter_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002020,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReadyToStartResultData> messageWrapper = MessageWrapperPool<ReadyToStartResultData>.Get();
					messageWrapper.Init(session, ReadyToStartResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002021,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartData> messageWrapper = MessageWrapperPool<NotifyStartData>.Get();
					messageWrapper.Init(session, NotifyStart_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002022,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyLeaveData> messageWrapper = MessageWrapperPool<NotifyLeaveData>.Get();
					messageWrapper.Init(session, NotifyLeave_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002023,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<EnterRegionResultData> messageWrapper = MessageWrapperPool<EnterRegionResultData>.Get();
					messageWrapper.Init(session, EnterRegionResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002024,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyEnterRegionData> messageWrapper = MessageWrapperPool<NotifyEnterRegionData>.Get();
					messageWrapper.Init(session, NotifyEnterRegion_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002025,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifySyncMoveData> messageWrapper = MessageWrapperPool<NotifySyncMoveData>.Get();
					messageWrapper.Init(session, NotifySyncMove_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002026,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdateEntitiesData> messageWrapper = MessageWrapperPool<UpdateEntitiesData>.Get();
					messageWrapper.Init(session, UpdateEntities_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002027,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<InteractResultData> messageWrapper = MessageWrapperPool<InteractResultData>.Get();
					messageWrapper.Init(session, InteractResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002028,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LeaveResultData> messageWrapper = MessageWrapperPool<LeaveResultData>.Get();
					messageWrapper.Init(session, LeaveResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002029,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<JumpResultData> messageWrapper = MessageWrapperPool<JumpResultData>.Get();
					messageWrapper.Init(session, JumpResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002030,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyBattleSettlementData> messageWrapper = MessageWrapperPool<NotifyBattleSettlementData>.Get();
					messageWrapper.Init(session, NotifyBattleSettlement_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002031,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyShowSpeechBubbleData> messageWrapper = MessageWrapperPool<NotifyShowSpeechBubbleData>.Get();
					messageWrapper.Init(session, NotifyShowSpeechBubble_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002032,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdateEntityActivationData> messageWrapper = MessageWrapperPool<UpdateEntityActivationData>.Get();
					messageWrapper.Init(session, UpdateEntityActivation_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002033,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyActivateElevatorData> messageWrapper = MessageWrapperPool<NotifyActivateElevatorData>.Get();
					messageWrapper.Init(session, NotifyActivateElevator_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002034,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartCameraMotionData> messageWrapper = MessageWrapperPool<NotifyStartCameraMotionData>.Get();
					messageWrapper.Init(session, NotifyStartCameraMotion_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002035,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyEntityObstacleChangeData> messageWrapper = MessageWrapperPool<NotifyEntityObstacleChangeData>.Get();
					messageWrapper.Init(session, NotifyEntityObstacleChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002036,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPlayEntityAnimActionData> messageWrapper = MessageWrapperPool<NotifyPlayEntityAnimActionData>.Get();
					messageWrapper.Init(session, NotifyPlayEntityAnimAction_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002037,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyLevelTimeShowChangeData> messageWrapper = MessageWrapperPool<NotifyLevelTimeShowChangeData>.Get();
					messageWrapper.Init(session, NotifyLevelTimeShowChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002038,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChangeSceneEffectData> messageWrapper = MessageWrapperPool<NotifyChangeSceneEffectData>.Get();
					messageWrapper.Init(session, NotifyChangeSceneEffect_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002039,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdateEntityRotationYData> messageWrapper = MessageWrapperPool<UpdateEntityRotationYData>.Get();
					messageWrapper.Init(session, UpdateEntityRotationY_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002040,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyActiveCheckPointData> messageWrapper = MessageWrapperPool<NotifyActiveCheckPointData>.Get();
					messageWrapper.Init(session, NotifyActiveCheckPoint_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002041,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyBuffChangeData> messageWrapper = MessageWrapperPool<NotifyBuffChangeData>.Get();
					messageWrapper.Init(session, NotifyBuffChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002042,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyCustomBgmChangeData> messageWrapper = MessageWrapperPool<NotifyCustomBgmChangeData>.Get();
					messageWrapper.Init(session, NotifyCustomBgmChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002043,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartStoryDialogData> messageWrapper = MessageWrapperPool<NotifyStartStoryDialogData>.Get();
					messageWrapper.Init(session, NotifyStartStoryDialog_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002044,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RepoStoryDialogSelectionResultData> messageWrapper = MessageWrapperPool<RepoStoryDialogSelectionResultData>.Get();
					messageWrapper.Init(session, RepoStoryDialogSelectionResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002045,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChangeLevelParamData> messageWrapper = MessageWrapperPool<NotifyChangeLevelParamData>.Get();
					messageWrapper.Init(session, NotifyChangeLevelParam_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002046,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyHeroFollowerChangeData> messageWrapper = MessageWrapperPool<NotifyHeroFollowerChangeData>.Get();
					messageWrapper.Init(session, NotifyHeroFollowerChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002047,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChangePlayerCameraData> messageWrapper = MessageWrapperPool<NotifyChangePlayerCameraData>.Get();
					messageWrapper.Init(session, NotifyChangePlayerCamera_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002048,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChangeWeatherData> messageWrapper = MessageWrapperPool<NotifyChangeWeatherData>.Get();
					messageWrapper.Init(session, NotifyChangeWeather_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002049,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetMapEntitiesResultData> messageWrapper = MessageWrapperPool<GetMapEntitiesResultData>.Get();
					messageWrapper.Init(session, GetMapEntitiesResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002050,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdateEntityAlertData> messageWrapper = MessageWrapperPool<UpdateEntityAlertData>.Get();
					messageWrapper.Init(session, UpdateEntityAlert_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002051,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdateHeroCarrierData> messageWrapper = MessageWrapperPool<UpdateHeroCarrierData>.Get();
					messageWrapper.Init(session, UpdateHeroCarrier_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002052,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyLeaderHeroChangedData> messageWrapper = MessageWrapperPool<NotifyLeaderHeroChangedData>.Get();
					messageWrapper.Init(session, NotifyLeaderHeroChanged_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002053,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartItemSubmitData> messageWrapper = MessageWrapperPool<NotifyStartItemSubmitData>.Get();
					messageWrapper.Init(session, NotifyStartItemSubmit_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002054,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ConfirmItemSubmitResultData> messageWrapper = MessageWrapperPool<ConfirmItemSubmitResultData>.Get();
					messageWrapper.Init(session, ConfirmItemSubmitResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002055,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<AcceptQuestResultData> messageWrapper = MessageWrapperPool<AcceptQuestResultData>.Get();
					messageWrapper.Init(session, AcceptQuestResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002056,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyDropData> messageWrapper = MessageWrapperPool<NotifyDropData>.Get();
					messageWrapper.Init(session, NotifyDrop_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002057,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyClearHeroBuffData> messageWrapper = MessageWrapperPool<NotifyClearHeroBuffData>.Get();
					messageWrapper.Init(session, NotifyClearHeroBuff_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002058,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyTeamWipeData> messageWrapper = MessageWrapperPool<NotifyTeamWipeData>.Get();
					messageWrapper.Init(session, NotifyTeamWipe_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002059,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyHeroesAttrData> messageWrapper = MessageWrapperPool<NotifyHeroesAttrData>.Get();
					messageWrapper.Init(session, NotifyHeroesAttr_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002060,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPlayOrStopEntityEffectData> messageWrapper = MessageWrapperPool<NotifyPlayOrStopEntityEffectData>.Get();
					messageWrapper.Init(session, NotifyPlayOrStopEntityEffect_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002061,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyReviveData> messageWrapper = MessageWrapperPool<NotifyReviveData>.Get();
					messageWrapper.Init(session, NotifyRevive_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002062,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RequestReviveResultData> messageWrapper = MessageWrapperPool<RequestReviveResultData>.Get();
					messageWrapper.Init(session, RequestReviveResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002063,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<MarkTrackingEntityResultData> messageWrapper = MessageWrapperPool<MarkTrackingEntityResultData>.Get();
					messageWrapper.Init(session, MarkTrackingEntityResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002064,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPushEntityData> messageWrapper = MessageWrapperPool<NotifyPushEntityData>.Get();
					messageWrapper.Init(session, NotifyPushEntity_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002065,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SwitchPhasingResultData> messageWrapper = MessageWrapperPool<SwitchPhasingResultData>.Get();
					messageWrapper.Init(session, SwitchPhasingResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002066,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartMiniGameData> messageWrapper = MessageWrapperPool<NotifyStartMiniGameData>.Get();
					messageWrapper.Init(session, NotifyStartMiniGame_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002067,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChangeEntityAudioData> messageWrapper = MessageWrapperPool<NotifyChangeEntityAudioData>.Get();
					messageWrapper.Init(session, NotifyChangeEntityAudio_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002068,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyFormationChangeData> messageWrapper = MessageWrapperPool<NotifyFormationChangeData>.Get();
					messageWrapper.Init(session, NotifyFormationChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002069,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChangeCustomEntityCidData> messageWrapper = MessageWrapperPool<NotifyChangeCustomEntityCidData>.Get();
					messageWrapper.Init(session, NotifyChangeCustomEntityCid_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002070,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyChangeSceneAssetData> messageWrapper = MessageWrapperPool<NotifyChangeSceneAssetData>.Get();
					messageWrapper.Init(session, NotifyChangeSceneAsset_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002071,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyMonsterAttackData> messageWrapper = MessageWrapperPool<NotifyMonsterAttackData>.Get();
					messageWrapper.Init(session, NotifyMonsterAttack_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002072,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyRefreshPushEntityGridData> messageWrapper = MessageWrapperPool<NotifyRefreshPushEntityGridData>.Get();
					messageWrapper.Init(session, NotifyRefreshPushEntityGrid_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002073,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyMonsterChasingStateData> messageWrapper = MessageWrapperPool<NotifyMonsterChasingStateData>.Get();
					messageWrapper.Init(session, NotifyMonsterChasingState_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002074,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPlaySmallTheatreData> messageWrapper = MessageWrapperPool<NotifyPlaySmallTheatreData>.Get();
					messageWrapper.Init(session, NotifyPlaySmallTheatre_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002075,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyCameraShakeData> messageWrapper = MessageWrapperPool<NotifyCameraShakeData>.Get();
					messageWrapper.Init(session, NotifyCameraShake_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002076,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyShowEntityDescriptionUIData> messageWrapper = MessageWrapperPool<NotifyShowEntityDescriptionUIData>.Get();
					messageWrapper.Init(session, NotifyShowEntityDescriptionUI_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002077,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyMapUIEntityIconChangeData> messageWrapper = MessageWrapperPool<NotifyMapUIEntityIconChangeData>.Get();
					messageWrapper.Init(session, NotifyMapUIEntityIconChange_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002082,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartGuideBattleData> messageWrapper = MessageWrapperPool<NotifyStartGuideBattleData>.Get();
					messageWrapper.Init(session, NotifyStartGuideBattle_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002083,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpdatePlayerOccupationData> messageWrapper = MessageWrapperPool<UpdatePlayerOccupationData>.Get();
					messageWrapper.Init(session, UpdatePlayerOccupation_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1002084,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifySystemMessageData> messageWrapper = MessageWrapperPool<NotifySystemMessageData>.Get();
					messageWrapper.Init(session, NotifySystemMessage_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	protected void SC_NotifyEnter(ISession session, EnterLevelPOD level);

	void SC_ReadyToStartResult(ISession session, ref ReadyToStartResultData message)
	{
		_SC_ReadyToStartResult(session, ref message);
	}

	void _SC_ReadyToStartResult(ISession session, ref ReadyToStartResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002020, message.code);
		Singleton<MsgAsyncAwaiter<ReadyToStartResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyStart(ISession session);

	protected void SC_NotifyLeave(ISession session, int outRegionCid, int outPortalMcid, int anotherLevelCid);

	void SC_EnterRegionResult(ISession session, ref EnterRegionResultData message)
	{
		_SC_EnterRegionResult(session, ref message);
	}

	void _SC_EnterRegionResult(ISession session, ref EnterRegionResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002023, message.code);
		Singleton<MsgAsyncAwaiter<EnterRegionResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyEnterRegion(ISession session, LevelRegionPOD region);

	protected void SC_NotifySyncMove(ISession session, LevelMoveReason reason, int entityId, LevelEntityType entityType, float x, float y, float z, List<float> targetPosList, float speedRatio, byte dirType);

	protected void SC_UpdateEntities(ISession session, List<LevelEntityPOD> modifiedList, List<int> removedList, LevelEntityShowHideAction showHideAction, bool stopMoveAndSyncPos);

	void SC_InteractResult(ISession session, ref InteractResultData message)
	{
		_SC_InteractResult(session, ref message);
	}

	void _SC_InteractResult(ISession session, ref InteractResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002027, message.code);
		Singleton<MsgAsyncAwaiter<InteractResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_LeaveResult(ISession session, ref LeaveResultData message)
	{
		_SC_LeaveResult(session, ref message);
	}

	void _SC_LeaveResult(ISession session, ref LeaveResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002028, message.code);
		Singleton<MsgAsyncAwaiter<LeaveResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_JumpResult(ISession session, ref JumpResultData message)
	{
		_SC_JumpResult(session, ref message);
	}

	void _SC_JumpResult(ISession session, ref JumpResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002029, message.code);
		Singleton<MsgAsyncAwaiter<JumpResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyBattleSettlement(ISession session, BattleSettlementPOD settlementPOD);

	protected void SC_NotifyShowSpeechBubble(ISession session, List<int> entityIds, int bubbleGroupId, List<int> validBubbleIds);

	protected void SC_UpdateEntityActivation(ISession session, List<int> entityIdList, bool isActive, int animActionId, bool isSetRotation, int rotationY);

	protected void SC_NotifyActivateElevator(ISession session, int elevatorEntityId, int targetFloor, bool isRidingMode, bool isMoveState);

	protected void SC_NotifyStartCameraMotion(ISession session, int levelScreenSwitchCid);

	protected void SC_NotifyEntityObstacleChange(ISession session, List<int> entityIds, bool isObstacleActive);

	protected void SC_NotifyPlayEntityAnimAction(ISession session, List<int> entityIds, int actionId, bool isOneTime);

	protected void SC_NotifyLevelTimeShowChange(ISession session, int timeHour);

	protected void SC_NotifyChangeSceneEffect(ISession session, int entityId, int sceneEffectId, bool isAdd);

	protected void SC_UpdateEntityRotationY(ISession session, int entityId, LevelEntityType entityType, int rotationY, bool isInstantly);

	protected void SC_NotifyActiveCheckPoint(ISession session, int entityId, bool isActive);

	protected void SC_NotifyBuffChange(ISession session, List<LevelBuffChangePOD> changes);

	protected void SC_NotifyCustomBgmChange(ISession session, int bgmAudioCid);

	protected void SC_NotifyStartStoryDialog(ISession session, int cid, int jumpCid, int entityId);

	void SC_RepoStoryDialogSelectionResult(ISession session, ref RepoStoryDialogSelectionResultData message)
	{
		_SC_RepoStoryDialogSelectionResult(session, ref message);
	}

	void _SC_RepoStoryDialogSelectionResult(ISession session, ref RepoStoryDialogSelectionResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002044, message.code);
		Singleton<MsgAsyncAwaiter<RepoStoryDialogSelectionResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyChangeLevelParam(ISession session, int key, int value);

	protected void SC_NotifyHeroFollowerChange(ISession session, int id);

	protected void SC_NotifyChangePlayerCamera(ISession session, int cameraCid);

	protected void SC_NotifyChangeWeather(ISession session, int id, int weatherType);

	void SC_GetMapEntitiesResult(ISession session, ref GetMapEntitiesResultData message)
	{
		_SC_GetMapEntitiesResult(session, ref message);
	}

	void _SC_GetMapEntitiesResult(ISession session, ref GetMapEntitiesResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002049, message.code);
		Singleton<MsgAsyncAwaiter<GetMapEntitiesResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_UpdateEntityAlert(ISession session, int entityId, int targetEntityId, int alertValue);

	protected void SC_UpdateHeroCarrier(ISession session, int heroEntityId, int entityId, bool forbiddenMove, bool isRemoved);

	protected void SC_NotifyLeaderHeroChanged(ISession session, int heroEntityId, LevelHeroPOD leaderHeroPOD, int dirEuler);

	protected void SC_NotifyStartItemSubmit(ISession session, int itemSubmitCid);

	void SC_ConfirmItemSubmitResult(ISession session, ref ConfirmItemSubmitResultData message)
	{
		_SC_ConfirmItemSubmitResult(session, ref message);
	}

	void _SC_ConfirmItemSubmitResult(ISession session, ref ConfirmItemSubmitResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002054, message.code);
		Singleton<MsgAsyncAwaiter<ConfirmItemSubmitResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_AcceptQuestResult(ISession session, ref AcceptQuestResultData message)
	{
		_SC_AcceptQuestResult(session, ref message);
	}

	void _SC_AcceptQuestResult(ISession session, ref AcceptQuestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002055, message.code);
		Singleton<MsgAsyncAwaiter<AcceptQuestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyDrop(ISession session, int srcEntityId, List<ItemShowPOD> items);

	protected void SC_NotifyClearHeroBuff(ISession session, long pid, long heroId, bool isForceClearAll);

	protected void SC_NotifyTeamWipe(ISession session, long pid, long leaderHeroId);

	protected void SC_NotifyHeroesAttr(ISession session, long pid, List<LevelHeroAttrSyncPOD> heroAttrs, AttrChangeReason reason);

	protected void SC_NotifyPlayOrStopEntityEffect(ISession session, int singleEntityId, List<int> multiEntityIds, int effectResCid, int bindPointCid, bool isAdd);

	protected void SC_NotifyRevive(ISession session, long pid);

	void SC_RequestReviveResult(ISession session, ref RequestReviveResultData message)
	{
		_SC_RequestReviveResult(session, ref message);
	}

	void _SC_RequestReviveResult(ISession session, ref RequestReviveResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002062, message.code);
		Singleton<MsgAsyncAwaiter<RequestReviveResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_MarkTrackingEntityResult(ISession session, ref MarkTrackingEntityResultData message)
	{
		_SC_MarkTrackingEntityResult(session, ref message);
	}

	void _SC_MarkTrackingEntityResult(ISession session, ref MarkTrackingEntityResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002063, message.code);
		Singleton<MsgAsyncAwaiter<MarkTrackingEntityResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyPushEntity(ISession session, int entityId, int maxDistance);

	void SC_SwitchPhasingResult(ISession session, ref SwitchPhasingResultData message)
	{
		_SC_SwitchPhasingResult(session, ref message);
	}

	void _SC_SwitchPhasingResult(ISession session, ref SwitchPhasingResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1002065, message.code);
		Singleton<MsgAsyncAwaiter<SwitchPhasingResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyStartMiniGame(ISession session, MiniGameType type, int miniGameCid);

	protected void SC_NotifyChangeEntityAudio(ISession session, List<int> entities, int loopAudioCid, int shortLivedAudioCid);

	protected void SC_NotifyFormationChange(ISession session, long pid, List<LevelHeroPOD> formationHeroes, long leaderHeroId, bool isFormationChange);

	protected void SC_NotifyChangeCustomEntityCid(ISession session, List<int> entityIdList, int entityCid);

	protected void SC_NotifyChangeSceneAsset(ISession session, int regionCid, int sceneCid);

	protected void SC_NotifyMonsterAttack(ISession session, long targetPid, int enemyEntityId);

	protected void SC_NotifyRefreshPushEntityGrid(ISession session);

	protected void SC_NotifyMonsterChasingState(ISession session, int entityId, long targetPid, bool isChasing);

	protected void SC_NotifyPlaySmallTheatre(ISession session, int cid);

	protected void SC_NotifyCameraShake(ISession session, int index, int duration);

	protected void SC_NotifyShowEntityDescriptionUI(ISession session, int cid);

	protected void SC_NotifyMapUIEntityIconChange(ISession session, List<int> entities, int mapUIEntityCid);

	protected void SC_NotifyStartGuideBattle(ISession session, int cid, int conectingLoadingType);

	protected void SC_UpdatePlayerOccupation(ISession session, long pid, long status);

	protected void SC_NotifySystemMessage(ISession session, LogicSimulateSysMsgType type, int paramNum, int dynParam1);

	UniTask<ReadyToStartResultData> CS_ReadyToStart()
	{
		return _CS_ReadyToStart();
	}

	UniTask<ReadyToStartResultData> _CS_ReadyToStart()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReadyToStartResultData>(default);
		}
		UniTask<ReadyToStartResultData> result = Singleton<MsgAsyncAwaiter<ReadyToStartResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_ReadyToStart());
			NetProtocolHelper.beginCallRequest?.Invoke(1002020);
		}
		return result;
	}

	static SendPackage Pack_for_ReadyToStart()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002002;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<EnterRegionResultData> CS_EnterRegion(int regionCid, int portalId)
	{
		return _CS_EnterRegion(regionCid, portalId);
	}

	UniTask<EnterRegionResultData> _CS_EnterRegion(int regionCid, int portalId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<EnterRegionResultData>(default);
		}
		UniTask<EnterRegionResultData> result = Singleton<MsgAsyncAwaiter<EnterRegionResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_EnterRegion(regionCid, portalId));
			NetProtocolHelper.beginCallRequest?.Invoke(1002023);
		}
		return result;
	}

	static SendPackage Pack_for_EnterRegion(int regionCid, int portalId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002003;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(regionCid);
		outputStream.Write_int(portalId);
		return sendPackage;
	}

	bool CS_Move(float x, float y, float z)
	{
		return _CS_Move(x, y, z);
	}

	bool _CS_Move(float x, float y, float z)
	{
		return GetSession()?.SendPack(Pack_for_Move(x, y, z)) ?? false;
	}

	static SendPackage Pack_for_Move(float x, float y, float z)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002004;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_float(x);
		outputStream.Write_float(y);
		outputStream.Write_float(z);
		return sendPackage;
	}

	UniTask<InteractResultData> CS_Interact(int entityId, int delayMilliseconds)
	{
		return _CS_Interact(entityId, delayMilliseconds);
	}

	UniTask<InteractResultData> _CS_Interact(int entityId, int delayMilliseconds)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<InteractResultData>(default);
		}
		UniTask<InteractResultData> result = Singleton<MsgAsyncAwaiter<InteractResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_Interact(entityId, delayMilliseconds));
			NetProtocolHelper.beginCallRequest?.Invoke(1002027);
		}
		return result;
	}

	static SendPackage Pack_for_Interact(int entityId, int delayMilliseconds)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002005;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(entityId);
		outputStream.Write_int(delayMilliseconds);
		return sendPackage;
	}

	UniTask<LeaveResultData> CS_Leave(int outRegionCid, int outPortalMcid, int anotherLevelCid)
	{
		return _CS_Leave(outRegionCid, outPortalMcid, anotherLevelCid);
	}

	UniTask<LeaveResultData> _CS_Leave(int outRegionCid, int outPortalMcid, int anotherLevelCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<LeaveResultData>(default);
		}
		UniTask<LeaveResultData> result = Singleton<MsgAsyncAwaiter<LeaveResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_Leave(outRegionCid, outPortalMcid, anotherLevelCid));
			NetProtocolHelper.beginCallRequest?.Invoke(1002028);
		}
		return result;
	}

	static SendPackage Pack_for_Leave(int outRegionCid, int outPortalMcid, int anotherLevelCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002006;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(outRegionCid);
		outputStream.Write_int(outPortalMcid);
		outputStream.Write_int(anotherLevelCid);
		return sendPackage;
	}

	UniTask<JumpResultData> CS_Jump(int entityId, float dirX, float dirZ)
	{
		return _CS_Jump(entityId, dirX, dirZ);
	}

	UniTask<JumpResultData> _CS_Jump(int entityId, float dirX, float dirZ)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<JumpResultData>(default);
		}
		UniTask<JumpResultData> result = Singleton<MsgAsyncAwaiter<JumpResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_Jump(entityId, dirX, dirZ));
			NetProtocolHelper.beginCallRequest?.Invoke(1002029);
		}
		return result;
	}

	static SendPackage Pack_for_Jump(int entityId, float dirX, float dirZ)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002007;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(entityId);
		outputStream.Write_float(dirX);
		outputStream.Write_float(dirZ);
		return sendPackage;
	}

	bool CS_SwitchPhysicNavMode(bool isPhysical, float x, float y, float z)
	{
		return _CS_SwitchPhysicNavMode(isPhysical, x, y, z);
	}

	bool _CS_SwitchPhysicNavMode(bool isPhysical, float x, float y, float z)
	{
		return GetSession()?.SendPack(Pack_for_SwitchPhysicNavMode(isPhysical, x, y, z)) ?? false;
	}

	static SendPackage Pack_for_SwitchPhysicNavMode(bool isPhysical, float x, float y, float z)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002008;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_boolean(isPhysical);
		outputStream.Write_float(x);
		outputStream.Write_float(y);
		outputStream.Write_float(z);
		return sendPackage;
	}

	bool CS_TriggerInEntityState(int entityId, int state)
	{
		return _CS_TriggerInEntityState(entityId, state);
	}

	bool _CS_TriggerInEntityState(int entityId, int state)
	{
		return GetSession()?.SendPack(Pack_for_TriggerInEntityState(entityId, state)) ?? false;
	}

	static SendPackage Pack_for_TriggerInEntityState(int entityId, int state)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002009;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(entityId);
		outputStream.Write_int(state);
		return sendPackage;
	}

	UniTask<RepoStoryDialogSelectionResultData> CS_RepoStoryDialogSelection(List<int> selectionIndexes)
	{
		return _CS_RepoStoryDialogSelection(selectionIndexes);
	}

	UniTask<RepoStoryDialogSelectionResultData> _CS_RepoStoryDialogSelection(List<int> selectionIndexes)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RepoStoryDialogSelectionResultData>(default);
		}
		UniTask<RepoStoryDialogSelectionResultData> result = Singleton<MsgAsyncAwaiter<RepoStoryDialogSelectionResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_RepoStoryDialogSelection(selectionIndexes));
			NetProtocolHelper.beginCallRequest?.Invoke(1002044);
		}
		return result;
	}

	static SendPackage Pack_for_RepoStoryDialogSelection(List<int> selectionIndexes)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002010;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_int(selectionIndexes);
		return sendPackage;
	}

	UniTask<GetMapEntitiesResultData> CS_GetMapEntities(int regionCid, List<int> extraMcids)
	{
		return _CS_GetMapEntities(regionCid, extraMcids);
	}

	UniTask<GetMapEntitiesResultData> _CS_GetMapEntities(int regionCid, List<int> extraMcids)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetMapEntitiesResultData>(default);
		}
		UniTask<GetMapEntitiesResultData> result = Singleton<MsgAsyncAwaiter<GetMapEntitiesResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_GetMapEntities(regionCid, extraMcids));
			NetProtocolHelper.beginCallRequest?.Invoke(1002049);
		}
		return result;
	}

	static SendPackage Pack_for_GetMapEntities(int regionCid, List<int> extraMcids)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002011;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(regionCid);
		outputStream.Write_list_int(extraMcids);
		return sendPackage;
	}

	UniTask<ConfirmItemSubmitResultData> CS_ConfirmItemSubmit(List<long> itemIdList)
	{
		return _CS_ConfirmItemSubmit(itemIdList);
	}

	UniTask<ConfirmItemSubmitResultData> _CS_ConfirmItemSubmit(List<long> itemIdList)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ConfirmItemSubmitResultData>(default);
		}
		UniTask<ConfirmItemSubmitResultData> result = Singleton<MsgAsyncAwaiter<ConfirmItemSubmitResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_ConfirmItemSubmit(itemIdList));
			NetProtocolHelper.beginCallRequest?.Invoke(1002054);
		}
		return result;
	}

	static SendPackage Pack_for_ConfirmItemSubmit(List<long> itemIdList)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002012;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(itemIdList);
		return sendPackage;
	}

	UniTask<AcceptQuestResultData> CS_AcceptQuest(int entityId, int questCid)
	{
		return _CS_AcceptQuest(entityId, questCid);
	}

	UniTask<AcceptQuestResultData> _CS_AcceptQuest(int entityId, int questCid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<AcceptQuestResultData>(default);
		}
		UniTask<AcceptQuestResultData> result = Singleton<MsgAsyncAwaiter<AcceptQuestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_AcceptQuest(entityId, questCid));
			NetProtocolHelper.beginCallRequest?.Invoke(1002055);
		}
		return result;
	}

	static SendPackage Pack_for_AcceptQuest(int entityId, int questCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002013;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(entityId);
		outputStream.Write_int(questCid);
		return sendPackage;
	}

	UniTask<RequestReviveResultData> CS_RequestRevive()
	{
		return _CS_RequestRevive();
	}

	UniTask<RequestReviveResultData> _CS_RequestRevive()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RequestReviveResultData>(default);
		}
		UniTask<RequestReviveResultData> result = Singleton<MsgAsyncAwaiter<RequestReviveResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_RequestRevive());
			NetProtocolHelper.beginCallRequest?.Invoke(1002062);
		}
		return result;
	}

	static SendPackage Pack_for_RequestRevive()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002014;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<MarkTrackingEntityResultData> CS_MarkTrackingEntity(int entityId)
	{
		return _CS_MarkTrackingEntity(entityId);
	}

	UniTask<MarkTrackingEntityResultData> _CS_MarkTrackingEntity(int entityId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<MarkTrackingEntityResultData>(default);
		}
		UniTask<MarkTrackingEntityResultData> result = Singleton<MsgAsyncAwaiter<MarkTrackingEntityResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_MarkTrackingEntity(entityId));
			NetProtocolHelper.beginCallRequest?.Invoke(1002063);
		}
		return result;
	}

	static SendPackage Pack_for_MarkTrackingEntity(int entityId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002015;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(entityId);
		return sendPackage;
	}

	bool CS_PushEntityArrive(int entityId, int x, int y, int z)
	{
		return _CS_PushEntityArrive(entityId, x, y, z);
	}

	bool _CS_PushEntityArrive(int entityId, int x, int y, int z)
	{
		return GetSession()?.SendPack(Pack_for_PushEntityArrive(entityId, x, y, z)) ?? false;
	}

	static SendPackage Pack_for_PushEntityArrive(int entityId, int x, int y, int z)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002016;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(entityId);
		outputStream.Write_int(x);
		outputStream.Write_int(y);
		outputStream.Write_int(z);
		return sendPackage;
	}

	UniTask<SwitchPhasingResultData> CS_SwitchPhasing(GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		return _CS_SwitchPhasing(phasing, mainPhasingPosX, mainPhasingPosY, mainPhasingPosZ, rotationY);
	}

	UniTask<SwitchPhasingResultData> _CS_SwitchPhasing(GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SwitchPhasingResultData>(default);
		}
		UniTask<SwitchPhasingResultData> result = Singleton<MsgAsyncAwaiter<SwitchPhasingResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_SwitchPhasing(phasing, mainPhasingPosX, mainPhasingPosY, mainPhasingPosZ, rotationY));
			NetProtocolHelper.beginCallRequest?.Invoke(1002065);
		}
		return result;
	}

	static SendPackage Pack_for_SwitchPhasing(GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002017;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_byte((sbyte)phasing);
		outputStream.Write_int(mainPhasingPosX);
		outputStream.Write_int(mainPhasingPosY);
		outputStream.Write_int(mainPhasingPosZ);
		outputStream.Write_float(rotationY);
		return sendPackage;
	}

	bool CS_GmTeleport(int regionCid, float x, float y, float z)
	{
		return _CS_GmTeleport(regionCid, x, y, z);
	}

	bool _CS_GmTeleport(int regionCid, float x, float y, float z)
	{
		return GetSession()?.SendPack(Pack_for_GmTeleport(regionCid, x, y, z)) ?? false;
	}

	static SendPackage Pack_for_GmTeleport(int regionCid, float x, float y, float z)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002018;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(regionCid);
		outputStream.Write_float(x);
		outputStream.Write_float(y);
		outputStream.Write_float(z);
		return sendPackage;
	}

	bool CS_SwitchPhasingNoAwait(GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		return _CS_SwitchPhasingNoAwait(phasing, mainPhasingPosX, mainPhasingPosY, mainPhasingPosZ, rotationY);
	}

	bool _CS_SwitchPhasingNoAwait(GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		return GetSession()?.SendPack(Pack_for_SwitchPhasingNoAwait(phasing, mainPhasingPosX, mainPhasingPosY, mainPhasingPosZ, rotationY)) ?? false;
	}

	static SendPackage Pack_for_SwitchPhasingNoAwait(GameScenePhasing phasing, int mainPhasingPosX, int mainPhasingPosY, int mainPhasingPosZ, float rotationY)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002078;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_byte((sbyte)phasing);
		outputStream.Write_int(mainPhasingPosX);
		outputStream.Write_int(mainPhasingPosY);
		outputStream.Write_int(mainPhasingPosZ);
		outputStream.Write_float(rotationY);
		return sendPackage;
	}

	bool CS_TryPauseLevelOnSingleMode(bool isPause)
	{
		return _CS_TryPauseLevelOnSingleMode(isPause);
	}

	bool _CS_TryPauseLevelOnSingleMode(bool isPause)
	{
		return GetSession()?.SendPack(Pack_for_TryPauseLevelOnSingleMode(isPause)) ?? false;
	}

	static SendPackage Pack_for_TryPauseLevelOnSingleMode(bool isPause)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002079;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_boolean(isPause);
		return sendPackage;
	}

	bool CS_RepoGuideBattleEnd(int successTeam)
	{
		return _CS_RepoGuideBattleEnd(successTeam);
	}

	bool _CS_RepoGuideBattleEnd(int successTeam)
	{
		return GetSession()?.SendPack(Pack_for_RepoGuideBattleEnd(successTeam)) ?? false;
	}

	static SendPackage Pack_for_RepoGuideBattleEnd(int successTeam)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002080;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(successTeam);
		return sendPackage;
	}

	bool CS_GmSetLevelParam(int key, int value, int type)
	{
		return _CS_GmSetLevelParam(key, value, type);
	}

	bool _CS_GmSetLevelParam(int key, int value, int type)
	{
		return GetSession()?.SendPack(Pack_for_GmSetLevelParam(key, value, type)) ?? false;
	}

	static SendPackage Pack_for_GmSetLevelParam(int key, int value, int type)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1002081;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(key);
		outputStream.Write_int(value);
		outputStream.Write_int(type);
		return sendPackage;
	}
}
