using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetEquip : INetServerModule
{
	public class UpLevelResult : MessageResult
	{
		private List<ItemShowPOD> returnItems;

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

		internal UpLevelResult(int code, List<ItemShowPOD> returnItems)
		{
			base.code = code;
			this.returnItems = ((returnItems == null) ? null : new List<ItemShowPOD>(returnItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UpLevelResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2708;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2708;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(returnItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.SC_upLevelResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", returnItems=");
			stringBuilder.Append(ListExtensions.ToString(returnItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class UpStarResult : MessageResult
	{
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

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<UpStarResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2709;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2709;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.SC_upStarResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class DecomposeResult : MessageResult
	{
		private List<ItemShowPOD> awardPods;

		public DecomposeResult(Task<DecomposeResult> future)
			: base(future)
		{
		}

		public DecomposeResult(int code)
			: base(code)
		{
		}

		public new DecomposeResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal DecomposeResult(int code, List<ItemShowPOD> awardPods)
		{
			base.code = code;
			this.awardPods = ((awardPods == null) ? null : new List<ItemShowPOD>(awardPods));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<DecomposeResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2710;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2710;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(awardPods);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.SC_decomposeResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awardPods=");
			stringBuilder.Append(ListExtensions.ToString(awardPods));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class RebornResult : MessageResult
	{
		private List<ItemShowPOD> awardPods;

		public RebornResult(Task<RebornResult> future)
			: base(future)
		{
		}

		public RebornResult(int code)
			: base(code)
		{
		}

		public new RebornResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal RebornResult(int code, List<ItemShowPOD> awardPods)
		{
			base.code = code;
			this.awardPods = ((awardPods == null) ? null : new List<ItemShowPOD>(awardPods));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<RebornResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2711;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2711;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(awardPods);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.SC_rebornResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awardPods=");
			stringBuilder.Append(ListExtensions.ToString(awardPods));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LockEquipResult : MessageResult
	{
		public LockEquipResult(Task<LockEquipResult> future)
			: base(future)
		{
		}

		public LockEquipResult(int code)
			: base(code)
		{
		}

		public new LockEquipResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<LockEquipResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2712;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2712;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.SC_lockEquipResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class WearSkinResult : MessageResult
	{
		public WearSkinResult(Task<WearSkinResult> future)
			: base(future)
		{
		}

		public WearSkinResult(int code)
			: base(code)
		{
		}

		public new WearSkinResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<WearSkinResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 2713;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2713;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.SC_wearSkinResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifySkinActive : MessageNotify
	{
		private int skinCid;

		public NotifySkinActive(int skinCid)
		{
			this.skinCid = skinCid;
		}

		public override int GetMessageId()
		{
			return 2714;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 2714;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(skinCid);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.SC_notifySkinActive { ");
			stringBuilder.Append("skinCid=");
			stringBuilder.Append(skinCid);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class UpLevelRequest : IReceiveMessage, IMessage
	{
		internal long equipId;

		internal Dictionary<int, int> items;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			equipId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			items = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
		}

		public int GetMessageId()
		{
			return 2702;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.upLevel");
			stringBuilder.Append(", equipId=");
			stringBuilder.Append(equipId);
			stringBuilder.Append(", items=");
			stringBuilder.Append(DictionaryExtensions.ToString(items));
			return stringBuilder.ToString();
		}
	}

	private class UpStarRequest : IReceiveMessage, IMessage
	{
		internal long equipId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			equipId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2703;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.upStar");
			stringBuilder.Append(", equipId=");
			stringBuilder.Append(equipId);
			return stringBuilder.ToString();
		}
	}

	private class DecomposeRequest : IReceiveMessage, IMessage
	{
		internal List<long> equipIds;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			equipIds = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 2704;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.decompose");
			stringBuilder.Append(", equipIds=");
			stringBuilder.Append(ListExtensions.ToString(equipIds));
			return stringBuilder.ToString();
		}
	}

	private class RebornRequest : IReceiveMessage, IMessage
	{
		internal long equipId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			equipId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2705;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.reborn");
			stringBuilder.Append(", equipId=");
			stringBuilder.Append(equipId);
			return stringBuilder.ToString();
		}
	}

	private class LockEquipRequest : IReceiveMessage, IMessage
	{
		internal List<long> equipIds;

		internal bool isLock;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			equipIds = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
			isLock = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 2706;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.lockEquip");
			stringBuilder.Append(", equipIds=");
			stringBuilder.Append(ListExtensions.ToString(equipIds));
			stringBuilder.Append(", isLock=");
			stringBuilder.Append(isLock);
			return stringBuilder.ToString();
		}
	}

	private class WearSkinRequest : IReceiveMessage, IMessage
	{
		internal int skinCid;

		internal long equipId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			skinCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			equipId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 2707;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.wearSkin");
			stringBuilder.Append(", skinCid=");
			stringBuilder.Append(skinCid);
			stringBuilder.Append(", equipId=");
			stringBuilder.Append(equipId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				2702,
				(ISession session, IReceiveMessage data) =>
				{
					UpLevelRequest upLevelRequest = (UpLevelRequest)data;
					return CS_upLevel(session, upLevelRequest.equipId, upLevelRequest.items);
				}
			},
			{
				2703,
				(ISession session, IReceiveMessage data) =>
				{
					UpStarRequest upStarRequest = (UpStarRequest)data;
					return CS_upStar(session, upStarRequest.equipId);
				}
			},
			{
				2704,
				(ISession session, IReceiveMessage data) =>
				{
					DecomposeRequest decomposeRequest = (DecomposeRequest)data;
					return CS_decompose(session, decomposeRequest.equipIds);
				}
			},
			{
				2705,
				(ISession session, IReceiveMessage data) =>
				{
					RebornRequest rebornRequest = (RebornRequest)data;
					return CS_reborn(session, rebornRequest.equipId);
				}
			},
			{
				2706,
				(ISession session, IReceiveMessage data) =>
				{
					LockEquipRequest lockEquipRequest = (LockEquipRequest)data;
					return CS_lockEquip(session, lockEquipRequest.equipIds, lockEquipRequest.isLock);
				}
			},
			{
				2707,
				(ISession session, IReceiveMessage data) =>
				{
					WearSkinRequest wearSkinRequest = (WearSkinRequest)data;
					return CS_wearSkin(session, wearSkinRequest.skinCid, wearSkinRequest.equipId);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				2702,
				() => new UpLevelRequest()
			},
			{
				2703,
				() => new UpStarRequest()
			},
			{
				2704,
				() => new DecomposeRequest()
			},
			{
				2705,
				() => new RebornRequest()
			},
			{
				2706,
				() => new LockEquipRequest()
			},
			{
				2707,
				() => new WearSkinRequest()
			}
		};
	}

	protected UpLevelResult CS_upLevel(ISession session, long equipId, Dictionary<int, int> items);

	protected UpStarResult CS_upStar(ISession session, long equipId);

	protected DecomposeResult CS_decompose(ISession session, List<long> equipIds);

	protected RebornResult CS_reborn(ISession session, long equipId);

	protected LockEquipResult CS_lockEquip(ISession session, List<long> equipIds, bool isLock);

	protected WearSkinResult CS_wearSkin(ISession session, int skinCid, long equipId);

	UpLevelResult SC_upLevelResult(Task<UpLevelResult> future)
	{
		return new UpLevelResult(future);
	}

	UpLevelResult SC_upLevelResult(int code, List<ItemShowPOD> returnItems)
	{
		return new UpLevelResult(code, returnItems);
	}

	UpLevelResult SC_upLevelResult(int code)
	{
		return new UpLevelResult(code);
	}

	UpStarResult SC_upStarResult(Task<UpStarResult> future)
	{
		return new UpStarResult(future);
	}

	UpStarResult SC_upStarResult(int code)
	{
		return new UpStarResult(code);
	}

	DecomposeResult SC_decomposeResult(Task<DecomposeResult> future)
	{
		return new DecomposeResult(future);
	}

	DecomposeResult SC_decomposeResult(int code, List<ItemShowPOD> awardPods)
	{
		return new DecomposeResult(code, awardPods);
	}

	DecomposeResult SC_decomposeResult(int code)
	{
		return new DecomposeResult(code);
	}

	RebornResult SC_rebornResult(Task<RebornResult> future)
	{
		return new RebornResult(future);
	}

	RebornResult SC_rebornResult(int code, List<ItemShowPOD> awardPods)
	{
		return new RebornResult(code, awardPods);
	}

	RebornResult SC_rebornResult(int code)
	{
		return new RebornResult(code);
	}

	LockEquipResult SC_lockEquipResult(Task<LockEquipResult> future)
	{
		return new LockEquipResult(future);
	}

	LockEquipResult SC_lockEquipResult(int code)
	{
		return new LockEquipResult(code);
	}

	WearSkinResult SC_wearSkinResult(Task<WearSkinResult> future)
	{
		return new WearSkinResult(future);
	}

	WearSkinResult SC_wearSkinResult(int code)
	{
		return new WearSkinResult(code);
	}

	bool SC_notifySkinActive(ISession session, int skinCid)
	{
		return NetProtocolHelper.SendMessage(session, new NotifySkinActive(skinCid));
	}

	void SC_notifySkinActive_Broadcast(List<ISession> sessions, int skinCid)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifySkinActive(skinCid));
	}
}
