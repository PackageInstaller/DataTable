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

public interface SNetPlayer : INetServerModule
{
	public class ChangeNameResult : MessageResult
	{
		public ChangeNameResult(Task<ChangeNameResult> future)
			: base(future)
		{
		}

		public ChangeNameResult(int code)
			: base(code)
		{
		}

		public new ChangeNameResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ChangeNameResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1312;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1312;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_changeNameResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetIntroResult : MessageResult
	{
		public SetIntroResult(Task<SetIntroResult> future)
			: base(future)
		{
		}

		public SetIntroResult(int code)
			: base(code)
		{
		}

		public new SetIntroResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetIntroResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1313;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1313;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setIntroResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetAvatarResult : MessageResult
	{
		public SetAvatarResult(Task<SetAvatarResult> future)
			: base(future)
		{
		}

		public SetAvatarResult(int code)
			: base(code)
		{
		}

		public new SetAvatarResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetAvatarResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1314;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1314;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setAvatarResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetAvatarFrameResult : MessageResult
	{
		public SetAvatarFrameResult(Task<SetAvatarFrameResult> future)
			: base(future)
		{
		}

		public SetAvatarFrameResult(int code)
			: base(code)
		{
		}

		public new SetAvatarFrameResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetAvatarFrameResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1315;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1315;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setAvatarFrameResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetTitleResult : MessageResult
	{
		public SetTitleResult(Task<SetTitleResult> future)
			: base(future)
		{
		}

		public SetTitleResult(int code)
			: base(code)
		{
		}

		public new SetTitleResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetTitleResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1316;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1316;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setTitleResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class GetPlayerProfileResult : MessageResult
	{
		private PlayerProfilePOD playerShow;

		public GetPlayerProfileResult(Task<GetPlayerProfileResult> future)
			: base(future)
		{
		}

		public GetPlayerProfileResult(int code)
			: base(code)
		{
		}

		public new GetPlayerProfileResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal GetPlayerProfileResult(int code, PlayerProfilePOD playerShow)
		{
			base.code = code;
			this.playerShow = playerShow;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<GetPlayerProfileResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1317;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1317;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(playerShow);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_getPlayerProfileResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", playerShow=");
			stringBuilder.Append(playerShow);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UseGiftCodeResult : MessageResult
	{
		private List<ItemShowPOD> items;

		public UseGiftCodeResult(Task<UseGiftCodeResult> future)
			: base(future)
		{
		}

		public UseGiftCodeResult(int code)
			: base(code)
		{
		}

		public new UseGiftCodeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal UseGiftCodeResult(int code, List<ItemShowPOD> items)
		{
			base.code = code;
			this.items = ((items == null) ? null : new List<ItemShowPOD>(items));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UseGiftCodeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1318;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1318;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(items);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_useGiftCodeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", items=");
			stringBuilder.Append(ListExtensions.ToString(items));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RefreshRedDotResult : MessageResult
	{
		public RefreshRedDotResult(Task<RefreshRedDotResult> future)
			: base(future)
		{
		}

		public RefreshRedDotResult(int code)
			: base(code)
		{
		}

		public new RefreshRedDotResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RefreshRedDotResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1319;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1319;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_refreshRedDotResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SaveSettingDataResult : MessageResult
	{
		public SaveSettingDataResult(Task<SaveSettingDataResult> future)
			: base(future)
		{
		}

		public SaveSettingDataResult(int code)
			: base(code)
		{
		}

		public new SaveSettingDataResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SaveSettingDataResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1320;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1320;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_saveSettingDataResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdatePlayerInfo : MessageNotify
	{
		private UpdatePlayerInfoPOD update;

		public UpdatePlayerInfo(UpdatePlayerInfoPOD update)
		{
			this.update = update;
		}

		public override int GetMessageId()
		{
			return 1321;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1321;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(update);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_updatePlayerInfo { ");
			stringBuilder.Append("update=");
			stringBuilder.Append(update);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyFunctionTypeOpen : MessageNotify
	{
		private int functionTypeId;

		public NotifyFunctionTypeOpen(int functionTypeId)
		{
			this.functionTypeId = functionTypeId;
		}

		public override int GetMessageId()
		{
			return 1322;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1322;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(functionTypeId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyFunctionTypeOpen { ");
			stringBuilder.Append("functionTypeId=");
			stringBuilder.Append(functionTypeId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnlockEvent : MessageNotify
	{
		private int eventCid;

		public NotifyUnlockEvent(int eventCid)
		{
			this.eventCid = eventCid;
		}

		public override int GetMessageId()
		{
			return 1323;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1323;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(eventCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnlockEvent { ");
			stringBuilder.Append("eventCid=");
			stringBuilder.Append(eventCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyEnergyRecovery : MessageNotify
	{
		private int energy;

		private int nextRecoveryEnergyTime;

		public NotifyEnergyRecovery(int energy, int nextRecoveryEnergyTime)
		{
			this.energy = energy;
			this.nextRecoveryEnergyTime = nextRecoveryEnergyTime;
		}

		public override int GetMessageId()
		{
			return 1324;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1324;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(energy);
			outputStream.Write_int(nextRecoveryEnergyTime);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyEnergyRecovery { ");
			stringBuilder.Append("energy=");
			stringBuilder.Append(energy);
			stringBuilder.Append(", nextRecoveryEnergyTime=");
			stringBuilder.Append(nextRecoveryEnergyTime);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpdatePlayerGlobalBuff : MessageNotify
	{
		private List<GlobalBuffPOD> globalBuffs;

		public UpdatePlayerGlobalBuff(List<GlobalBuffPOD> globalBuffs)
		{
			this.globalBuffs = ((globalBuffs == null) ? null : new List<GlobalBuffPOD>(globalBuffs));
		}

		public override int GetMessageId()
		{
			return 1325;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1325;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_pod(globalBuffs);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_updatePlayerGlobalBuff { ");
			stringBuilder.Append("globalBuffs=");
			stringBuilder.Append(ListExtensions.ToString(globalBuffs));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnLockAvatar : MessageNotify
	{
		private int avatarId;

		private bool remove;

		public NotifyUnLockAvatar(int avatarId, bool remove)
		{
			this.avatarId = avatarId;
			this.remove = remove;
		}

		public override int GetMessageId()
		{
			return 1326;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1326;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(avatarId);
			outputStream.Write_boolean(remove);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnLockAvatar { ");
			stringBuilder.Append("avatarId=");
			stringBuilder.Append(avatarId);
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyRedDot : MessageNotify
	{
		private Dictionary<int, int> redDots;

		public NotifyRedDot(Dictionary<int, int> redDots)
		{
			this.redDots = ((redDots == null) ? null : new Dictionary<int, int>(redDots));
		}

		public override int GetMessageId()
		{
			return 1327;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1327;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(redDots);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyRedDot { ");
			stringBuilder.Append("redDots=");
			stringBuilder.Append(DictionaryExtensions.ToString(redDots));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUpdatePlayerParams : MessageNotify
	{
		private int paramID;

		private int value;

		public NotifyUpdatePlayerParams(int paramID, int value)
		{
			this.paramID = paramID;
			this.value = value;
		}

		public override int GetMessageId()
		{
			return 1328;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1328;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(paramID);
			outputStream.Write_int(value);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUpdatePlayerParams { ");
			stringBuilder.Append("paramID=");
			stringBuilder.Append(paramID);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyEffectNotice : MessageNotify
	{
		private int effectType;

		private List<int> effectParams;

		private int num;

		public NotifyEffectNotice(int effectType, List<int> effectParams, int num)
		{
			this.effectType = effectType;
			this.effectParams = ((effectParams == null) ? null : new List<int>(effectParams));
			this.num = num;
		}

		public override int GetMessageId()
		{
			return 1329;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1329;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(effectType);
			outputStream.Write_list_int(effectParams);
			outputStream.Write_int(num);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyEffectNotice { ");
			stringBuilder.Append("effectType=");
			stringBuilder.Append(effectType);
			stringBuilder.Append(", effectParams=");
			stringBuilder.Append(ListExtensions.ToString(effectParams));
			stringBuilder.Append(", num=");
			stringBuilder.Append(num);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyDailyReset : MessageNotify
	{
		private DailyResetPOD dailyReset;

		public NotifyDailyReset(DailyResetPOD dailyReset)
		{
			this.dailyReset = dailyReset;
		}

		public override int GetMessageId()
		{
			return 1330;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1330;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(dailyReset);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyDailyReset { ");
			stringBuilder.Append("dailyReset=");
			stringBuilder.Append(dailyReset);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnLockAvatarFrame : MessageNotify
	{
		private int avatarFrame;

		private bool remove;

		public NotifyUnLockAvatarFrame(int avatarFrame, bool remove)
		{
			this.avatarFrame = avatarFrame;
			this.remove = remove;
		}

		public override int GetMessageId()
		{
			return 1331;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1331;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(avatarFrame);
			outputStream.Write_boolean(remove);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnLockAvatarFrame { ");
			stringBuilder.Append("avatarFrame=");
			stringBuilder.Append(avatarFrame);
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnLockTitle : MessageNotify
	{
		private int title;

		private bool remove;

		public NotifyUnLockTitle(int title, bool remove)
		{
			this.title = title;
			this.remove = remove;
		}

		public override int GetMessageId()
		{
			return 1332;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1332;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(title);
			outputStream.Write_boolean(remove);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnLockTitle { ");
			stringBuilder.Append("title=");
			stringBuilder.Append(title);
			stringBuilder.Append(", remove=");
			stringBuilder.Append(remove);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyExecution : MessageNotify
	{
		private int id;

		public NotifyExecution(int id)
		{
			this.id = id;
		}

		public override int GetMessageId()
		{
			return 1333;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1333;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(id);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyExecution { ");
			stringBuilder.Append("id=");
			stringBuilder.Append(id);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyAvatarTimelimit : MessageNotify
	{
		private Dictionary<int, int> avatarTimelimit;

		public NotifyAvatarTimelimit(Dictionary<int, int> avatarTimelimit)
		{
			this.avatarTimelimit = ((avatarTimelimit == null) ? null : new Dictionary<int, int>(avatarTimelimit));
		}

		public override int GetMessageId()
		{
			return 1334;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1334;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(avatarTimelimit);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyAvatarTimelimit { ");
			stringBuilder.Append("avatarTimelimit=");
			stringBuilder.Append(DictionaryExtensions.ToString(avatarTimelimit));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyAvatarFrameTimelimit : MessageNotify
	{
		private Dictionary<int, int> avatarFrameTimelimit;

		public NotifyAvatarFrameTimelimit(Dictionary<int, int> avatarFrameTimelimit)
		{
			this.avatarFrameTimelimit = ((avatarFrameTimelimit == null) ? null : new Dictionary<int, int>(avatarFrameTimelimit));
		}

		public override int GetMessageId()
		{
			return 1335;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1335;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(avatarFrameTimelimit);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyAvatarFrameTimelimit { ");
			stringBuilder.Append("avatarFrameTimelimit=");
			stringBuilder.Append(DictionaryExtensions.ToString(avatarFrameTimelimit));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyTitleTimelimit : MessageNotify
	{
		private Dictionary<int, int> titleTimelimit;

		public NotifyTitleTimelimit(Dictionary<int, int> titleTimelimit)
		{
			this.titleTimelimit = ((titleTimelimit == null) ? null : new Dictionary<int, int>(titleTimelimit));
		}

		public override int GetMessageId()
		{
			return 1336;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1336;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_map_int_int(titleTimelimit);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyTitleTimelimit { ");
			stringBuilder.Append("titleTimelimit=");
			stringBuilder.Append(DictionaryExtensions.ToString(titleTimelimit));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetFavorMusicResult : MessageResult
	{
		public SetFavorMusicResult(Task<SetFavorMusicResult> future)
			: base(future)
		{
		}

		public SetFavorMusicResult(int code)
			: base(code)
		{
		}

		public new SetFavorMusicResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetFavorMusicResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1342;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1342;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setFavorMusicResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetFavorMusicSortResult : MessageResult
	{
		public SetFavorMusicSortResult(Task<SetFavorMusicSortResult> future)
			: base(future)
		{
		}

		public SetFavorMusicSortResult(int code)
			: base(code)
		{
		}

		public new SetFavorMusicSortResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetFavorMusicSortResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1343;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1343;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setFavorMusicSortResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetPhoneBackgroundResult : MessageResult
	{
		public SetPhoneBackgroundResult(Task<SetPhoneBackgroundResult> future)
			: base(future)
		{
		}

		public SetPhoneBackgroundResult(int code)
			: base(code)
		{
		}

		public new SetPhoneBackgroundResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetPhoneBackgroundResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1344;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1344;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setPhoneBackgroundResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnlockMusic : MessageNotify
	{
		private int cid;

		public NotifyUnlockMusic(int cid)
		{
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 1345;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1345;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnlockMusic { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnlockCustomUIBG : MessageNotify
	{
		private int cid;

		public NotifyUnlockCustomUIBG(int cid)
		{
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 1346;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1346;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnlockCustomUIBG { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetChatFrameResult : MessageResult
	{
		public SetChatFrameResult(Task<SetChatFrameResult> future)
			: base(future)
		{
		}

		public SetChatFrameResult(int code)
			: base(code)
		{
		}

		public new SetChatFrameResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetChatFrameResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1348;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1348;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setChatFrameResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnlockChatEmojiGroup : MessageNotify
	{
		private int group;

		public NotifyUnlockChatEmojiGroup(int group)
		{
			this.group = group;
		}

		public override int GetMessageId()
		{
			return 1349;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1349;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(group);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnlockChatEmojiGroup { ");
			stringBuilder.Append("group=");
			stringBuilder.Append(group);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnlockChatFrames : MessageNotify
	{
		private int cid;

		public NotifyUnlockChatFrames(int cid)
		{
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 1350;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1350;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnlockChatFrames { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetBirthdayResult : MessageResult
	{
		public SetBirthdayResult(Task<SetBirthdayResult> future)
			: base(future)
		{
		}

		public SetBirthdayResult(int code)
			: base(code)
		{
		}

		public new SetBirthdayResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetBirthdayResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1352;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1352;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setBirthdayResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnlockAccessory : MessageNotify
	{
		private int cid;

		public NotifyUnlockAccessory(int cid)
		{
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 1353;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1353;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnlockAccessory { ");
			stringBuilder.Append("cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class TriggerSmallTheaterResult : MessageResult
	{
		public TriggerSmallTheaterResult(Task<TriggerSmallTheaterResult> future)
			: base(future)
		{
		}

		public TriggerSmallTheaterResult(int code)
			: base(code)
		{
		}

		public new TriggerSmallTheaterResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<TriggerSmallTheaterResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1355;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1355;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_triggerSmallTheaterResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetProfileCardThemeResult : MessageResult
	{
		public SetProfileCardThemeResult(Task<SetProfileCardThemeResult> future)
			: base(future)
		{
		}

		public SetProfileCardThemeResult(int code)
			: base(code)
		{
		}

		public new SetProfileCardThemeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetProfileCardThemeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1360;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1360;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setProfileCardThemeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class SetProfileShowHeroesResult : MessageResult
	{
		public SetProfileShowHeroesResult(Task<SetProfileShowHeroesResult> future)
			: base(future)
		{
		}

		public SetProfileShowHeroesResult(int code)
			: base(code)
		{
		}

		public new SetProfileShowHeroesResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<SetProfileShowHeroesResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1361;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1361;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_setProfileShowHeroesResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnlockProfileTheme : MessageNotify
	{
		private int id;

		public NotifyUnlockProfileTheme(int id)
		{
			this.id = id;
		}

		public override int GetMessageId()
		{
			return 1362;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1362;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(id);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUnlockProfileTheme { ");
			stringBuilder.Append("id=");
			stringBuilder.Append(id);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUpdateWorldBossHighestRank : MessageNotify
	{
		private int type;

		private int value;

		public NotifyUpdateWorldBossHighestRank(int type, int value)
		{
			this.type = type;
			this.value = value;
		}

		public override int GetMessageId()
		{
			return 1363;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1363;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(type);
			outputStream.Write_int(value);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.SC_notifyUpdateWorldBossHighestRank { ");
			stringBuilder.Append("type=");
			stringBuilder.Append(type);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ChangeNameRequest : IReceiveMessage, IMessage
	{
		internal string newName;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			newName = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1302;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.changeName");
			stringBuilder.Append(", newName=");
			stringBuilder.Append(newName);
			return stringBuilder.ToString();
		}
	}

	private class SetIntroRequest : IReceiveMessage, IMessage
	{
		internal string content;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			content = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1303;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setIntro");
			stringBuilder.Append(", content=");
			stringBuilder.Append(content);
			return stringBuilder.ToString();
		}
	}

	private class SetAvatarRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1304;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setAvatar");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class SetAvatarFrameRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1305;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setAvatarFrame");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class SetTitleRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1306;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setTitle");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class GetPlayerProfileRequest : IReceiveMessage, IMessage
	{
		internal string targetServerId;

		internal long targetPid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			targetServerId = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			targetPid = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 1307;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.getPlayerProfile");
			stringBuilder.Append(", targetServerId=");
			stringBuilder.Append(targetServerId);
			stringBuilder.Append(", targetPid=");
			stringBuilder.Append(targetPid);
			return stringBuilder.ToString();
		}
	}

	private class UseGiftCodeRequest : IReceiveMessage, IMessage
	{
		internal string code;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1308;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.useGiftCode");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	private class UploadGuideStatusRequest : IReceiveMessage, IMessage
	{
		internal int id;

		internal int step;

		internal TriggerGuideType type;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			step = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			type = (TriggerGuideType)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
		}

		public int GetMessageId()
		{
			return 1309;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.uploadGuideStatus");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", step=");
			stringBuilder.Append(step);
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			return stringBuilder.ToString();
		}
	}

	private class RefreshRedDotRequest : IReceiveMessage, IMessage
	{
		internal int type;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			type = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1310;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.refreshRedDot");
			stringBuilder.Append(", type=");
			stringBuilder.Append(type);
			return stringBuilder.ToString();
		}
	}

	private class SaveSettingDataRequest : IReceiveMessage, IMessage
	{
		internal string key;

		internal string value;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			key = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			value = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1311;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.saveSettingData");
			stringBuilder.Append(", key=");
			stringBuilder.Append(key);
			stringBuilder.Append(", value=");
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}
	}

	private class UploadStoryCompletedRequest : IReceiveMessage, IMessage
	{
		internal GamePlayAreaType areaType;

		internal int storyCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			areaType = (GamePlayAreaType)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			storyCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1337;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.uploadStoryCompleted");
			stringBuilder.Append(", areaType=");
			stringBuilder.Append(areaType);
			stringBuilder.Append(", storyCid=");
			stringBuilder.Append(storyCid);
			return stringBuilder.ToString();
		}
	}

	private class UploadForewordProgressRequest : IReceiveMessage, IMessage
	{
		internal int progress;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			progress = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1338;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.uploadForewordProgress");
			stringBuilder.Append(", progress=");
			stringBuilder.Append(progress);
			return stringBuilder.ToString();
		}
	}

	private class SetFavorMusicRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		internal bool favor;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			favor = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1339;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setFavorMusic");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", favor=");
			stringBuilder.Append(favor);
			return stringBuilder.ToString();
		}
	}

	private class SetFavorMusicSortRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		internal int index;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			index = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1340;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setFavorMusicSort");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(", index=");
			stringBuilder.Append(index);
			return stringBuilder.ToString();
		}
	}

	private class SetPhoneBackgroundRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1341;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setPhoneBackground");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class SetChatFrameRequest : IReceiveMessage, IMessage
	{
		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1347;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setChatFrame");
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class SetBirthdayRequest : IReceiveMessage, IMessage
	{
		internal int time;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			time = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1351;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setBirthday");
			stringBuilder.Append(", time=");
			stringBuilder.Append(time);
			return stringBuilder.ToString();
		}
	}

	private class TriggerSmallTheaterRequest : IReceiveMessage, IMessage
	{
		internal int id;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1354;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.triggerSmallTheater");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			return stringBuilder.ToString();
		}
	}

	private class UnlockKeywordRequest : IReceiveMessage, IMessage
	{
		internal int id;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1356;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.unlockKeyword");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			return stringBuilder.ToString();
		}
	}

	private class ViewKeywordRequest : IReceiveMessage, IMessage
	{
		internal int id;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1357;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.viewKeyword");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			return stringBuilder.ToString();
		}
	}

	private class SetProfileCardThemeRequest : IReceiveMessage, IMessage
	{
		internal int id;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1358;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setProfileCardTheme");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			return stringBuilder.ToString();
		}
	}

	private class SetProfileShowHeroesRequest : IReceiveMessage, IMessage
	{
		internal Dictionary<int, int> heroes;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroes = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 1359;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Player.setProfileShowHeroes");
			stringBuilder.Append(", heroes=");
			stringBuilder.Append(DictionaryExtensions.ToString(heroes));
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1302,
				(ISession session, IReceiveMessage data) =>
				{
					ChangeNameRequest changeNameRequest = (ChangeNameRequest)data;
					return CS_changeName(session, changeNameRequest.newName);
				}
			},
			{
				1303,
				(ISession session, IReceiveMessage data) =>
				{
					SetIntroRequest setIntroRequest = (SetIntroRequest)data;
					return CS_setIntro(session, setIntroRequest.content);
				}
			},
			{
				1304,
				(ISession session, IReceiveMessage data) =>
				{
					SetAvatarRequest setAvatarRequest = (SetAvatarRequest)data;
					return CS_setAvatar(session, setAvatarRequest.cid);
				}
			},
			{
				1305,
				(ISession session, IReceiveMessage data) =>
				{
					SetAvatarFrameRequest setAvatarFrameRequest = (SetAvatarFrameRequest)data;
					return CS_setAvatarFrame(session, setAvatarFrameRequest.cid);
				}
			},
			{
				1306,
				(ISession session, IReceiveMessage data) =>
				{
					SetTitleRequest setTitleRequest = (SetTitleRequest)data;
					return CS_setTitle(session, setTitleRequest.cid);
				}
			},
			{
				1307,
				(ISession session, IReceiveMessage data) =>
				{
					GetPlayerProfileRequest getPlayerProfileRequest = (GetPlayerProfileRequest)data;
					return CS_getPlayerProfile(session, getPlayerProfileRequest.targetServerId, getPlayerProfileRequest.targetPid);
				}
			},
			{
				1308,
				(ISession session, IReceiveMessage data) =>
				{
					UseGiftCodeRequest useGiftCodeRequest = (UseGiftCodeRequest)data;
					return CS_useGiftCode(session, useGiftCodeRequest.code);
				}
			},
			{
				1309,
				(ISession session, IReceiveMessage data) =>
				{
					UploadGuideStatusRequest uploadGuideStatusRequest = (UploadGuideStatusRequest)data;
					CS_uploadGuideStatus(session, uploadGuideStatusRequest.id, uploadGuideStatusRequest.step, uploadGuideStatusRequest.type);
					return VoidMessageResult.Instance;
				}
			},
			{
				1310,
				(ISession session, IReceiveMessage data) =>
				{
					RefreshRedDotRequest refreshRedDotRequest = (RefreshRedDotRequest)data;
					return CS_refreshRedDot(session, refreshRedDotRequest.type);
				}
			},
			{
				1311,
				(ISession session, IReceiveMessage data) =>
				{
					SaveSettingDataRequest saveSettingDataRequest = (SaveSettingDataRequest)data;
					return CS_saveSettingData(session, saveSettingDataRequest.key, saveSettingDataRequest.value);
				}
			},
			{
				1337,
				(ISession session, IReceiveMessage data) =>
				{
					UploadStoryCompletedRequest uploadStoryCompletedRequest = (UploadStoryCompletedRequest)data;
					CS_uploadStoryCompleted(session, uploadStoryCompletedRequest.areaType, uploadStoryCompletedRequest.storyCid);
					return VoidMessageResult.Instance;
				}
			},
			{
				1338,
				(ISession session, IReceiveMessage data) =>
				{
					UploadForewordProgressRequest uploadForewordProgressRequest = (UploadForewordProgressRequest)data;
					CS_uploadForewordProgress(session, uploadForewordProgressRequest.progress);
					return VoidMessageResult.Instance;
				}
			},
			{
				1339,
				(ISession session, IReceiveMessage data) =>
				{
					SetFavorMusicRequest setFavorMusicRequest = (SetFavorMusicRequest)data;
					return CS_setFavorMusic(session, setFavorMusicRequest.cid, setFavorMusicRequest.favor);
				}
			},
			{
				1340,
				(ISession session, IReceiveMessage data) =>
				{
					SetFavorMusicSortRequest setFavorMusicSortRequest = (SetFavorMusicSortRequest)data;
					return CS_setFavorMusicSort(session, setFavorMusicSortRequest.cid, setFavorMusicSortRequest.index);
				}
			},
			{
				1341,
				(ISession session, IReceiveMessage data) =>
				{
					SetPhoneBackgroundRequest setPhoneBackgroundRequest = (SetPhoneBackgroundRequest)data;
					return CS_setPhoneBackground(session, setPhoneBackgroundRequest.cid);
				}
			},
			{
				1347,
				(ISession session, IReceiveMessage data) =>
				{
					SetChatFrameRequest setChatFrameRequest = (SetChatFrameRequest)data;
					return CS_setChatFrame(session, setChatFrameRequest.cid);
				}
			},
			{
				1351,
				(ISession session, IReceiveMessage data) =>
				{
					SetBirthdayRequest setBirthdayRequest = (SetBirthdayRequest)data;
					return CS_setBirthday(session, setBirthdayRequest.time);
				}
			},
			{
				1354,
				(ISession session, IReceiveMessage data) =>
				{
					TriggerSmallTheaterRequest triggerSmallTheaterRequest = (TriggerSmallTheaterRequest)data;
					return CS_triggerSmallTheater(session, triggerSmallTheaterRequest.id);
				}
			},
			{
				1356,
				(ISession session, IReceiveMessage data) =>
				{
					UnlockKeywordRequest unlockKeywordRequest = (UnlockKeywordRequest)data;
					CS_unlockKeyword(session, unlockKeywordRequest.id);
					return VoidMessageResult.Instance;
				}
			},
			{
				1357,
				(ISession session, IReceiveMessage data) =>
				{
					ViewKeywordRequest viewKeywordRequest = (ViewKeywordRequest)data;
					CS_viewKeyword(session, viewKeywordRequest.id);
					return VoidMessageResult.Instance;
				}
			},
			{
				1358,
				(ISession session, IReceiveMessage data) =>
				{
					SetProfileCardThemeRequest setProfileCardThemeRequest = (SetProfileCardThemeRequest)data;
					return CS_setProfileCardTheme(session, setProfileCardThemeRequest.id);
				}
			},
			{
				1359,
				(ISession session, IReceiveMessage data) =>
				{
					SetProfileShowHeroesRequest setProfileShowHeroesRequest = (SetProfileShowHeroesRequest)data;
					return CS_setProfileShowHeroes(session, setProfileShowHeroesRequest.heroes);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1302,
				() => new ChangeNameRequest()
			},
			{
				1303,
				() => new SetIntroRequest()
			},
			{
				1304,
				() => new SetAvatarRequest()
			},
			{
				1305,
				() => new SetAvatarFrameRequest()
			},
			{
				1306,
				() => new SetTitleRequest()
			},
			{
				1307,
				() => new GetPlayerProfileRequest()
			},
			{
				1308,
				() => new UseGiftCodeRequest()
			},
			{
				1309,
				() => new UploadGuideStatusRequest()
			},
			{
				1310,
				() => new RefreshRedDotRequest()
			},
			{
				1311,
				() => new SaveSettingDataRequest()
			},
			{
				1337,
				() => new UploadStoryCompletedRequest()
			},
			{
				1338,
				() => new UploadForewordProgressRequest()
			},
			{
				1339,
				() => new SetFavorMusicRequest()
			},
			{
				1340,
				() => new SetFavorMusicSortRequest()
			},
			{
				1341,
				() => new SetPhoneBackgroundRequest()
			},
			{
				1347,
				() => new SetChatFrameRequest()
			},
			{
				1351,
				() => new SetBirthdayRequest()
			},
			{
				1354,
				() => new TriggerSmallTheaterRequest()
			},
			{
				1356,
				() => new UnlockKeywordRequest()
			},
			{
				1357,
				() => new ViewKeywordRequest()
			},
			{
				1358,
				() => new SetProfileCardThemeRequest()
			},
			{
				1359,
				() => new SetProfileShowHeroesRequest()
			}
		};
	}

	protected ChangeNameResult CS_changeName(ISession session, string newName);

	protected SetIntroResult CS_setIntro(ISession session, string content);

	protected SetAvatarResult CS_setAvatar(ISession session, int cid);

	protected SetAvatarFrameResult CS_setAvatarFrame(ISession session, int cid);

	protected SetTitleResult CS_setTitle(ISession session, int cid);

	protected GetPlayerProfileResult CS_getPlayerProfile(ISession session, string targetServerId, long targetPid);

	protected UseGiftCodeResult CS_useGiftCode(ISession session, string code);

	protected bool CS_uploadGuideStatus(ISession session, int id, int step, TriggerGuideType type);

	protected RefreshRedDotResult CS_refreshRedDot(ISession session, int type);

	protected SaveSettingDataResult CS_saveSettingData(ISession session, string key, string value);

	protected bool CS_uploadStoryCompleted(ISession session, GamePlayAreaType areaType, int storyCid);

	protected bool CS_uploadForewordProgress(ISession session, int progress);

	protected SetFavorMusicResult CS_setFavorMusic(ISession session, int cid, bool favor);

	protected SetFavorMusicSortResult CS_setFavorMusicSort(ISession session, int cid, int index);

	protected SetPhoneBackgroundResult CS_setPhoneBackground(ISession session, int cid);

	protected SetChatFrameResult CS_setChatFrame(ISession session, int cid);

	protected SetBirthdayResult CS_setBirthday(ISession session, int time);

	protected TriggerSmallTheaterResult CS_triggerSmallTheater(ISession session, int id);

	protected bool CS_unlockKeyword(ISession session, int id);

	protected bool CS_viewKeyword(ISession session, int id);

	protected SetProfileCardThemeResult CS_setProfileCardTheme(ISession session, int id);

	protected SetProfileShowHeroesResult CS_setProfileShowHeroes(ISession session, Dictionary<int, int> heroes);

	ChangeNameResult SC_changeNameResult(Task<ChangeNameResult> future)
	{
		return new ChangeNameResult(future);
	}

	ChangeNameResult SC_changeNameResult(int code)
	{
		return new ChangeNameResult(code);
	}

	SetIntroResult SC_setIntroResult(Task<SetIntroResult> future)
	{
		return new SetIntroResult(future);
	}

	SetIntroResult SC_setIntroResult(int code)
	{
		return new SetIntroResult(code);
	}

	SetAvatarResult SC_setAvatarResult(Task<SetAvatarResult> future)
	{
		return new SetAvatarResult(future);
	}

	SetAvatarResult SC_setAvatarResult(int code)
	{
		return new SetAvatarResult(code);
	}

	SetAvatarFrameResult SC_setAvatarFrameResult(Task<SetAvatarFrameResult> future)
	{
		return new SetAvatarFrameResult(future);
	}

	SetAvatarFrameResult SC_setAvatarFrameResult(int code)
	{
		return new SetAvatarFrameResult(code);
	}

	SetTitleResult SC_setTitleResult(Task<SetTitleResult> future)
	{
		return new SetTitleResult(future);
	}

	SetTitleResult SC_setTitleResult(int code)
	{
		return new SetTitleResult(code);
	}

	GetPlayerProfileResult SC_getPlayerProfileResult(Task<GetPlayerProfileResult> future)
	{
		return new GetPlayerProfileResult(future);
	}

	GetPlayerProfileResult SC_getPlayerProfileResult(int code, PlayerProfilePOD playerShow)
	{
		return new GetPlayerProfileResult(code, playerShow);
	}

	GetPlayerProfileResult SC_getPlayerProfileResult(int code)
	{
		return new GetPlayerProfileResult(code);
	}

	UseGiftCodeResult SC_useGiftCodeResult(Task<UseGiftCodeResult> future)
	{
		return new UseGiftCodeResult(future);
	}

	UseGiftCodeResult SC_useGiftCodeResult(int code, List<ItemShowPOD> items)
	{
		return new UseGiftCodeResult(code, items);
	}

	UseGiftCodeResult SC_useGiftCodeResult(int code)
	{
		return new UseGiftCodeResult(code);
	}

	RefreshRedDotResult SC_refreshRedDotResult(Task<RefreshRedDotResult> future)
	{
		return new RefreshRedDotResult(future);
	}

	RefreshRedDotResult SC_refreshRedDotResult(int code)
	{
		return new RefreshRedDotResult(code);
	}

	SaveSettingDataResult SC_saveSettingDataResult(Task<SaveSettingDataResult> future)
	{
		return new SaveSettingDataResult(future);
	}

	SaveSettingDataResult SC_saveSettingDataResult(int code)
	{
		return new SaveSettingDataResult(code);
	}

	bool SC_updatePlayerInfo(ISession session, UpdatePlayerInfoPOD update)
	{
		return NetProtocolHelper.SendMessage(session, new UpdatePlayerInfo(update));
	}

	void SC_updatePlayerInfo_Broadcast(List<ISession> sessions, UpdatePlayerInfoPOD update)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdatePlayerInfo(update));
	}

	bool SC_notifyFunctionTypeOpen(ISession session, int functionTypeId)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyFunctionTypeOpen(functionTypeId));
	}

	void SC_notifyFunctionTypeOpen_Broadcast(List<ISession> sessions, int functionTypeId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyFunctionTypeOpen(functionTypeId));
	}

	bool SC_notifyUnlockEvent(ISession session, int eventCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnlockEvent(eventCid));
	}

	void SC_notifyUnlockEvent_Broadcast(List<ISession> sessions, int eventCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnlockEvent(eventCid));
	}

	bool SC_notifyEnergyRecovery(ISession session, int energy, int nextRecoveryEnergyTime)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyEnergyRecovery(energy, nextRecoveryEnergyTime));
	}

	void SC_notifyEnergyRecovery_Broadcast(List<ISession> sessions, int energy, int nextRecoveryEnergyTime)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyEnergyRecovery(energy, nextRecoveryEnergyTime));
	}

	bool SC_updatePlayerGlobalBuff(ISession session, List<GlobalBuffPOD> globalBuffs)
	{
		return NetProtocolHelper.SendMessage(session, new UpdatePlayerGlobalBuff(globalBuffs));
	}

	void SC_updatePlayerGlobalBuff_Broadcast(List<ISession> sessions, List<GlobalBuffPOD> globalBuffs)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new UpdatePlayerGlobalBuff(globalBuffs));
	}

	bool SC_notifyUnLockAvatar(ISession session, int avatarId, bool remove)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnLockAvatar(avatarId, remove));
	}

	void SC_notifyUnLockAvatar_Broadcast(List<ISession> sessions, int avatarId, bool remove)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnLockAvatar(avatarId, remove));
	}

	bool SC_notifyRedDot(ISession session, Dictionary<int, int> redDots)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRedDot(redDots));
	}

	void SC_notifyRedDot_Broadcast(List<ISession> sessions, Dictionary<int, int> redDots)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRedDot(redDots));
	}

	bool SC_notifyUpdatePlayerParams(ISession session, int paramID, int value)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUpdatePlayerParams(paramID, value));
	}

	void SC_notifyUpdatePlayerParams_Broadcast(List<ISession> sessions, int paramID, int value)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUpdatePlayerParams(paramID, value));
	}

	bool SC_notifyEffectNotice(ISession session, int effectType, List<int> effectParams, int num)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyEffectNotice(effectType, effectParams, num));
	}

	void SC_notifyEffectNotice_Broadcast(List<ISession> sessions, int effectType, List<int> effectParams, int num)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyEffectNotice(effectType, effectParams, num));
	}

	bool SC_notifyDailyReset(ISession session, DailyResetPOD dailyReset)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyDailyReset(dailyReset));
	}

	void SC_notifyDailyReset_Broadcast(List<ISession> sessions, DailyResetPOD dailyReset)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyDailyReset(dailyReset));
	}

	bool SC_notifyUnLockAvatarFrame(ISession session, int avatarFrame, bool remove)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnLockAvatarFrame(avatarFrame, remove));
	}

	void SC_notifyUnLockAvatarFrame_Broadcast(List<ISession> sessions, int avatarFrame, bool remove)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnLockAvatarFrame(avatarFrame, remove));
	}

	bool SC_notifyUnLockTitle(ISession session, int title, bool remove)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnLockTitle(title, remove));
	}

	void SC_notifyUnLockTitle_Broadcast(List<ISession> sessions, int title, bool remove)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnLockTitle(title, remove));
	}

	bool SC_notifyExecution(ISession session, int id)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyExecution(id));
	}

	void SC_notifyExecution_Broadcast(List<ISession> sessions, int id)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyExecution(id));
	}

	bool SC_notifyAvatarTimelimit(ISession session, Dictionary<int, int> avatarTimelimit)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyAvatarTimelimit(avatarTimelimit));
	}

	void SC_notifyAvatarTimelimit_Broadcast(List<ISession> sessions, Dictionary<int, int> avatarTimelimit)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyAvatarTimelimit(avatarTimelimit));
	}

	bool SC_notifyAvatarFrameTimelimit(ISession session, Dictionary<int, int> avatarFrameTimelimit)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyAvatarFrameTimelimit(avatarFrameTimelimit));
	}

	void SC_notifyAvatarFrameTimelimit_Broadcast(List<ISession> sessions, Dictionary<int, int> avatarFrameTimelimit)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyAvatarFrameTimelimit(avatarFrameTimelimit));
	}

	bool SC_notifyTitleTimelimit(ISession session, Dictionary<int, int> titleTimelimit)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyTitleTimelimit(titleTimelimit));
	}

	void SC_notifyTitleTimelimit_Broadcast(List<ISession> sessions, Dictionary<int, int> titleTimelimit)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyTitleTimelimit(titleTimelimit));
	}

	SetFavorMusicResult SC_setFavorMusicResult(Task<SetFavorMusicResult> future)
	{
		return new SetFavorMusicResult(future);
	}

	SetFavorMusicResult SC_setFavorMusicResult(int code)
	{
		return new SetFavorMusicResult(code);
	}

	SetFavorMusicSortResult SC_setFavorMusicSortResult(Task<SetFavorMusicSortResult> future)
	{
		return new SetFavorMusicSortResult(future);
	}

	SetFavorMusicSortResult SC_setFavorMusicSortResult(int code)
	{
		return new SetFavorMusicSortResult(code);
	}

	SetPhoneBackgroundResult SC_setPhoneBackgroundResult(Task<SetPhoneBackgroundResult> future)
	{
		return new SetPhoneBackgroundResult(future);
	}

	SetPhoneBackgroundResult SC_setPhoneBackgroundResult(int code)
	{
		return new SetPhoneBackgroundResult(code);
	}

	bool SC_notifyUnlockMusic(ISession session, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnlockMusic(cid));
	}

	void SC_notifyUnlockMusic_Broadcast(List<ISession> sessions, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnlockMusic(cid));
	}

	bool SC_notifyUnlockCustomUIBG(ISession session, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnlockCustomUIBG(cid));
	}

	void SC_notifyUnlockCustomUIBG_Broadcast(List<ISession> sessions, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnlockCustomUIBG(cid));
	}

	SetChatFrameResult SC_setChatFrameResult(Task<SetChatFrameResult> future)
	{
		return new SetChatFrameResult(future);
	}

	SetChatFrameResult SC_setChatFrameResult(int code)
	{
		return new SetChatFrameResult(code);
	}

	bool SC_notifyUnlockChatEmojiGroup(ISession session, int group)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnlockChatEmojiGroup(group));
	}

	void SC_notifyUnlockChatEmojiGroup_Broadcast(List<ISession> sessions, int group)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnlockChatEmojiGroup(group));
	}

	bool SC_notifyUnlockChatFrames(ISession session, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnlockChatFrames(cid));
	}

	void SC_notifyUnlockChatFrames_Broadcast(List<ISession> sessions, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnlockChatFrames(cid));
	}

	SetBirthdayResult SC_setBirthdayResult(Task<SetBirthdayResult> future)
	{
		return new SetBirthdayResult(future);
	}

	SetBirthdayResult SC_setBirthdayResult(int code)
	{
		return new SetBirthdayResult(code);
	}

	bool SC_notifyUnlockAccessory(ISession session, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnlockAccessory(cid));
	}

	void SC_notifyUnlockAccessory_Broadcast(List<ISession> sessions, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnlockAccessory(cid));
	}

	TriggerSmallTheaterResult SC_triggerSmallTheaterResult(Task<TriggerSmallTheaterResult> future)
	{
		return new TriggerSmallTheaterResult(future);
	}

	TriggerSmallTheaterResult SC_triggerSmallTheaterResult(int code)
	{
		return new TriggerSmallTheaterResult(code);
	}

	SetProfileCardThemeResult SC_setProfileCardThemeResult(Task<SetProfileCardThemeResult> future)
	{
		return new SetProfileCardThemeResult(future);
	}

	SetProfileCardThemeResult SC_setProfileCardThemeResult(int code)
	{
		return new SetProfileCardThemeResult(code);
	}

	SetProfileShowHeroesResult SC_setProfileShowHeroesResult(Task<SetProfileShowHeroesResult> future)
	{
		return new SetProfileShowHeroesResult(future);
	}

	SetProfileShowHeroesResult SC_setProfileShowHeroesResult(int code)
	{
		return new SetProfileShowHeroesResult(code);
	}

	bool SC_notifyUnlockProfileTheme(ISession session, int id)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnlockProfileTheme(id));
	}

	void SC_notifyUnlockProfileTheme_Broadcast(List<ISession> sessions, int id)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnlockProfileTheme(id));
	}

	bool SC_notifyUpdateWorldBossHighestRank(ISession session, int type, int value)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUpdateWorldBossHighestRank(type, value));
	}

	void SC_notifyUpdateWorldBossHighestRank_Broadcast(List<ISession> sessions, int type, int value)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUpdateWorldBossHighestRank(type, value));
	}
}
