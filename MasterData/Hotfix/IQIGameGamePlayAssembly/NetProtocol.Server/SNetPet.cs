using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetPet : INetServerModule
{
	public class FreeResult : MessageResult
	{
		private List<ItemShowPOD> getItems;

		public FreeResult(Task<FreeResult> future)
			: base(future)
		{
		}

		public FreeResult(int code)
			: base(code)
		{
		}

		public new FreeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal FreeResult(int code, List<ItemShowPOD> getItems)
		{
			base.code = code;
			this.getItems = ((getItems == null) ? null : new List<ItemShowPOD>(getItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<FreeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2206;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2206;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(getItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_freeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpLevelResult : MessageResult
	{
		private PetPOD petPOD;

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

		internal UpLevelResult(int code, PetPOD petPOD)
		{
			base.code = code;
			this.petPOD = petPOD;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UpLevelResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2207;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2207;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(petPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_upLevelResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", petPOD=");
			stringBuilder.Append(petPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RenameResult : MessageResult
	{
		public RenameResult(Task<RenameResult> future)
			: base(future)
		{
		}

		public RenameResult(int code)
			: base(code)
		{
		}

		public new RenameResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RenameResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2208;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2208;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_renameResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LockResult : MessageResult
	{
		public LockResult(Task<LockResult> future)
			: base(future)
		{
		}

		public LockResult(int code)
			: base(code)
		{
		}

		public new LockResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<LockResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2209;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2209;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_lockResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPetActive : MessageNotify
	{
		private PetPOD petPOD;

		public NotifyPetActive(PetPOD petPOD)
		{
			this.petPOD = petPOD;
		}

		public override int GetMessageId()
		{
			return 2210;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2210;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(petPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_notifyPetActive { ");
			stringBuilder.Append("petPOD=");
			stringBuilder.Append(petPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPetBagCapacity : MessageNotify
	{
		private int capacity;

		public NotifyPetBagCapacity(int capacity)
		{
			this.capacity = capacity;
		}

		public override int GetMessageId()
		{
			return 2211;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2211;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(capacity);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_notifyPetBagCapacity { ");
			stringBuilder.Append("capacity=");
			stringBuilder.Append(capacity);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPetRemove : MessageNotify
	{
		private List<long> removeList;

		public NotifyPetRemove(List<long> removeList)
		{
			this.removeList = ((removeList == null) ? null : new List<long>(removeList));
		}

		public override int GetMessageId()
		{
			return 2212;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2212;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_list_long(removeList);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_notifyPetRemove { ");
			stringBuilder.Append("removeList=");
			stringBuilder.Append(ListExtensions.ToString(removeList));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class MixResult : MessageResult
	{
		private List<ItemShowPOD> getItems;

		private PetPOD targetPet;

		public MixResult(Task<MixResult> future)
			: base(future)
		{
		}

		public MixResult(int code)
			: base(code)
		{
		}

		public new MixResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal MixResult(int code, List<ItemShowPOD> getItems, PetPOD targetPet)
		{
			base.code = code;
			this.getItems = ((getItems == null) ? null : new List<ItemShowPOD>(getItems));
			this.targetPet = targetPet;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<MixResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2216;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2216;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(getItems);
			outputStream.Write_pod(targetPet);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_mixResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			stringBuilder.Append(", targetPet=");
			stringBuilder.Append(targetPet);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReSelectAttrResult : MessageResult
	{
		private PetAttrPOD newAttr;

		public ReSelectAttrResult(Task<ReSelectAttrResult> future)
			: base(future)
		{
		}

		public ReSelectAttrResult(int code)
			: base(code)
		{
		}

		public new ReSelectAttrResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal ReSelectAttrResult(int code, PetAttrPOD newAttr)
		{
			base.code = code;
			this.newAttr = newAttr;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReSelectAttrResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2217;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2217;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_pod(newAttr);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_reSelectAttrResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", newAttr=");
			stringBuilder.Append(newAttr);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReSelectAttrConfirmResult : MessageResult
	{
		public ReSelectAttrConfirmResult(Task<ReSelectAttrConfirmResult> future)
			: base(future)
		{
		}

		public ReSelectAttrConfirmResult(int code)
			: base(code)
		{
		}

		public new ReSelectAttrConfirmResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReSelectAttrConfirmResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2218;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2218;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_reSelectAttrConfirmResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyPetUpdate : MessageNotify
	{
		private PetPOD pet;

		public NotifyPetUpdate(PetPOD pet)
		{
			this.pet = pet;
		}

		public override int GetMessageId()
		{
			return 2219;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2219;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(pet);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_notifyPetUpdate { ");
			stringBuilder.Append("pet=");
			stringBuilder.Append(pet);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class IncubateResult : MessageResult
	{
		private int petIncubateFatigue;

		private List<long> petId;

		public IncubateResult(Task<IncubateResult> future)
			: base(future)
		{
		}

		public IncubateResult(int code)
			: base(code)
		{
		}

		public new IncubateResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal IncubateResult(int code, int petIncubateFatigue, List<long> petId)
		{
			base.code = code;
			this.petIncubateFatigue = petIncubateFatigue;
			this.petId = ((petId == null) ? null : new List<long>(petId));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<IncubateResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2221;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2221;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(petIncubateFatigue);
			outputStream.Write_list_long(petId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.SC_incubateResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", petIncubateFatigue=");
			stringBuilder.Append(petIncubateFatigue);
			stringBuilder.Append(", petId=");
			stringBuilder.Append(ListExtensions.ToString(petId));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class FreeRequest : IReceiveMessage, IMessage
	{
		internal List<long> idList;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			idList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 2202;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.free");
			stringBuilder.Append(", idList=");
			stringBuilder.Append(ListExtensions.ToString(idList));
			return stringBuilder.ToString();
		}
	}

	private class UpLevelRequest : IReceiveMessage, IMessage
	{
		internal long id;

		internal int itemCount;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			itemCount = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2203;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.upLevel");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", itemCount=");
			stringBuilder.Append(itemCount);
			return stringBuilder.ToString();
		}
	}

	private class RenameRequest : IReceiveMessage, IMessage
	{
		internal long id;

		internal string newName;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			newName = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 2204;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.rename");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", newName=");
			stringBuilder.Append(newName);
			return stringBuilder.ToString();
		}
	}

	private class LockRequest : IReceiveMessage, IMessage
	{
		internal long id;

		internal bool isLock;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			isLock = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2205;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.lock");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", isLock=");
			stringBuilder.Append(isLock);
			return stringBuilder.ToString();
		}
	}

	private class MixRequest : IReceiveMessage, IMessage
	{
		internal long srcId;

		internal long targetId;

		internal int attrIndex;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			srcId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			targetId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			attrIndex = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2213;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.mix");
			stringBuilder.Append(", srcId=");
			stringBuilder.Append(srcId);
			stringBuilder.Append(", targetId=");
			stringBuilder.Append(targetId);
			stringBuilder.Append(", attrIndex=");
			stringBuilder.Append(attrIndex);
			return stringBuilder.ToString();
		}
	}

	private class ReSelectAttrRequest : IReceiveMessage, IMessage
	{
		internal long id;

		internal int attrIndex;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			attrIndex = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2214;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.reSelectAttr");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", attrIndex=");
			stringBuilder.Append(attrIndex);
			return stringBuilder.ToString();
		}
	}

	private class ReSelectAttrConfirmRequest : IReceiveMessage, IMessage
	{
		internal long id;

		internal bool save;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			id = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			save = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2215;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.reSelectAttrConfirm");
			stringBuilder.Append(", id=");
			stringBuilder.Append(id);
			stringBuilder.Append(", save=");
			stringBuilder.Append(save);
			return stringBuilder.ToString();
		}
	}

	private class IncubateRequest : IReceiveMessage, IMessage
	{
		internal int itemCid;

		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			itemCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2220;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.incubate");
			stringBuilder.Append(", itemCid=");
			stringBuilder.Append(itemCid);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				2202,
				(ISession session, IReceiveMessage data) =>
				{
					FreeRequest freeRequest = (FreeRequest)data;
					return CS_free(session, freeRequest.idList);
				}
			},
			{
				2203,
				(ISession session, IReceiveMessage data) =>
				{
					UpLevelRequest upLevelRequest = (UpLevelRequest)data;
					return CS_upLevel(session, upLevelRequest.id, upLevelRequest.itemCount);
				}
			},
			{
				2204,
				(ISession session, IReceiveMessage data) =>
				{
					RenameRequest renameRequest = (RenameRequest)data;
					return CS_rename(session, renameRequest.id, renameRequest.newName);
				}
			},
			{
				2205,
				(ISession session, IReceiveMessage data) =>
				{
					LockRequest lockRequest = (LockRequest)data;
					return CS_lock(session, lockRequest.id, lockRequest.isLock);
				}
			},
			{
				2213,
				(ISession session, IReceiveMessage data) =>
				{
					MixRequest mixRequest = (MixRequest)data;
					return CS_mix(session, mixRequest.srcId, mixRequest.targetId, mixRequest.attrIndex);
				}
			},
			{
				2214,
				(ISession session, IReceiveMessage data) =>
				{
					ReSelectAttrRequest reSelectAttrRequest = (ReSelectAttrRequest)data;
					return CS_reSelectAttr(session, reSelectAttrRequest.id, reSelectAttrRequest.attrIndex);
				}
			},
			{
				2215,
				(ISession session, IReceiveMessage data) =>
				{
					ReSelectAttrConfirmRequest reSelectAttrConfirmRequest = (ReSelectAttrConfirmRequest)data;
					return CS_reSelectAttrConfirm(session, reSelectAttrConfirmRequest.id, reSelectAttrConfirmRequest.save);
				}
			},
			{
				2220,
				(ISession session, IReceiveMessage data) =>
				{
					IncubateRequest incubateRequest = (IncubateRequest)data;
					return CS_incubate(session, incubateRequest.itemCid, incubateRequest.count);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				2202,
				() => new FreeRequest()
			},
			{
				2203,
				() => new UpLevelRequest()
			},
			{
				2204,
				() => new RenameRequest()
			},
			{
				2205,
				() => new LockRequest()
			},
			{
				2213,
				() => new MixRequest()
			},
			{
				2214,
				() => new ReSelectAttrRequest()
			},
			{
				2215,
				() => new ReSelectAttrConfirmRequest()
			},
			{
				2220,
				() => new IncubateRequest()
			}
		};
	}

	protected FreeResult CS_free(ISession session, List<long> idList);

	protected UpLevelResult CS_upLevel(ISession session, long id, int itemCount);

	protected RenameResult CS_rename(ISession session, long id, string newName);

	protected LockResult CS_lock(ISession session, long id, bool isLock);

	protected MixResult CS_mix(ISession session, long srcId, long targetId, int attrIndex);

	protected ReSelectAttrResult CS_reSelectAttr(ISession session, long id, int attrIndex);

	protected ReSelectAttrConfirmResult CS_reSelectAttrConfirm(ISession session, long id, bool save);

	protected IncubateResult CS_incubate(ISession session, int itemCid, int count);

	FreeResult SC_freeResult(Task<FreeResult> future)
	{
		return new FreeResult(future);
	}

	FreeResult SC_freeResult(int code, List<ItemShowPOD> getItems)
	{
		return new FreeResult(code, getItems);
	}

	FreeResult SC_freeResult(int code)
	{
		return new FreeResult(code);
	}

	UpLevelResult SC_upLevelResult(Task<UpLevelResult> future)
	{
		return new UpLevelResult(future);
	}

	UpLevelResult SC_upLevelResult(int code, PetPOD petPOD)
	{
		return new UpLevelResult(code, petPOD);
	}

	UpLevelResult SC_upLevelResult(int code)
	{
		return new UpLevelResult(code);
	}

	RenameResult SC_renameResult(Task<RenameResult> future)
	{
		return new RenameResult(future);
	}

	RenameResult SC_renameResult(int code)
	{
		return new RenameResult(code);
	}

	LockResult SC_lockResult(Task<LockResult> future)
	{
		return new LockResult(future);
	}

	LockResult SC_lockResult(int code)
	{
		return new LockResult(code);
	}

	bool SC_notifyPetActive(ISession session, PetPOD petPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPetActive(petPOD));
	}

	void SC_notifyPetActive_Broadcast(List<ISession> sessions, PetPOD petPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPetActive(petPOD));
	}

	bool SC_notifyPetBagCapacity(ISession session, int capacity)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPetBagCapacity(capacity));
	}

	void SC_notifyPetBagCapacity_Broadcast(List<ISession> sessions, int capacity)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPetBagCapacity(capacity));
	}

	bool SC_notifyPetRemove(ISession session, List<long> removeList)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPetRemove(removeList));
	}

	void SC_notifyPetRemove_Broadcast(List<ISession> sessions, List<long> removeList)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPetRemove(removeList));
	}

	MixResult SC_mixResult(Task<MixResult> future)
	{
		return new MixResult(future);
	}

	MixResult SC_mixResult(int code, List<ItemShowPOD> getItems, PetPOD targetPet)
	{
		return new MixResult(code, getItems, targetPet);
	}

	MixResult SC_mixResult(int code)
	{
		return new MixResult(code);
	}

	ReSelectAttrResult SC_reSelectAttrResult(Task<ReSelectAttrResult> future)
	{
		return new ReSelectAttrResult(future);
	}

	ReSelectAttrResult SC_reSelectAttrResult(int code, PetAttrPOD newAttr)
	{
		return new ReSelectAttrResult(code, newAttr);
	}

	ReSelectAttrResult SC_reSelectAttrResult(int code)
	{
		return new ReSelectAttrResult(code);
	}

	ReSelectAttrConfirmResult SC_reSelectAttrConfirmResult(Task<ReSelectAttrConfirmResult> future)
	{
		return new ReSelectAttrConfirmResult(future);
	}

	ReSelectAttrConfirmResult SC_reSelectAttrConfirmResult(int code)
	{
		return new ReSelectAttrConfirmResult(code);
	}

	bool SC_notifyPetUpdate(ISession session, PetPOD pet)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyPetUpdate(pet));
	}

	void SC_notifyPetUpdate_Broadcast(List<ISession> sessions, PetPOD pet)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyPetUpdate(pet));
	}

	IncubateResult SC_incubateResult(Task<IncubateResult> future)
	{
		return new IncubateResult(future);
	}

	IncubateResult SC_incubateResult(int code, int petIncubateFatigue, List<long> petId)
	{
		return new IncubateResult(code, petIncubateFatigue, petId);
	}

	IncubateResult SC_incubateResult(int code)
	{
		return new IncubateResult(code);
	}
}
