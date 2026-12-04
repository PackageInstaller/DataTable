using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetHero : INetServerModule
{
	public class UpLevelResult : MessageResult
	{
		private HeroPOD heroPOD;

		public UpLevelResult(Task<UpLevelResult> future)
			: base(future)
		{
		}

		public UpLevelResult(int code)
			: base(code)
		{
		}

		public new UpLevelResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal UpLevelResult(int code, HeroPOD heroPOD)
		{
			base.code = code;
			this.heroPOD = heroPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UpLevelResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2910;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2910;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_upLevelResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class AwakenResult : MessageResult
	{
		private HeroPOD heroPOD;

		public AwakenResult(Task<AwakenResult> future)
			: base(future)
		{
		}

		public AwakenResult(int code)
			: base(code)
		{
		}

		public new AwakenResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal AwakenResult(int code, HeroPOD heroPOD)
		{
			base.code = code;
			this.heroPOD = heroPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<AwakenResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2911;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2911;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_awakenResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpStarResult : MessageResult
	{
		private HeroPOD heroPOD;

		public UpStarResult(Task<UpStarResult> future)
			: base(future)
		{
		}

		public UpStarResult(int code)
			: base(code)
		{
		}

		public new UpStarResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal UpStarResult(int code, HeroPOD heroPOD)
		{
			base.code = code;
			this.heroPOD = heroPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UpStarResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2912;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2912;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_upStarResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpSkillResult : MessageResult
	{
		public UpSkillResult(Task<UpSkillResult> future)
			: base(future)
		{
		}

		public UpSkillResult(int code)
			: base(code)
		{
		}

		public new UpSkillResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UpSkillResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2913;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2913;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_upSkillResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpFateTrajectoryResult : MessageResult
	{
		private HeroPOD heroPOD;

		public UpFateTrajectoryResult(Task<UpFateTrajectoryResult> future)
			: base(future)
		{
		}

		public UpFateTrajectoryResult(int code)
			: base(code)
		{
		}

		public new UpFateTrajectoryResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal UpFateTrajectoryResult(int code, HeroPOD heroPOD)
		{
			base.code = code;
			this.heroPOD = heroPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UpFateTrajectoryResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2914;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2914;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_upFateTrajectoryResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class WearEquipResult : MessageResult
	{
		private HeroPOD heroPOD;

		public WearEquipResult(Task<WearEquipResult> future)
			: base(future)
		{
		}

		public WearEquipResult(int code)
			: base(code)
		{
		}

		public new WearEquipResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal WearEquipResult(int code, HeroPOD heroPOD)
		{
			base.code = code;
			this.heroPOD = heroPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<WearEquipResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2915;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2915;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_wearEquipResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class WearPetResult : MessageResult
	{
		private HeroPOD heroPOD;

		public WearPetResult(Task<WearPetResult> future)
			: base(future)
		{
		}

		public WearPetResult(int code)
			: base(code)
		{
		}

		public new WearPetResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal WearPetResult(int code, HeroPOD heroPOD)
		{
			base.code = code;
			this.heroPOD = heroPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<WearPetResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2916;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2916;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_wearPetResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ClearEquipResult : MessageResult
	{
		private HeroPOD heroPOD;

		public ClearEquipResult(Task<ClearEquipResult> future)
			: base(future)
		{
		}

		public ClearEquipResult(int code)
			: base(code)
		{
		}

		public new ClearEquipResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ClearEquipResult(int code, HeroPOD heroPOD)
		{
			base.code = code;
			this.heroPOD = heroPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ClearEquipResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2917;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2917;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_clearEquipResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyHeroActive : MessageNotify
	{
		private HeroPOD heroPOD;

		public NotifyHeroActive(HeroPOD heroPOD)
		{
			this.heroPOD = heroPOD;
		}

		public override int GetMessageId()
		{
			return 2918;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2918;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_notifyHeroActive { ");
			stringBuilder.Append("heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyHeroAttrs : MessageNotify
	{
		private HeroPOD heroPOD;

		public NotifyHeroAttrs(HeroPOD heroPOD)
		{
			this.heroPOD = heroPOD;
		}

		public override int GetMessageId()
		{
			return 2919;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2919;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(heroPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_notifyHeroAttrs { ");
			stringBuilder.Append("heroPOD=");
			stringBuilder.Append(heroPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class WearAccessoryResult : MessageResult
	{
		public WearAccessoryResult(Task<WearAccessoryResult> future)
			: base(future)
		{
		}

		public WearAccessoryResult(int code)
			: base(code)
		{
		}

		public new WearAccessoryResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<WearAccessoryResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2922;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2922;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_wearAccessoryResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UnWearAccessoryResult : MessageResult
	{
		public UnWearAccessoryResult(Task<UnWearAccessoryResult> future)
			: base(future)
		{
		}

		public UnWearAccessoryResult(int code)
			: base(code)
		{
		}

		public new UnWearAccessoryResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UnWearAccessoryResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2923;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2923;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_unWearAccessoryResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUnWearAccessory : MessageNotify
	{
		private int heroCid;

		private int cid;

		public NotifyUnWearAccessory(int heroCid, int cid)
		{
			this.heroCid = heroCid;
			this.cid = cid;
		}

		public override int GetMessageId()
		{
			return 2924;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2924;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(heroCid);
			outputStream.Write_int(cid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.SC_notifyUnWearAccessory { ");
			stringBuilder.Append("heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class UpLevelRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		internal Dictionary<int, int> items;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			items = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 2902;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upLevel");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", items=");
			stringBuilder.Append(DictionaryExtensions.ToString(items));
			return stringBuilder.ToString();
		}
	}

	private class AwakenRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2903;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.awaken");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			return stringBuilder.ToString();
		}
	}

	private class UpStarRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2904;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upStar");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			return stringBuilder.ToString();
		}
	}

	private class UpSkillRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		internal int skillCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			skillCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2905;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upSkill");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", skillCid=");
			stringBuilder.Append(skillCid);
			return stringBuilder.ToString();
		}
	}

	private class UpFateTrajectoryRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2906;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.upFateTrajectory");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			return stringBuilder.ToString();
		}
	}

	private class WearEquipRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		internal int slot;

		internal long equipId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			slot = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			equipId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2907;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.wearEquip");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", slot=");
			stringBuilder.Append(slot);
			stringBuilder.Append(", equipId=");
			stringBuilder.Append(equipId);
			return stringBuilder.ToString();
		}
	}

	private class WearPetRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		internal long petId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			petId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2908;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.wearPet");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", petId=");
			stringBuilder.Append(petId);
			return stringBuilder.ToString();
		}
	}

	private class ClearEquipRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2909;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.clearEquip");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			return stringBuilder.ToString();
		}
	}

	private class WearAccessoryRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2920;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.wearAccessory");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	private class UnWearAccessoryRequest : IReceiveMessage, IMessage
	{
		internal int heroCid;

		internal int cid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			heroCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			cid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2921;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Hero.unWearAccessory");
			stringBuilder.Append(", heroCid=");
			stringBuilder.Append(heroCid);
			stringBuilder.Append(", cid=");
			stringBuilder.Append(cid);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				2902,
				(ISession session, IReceiveMessage data) =>
				{
					UpLevelRequest upLevelRequest = (UpLevelRequest)data;
					return CS_upLevel(session, upLevelRequest.heroCid, upLevelRequest.items);
				}
			},
			{
				2903,
				(ISession session, IReceiveMessage data) =>
				{
					AwakenRequest awakenRequest = (AwakenRequest)data;
					return CS_awaken(session, awakenRequest.heroCid);
				}
			},
			{
				2904,
				(ISession session, IReceiveMessage data) =>
				{
					UpStarRequest upStarRequest = (UpStarRequest)data;
					return CS_upStar(session, upStarRequest.heroCid);
				}
			},
			{
				2905,
				(ISession session, IReceiveMessage data) =>
				{
					UpSkillRequest upSkillRequest = (UpSkillRequest)data;
					return CS_upSkill(session, upSkillRequest.heroCid, upSkillRequest.skillCid);
				}
			},
			{
				2906,
				(ISession session, IReceiveMessage data) =>
				{
					UpFateTrajectoryRequest upFateTrajectoryRequest = (UpFateTrajectoryRequest)data;
					return CS_upFateTrajectory(session, upFateTrajectoryRequest.heroCid);
				}
			},
			{
				2907,
				(ISession session, IReceiveMessage data) =>
				{
					WearEquipRequest wearEquipRequest = (WearEquipRequest)data;
					return CS_wearEquip(session, wearEquipRequest.heroCid, wearEquipRequest.slot, wearEquipRequest.equipId);
				}
			},
			{
				2908,
				(ISession session, IReceiveMessage data) =>
				{
					WearPetRequest wearPetRequest = (WearPetRequest)data;
					return CS_wearPet(session, wearPetRequest.heroCid, wearPetRequest.petId);
				}
			},
			{
				2909,
				(ISession session, IReceiveMessage data) =>
				{
					ClearEquipRequest clearEquipRequest = (ClearEquipRequest)data;
					return CS_clearEquip(session, clearEquipRequest.heroCid);
				}
			},
			{
				2920,
				(ISession session, IReceiveMessage data) =>
				{
					WearAccessoryRequest wearAccessoryRequest = (WearAccessoryRequest)data;
					return CS_wearAccessory(session, wearAccessoryRequest.heroCid, wearAccessoryRequest.cid);
				}
			},
			{
				2921,
				(ISession session, IReceiveMessage data) =>
				{
					UnWearAccessoryRequest unWearAccessoryRequest = (UnWearAccessoryRequest)data;
					return CS_unWearAccessory(session, unWearAccessoryRequest.heroCid, unWearAccessoryRequest.cid);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				2902,
				() => new UpLevelRequest()
			},
			{
				2903,
				() => new AwakenRequest()
			},
			{
				2904,
				() => new UpStarRequest()
			},
			{
				2905,
				() => new UpSkillRequest()
			},
			{
				2906,
				() => new UpFateTrajectoryRequest()
			},
			{
				2907,
				() => new WearEquipRequest()
			},
			{
				2908,
				() => new WearPetRequest()
			},
			{
				2909,
				() => new ClearEquipRequest()
			},
			{
				2920,
				() => new WearAccessoryRequest()
			},
			{
				2921,
				() => new UnWearAccessoryRequest()
			}
		};
	}

	protected UpLevelResult CS_upLevel(ISession session, int heroCid, Dictionary<int, int> items);

	protected AwakenResult CS_awaken(ISession session, int heroCid);

	protected UpStarResult CS_upStar(ISession session, int heroCid);

	protected UpSkillResult CS_upSkill(ISession session, int heroCid, int skillCid);

	protected UpFateTrajectoryResult CS_upFateTrajectory(ISession session, int heroCid);

	protected WearEquipResult CS_wearEquip(ISession session, int heroCid, int slot, long equipId);

	protected WearPetResult CS_wearPet(ISession session, int heroCid, long petId);

	protected ClearEquipResult CS_clearEquip(ISession session, int heroCid);

	protected WearAccessoryResult CS_wearAccessory(ISession session, int heroCid, int cid);

	protected UnWearAccessoryResult CS_unWearAccessory(ISession session, int heroCid, int cid);

	UpLevelResult SC_upLevelResult(Task<UpLevelResult> future)
	{
		return new UpLevelResult(future);
	}

	UpLevelResult SC_upLevelResult(int code, HeroPOD heroPOD)
	{
		return new UpLevelResult(code, heroPOD);
	}

	UpLevelResult SC_upLevelResult(int code)
	{
		return new UpLevelResult(code);
	}

	AwakenResult SC_awakenResult(Task<AwakenResult> future)
	{
		return new AwakenResult(future);
	}

	AwakenResult SC_awakenResult(int code, HeroPOD heroPOD)
	{
		return new AwakenResult(code, heroPOD);
	}

	AwakenResult SC_awakenResult(int code)
	{
		return new AwakenResult(code);
	}

	UpStarResult SC_upStarResult(Task<UpStarResult> future)
	{
		return new UpStarResult(future);
	}

	UpStarResult SC_upStarResult(int code, HeroPOD heroPOD)
	{
		return new UpStarResult(code, heroPOD);
	}

	UpStarResult SC_upStarResult(int code)
	{
		return new UpStarResult(code);
	}

	UpSkillResult SC_upSkillResult(Task<UpSkillResult> future)
	{
		return new UpSkillResult(future);
	}

	UpSkillResult SC_upSkillResult(int code)
	{
		return new UpSkillResult(code);
	}

	UpFateTrajectoryResult SC_upFateTrajectoryResult(Task<UpFateTrajectoryResult> future)
	{
		return new UpFateTrajectoryResult(future);
	}

	UpFateTrajectoryResult SC_upFateTrajectoryResult(int code, HeroPOD heroPOD)
	{
		return new UpFateTrajectoryResult(code, heroPOD);
	}

	UpFateTrajectoryResult SC_upFateTrajectoryResult(int code)
	{
		return new UpFateTrajectoryResult(code);
	}

	WearEquipResult SC_wearEquipResult(Task<WearEquipResult> future)
	{
		return new WearEquipResult(future);
	}

	WearEquipResult SC_wearEquipResult(int code, HeroPOD heroPOD)
	{
		return new WearEquipResult(code, heroPOD);
	}

	WearEquipResult SC_wearEquipResult(int code)
	{
		return new WearEquipResult(code);
	}

	WearPetResult SC_wearPetResult(Task<WearPetResult> future)
	{
		return new WearPetResult(future);
	}

	WearPetResult SC_wearPetResult(int code, HeroPOD heroPOD)
	{
		return new WearPetResult(code, heroPOD);
	}

	WearPetResult SC_wearPetResult(int code)
	{
		return new WearPetResult(code);
	}

	ClearEquipResult SC_clearEquipResult(Task<ClearEquipResult> future)
	{
		return new ClearEquipResult(future);
	}

	ClearEquipResult SC_clearEquipResult(int code, HeroPOD heroPOD)
	{
		return new ClearEquipResult(code, heroPOD);
	}

	ClearEquipResult SC_clearEquipResult(int code)
	{
		return new ClearEquipResult(code);
	}

	bool SC_notifyHeroActive(ISession session, HeroPOD heroPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyHeroActive(heroPOD));
	}

	void SC_notifyHeroActive_Broadcast(List<ISession> sessions, HeroPOD heroPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyHeroActive(heroPOD));
	}

	bool SC_notifyHeroAttrs(ISession session, HeroPOD heroPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyHeroAttrs(heroPOD));
	}

	void SC_notifyHeroAttrs_Broadcast(List<ISession> sessions, HeroPOD heroPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyHeroAttrs(heroPOD));
	}

	WearAccessoryResult SC_wearAccessoryResult(Task<WearAccessoryResult> future)
	{
		return new WearAccessoryResult(future);
	}

	WearAccessoryResult SC_wearAccessoryResult(int code)
	{
		return new WearAccessoryResult(code);
	}

	UnWearAccessoryResult SC_unWearAccessoryResult(Task<UnWearAccessoryResult> future)
	{
		return new UnWearAccessoryResult(future);
	}

	UnWearAccessoryResult SC_unWearAccessoryResult(int code)
	{
		return new UnWearAccessoryResult(code);
	}

	bool SC_notifyUnWearAccessory(ISession session, int heroCid, int cid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUnWearAccessory(heroCid, cid));
	}

	void SC_notifyUnWearAccessory_Broadcast(List<ISession> sessions, int heroCid, int cid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUnWearAccessory(heroCid, cid));
	}
}
