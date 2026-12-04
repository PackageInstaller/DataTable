using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetEquip : INetClientModule
{
	public struct UpLevelResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> returnItems;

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
			returnItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2708;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.upLevelResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", returnItems=");
			stringBuilder.Append(ListExtensions.ToString(returnItems));
			return stringBuilder.ToString();
		}
	}

	public struct UpStarResultData : IReceiveMessage, IMessage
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
			return 2709;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.upStarResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct DecomposeResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> awardPods;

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
			awardPods = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2710;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.decomposeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awardPods=");
			stringBuilder.Append(ListExtensions.ToString(awardPods));
			return stringBuilder.ToString();
		}
	}

	public struct RebornResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> awardPods;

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
			awardPods = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2711;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.rebornResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", awardPods=");
			stringBuilder.Append(ListExtensions.ToString(awardPods));
			return stringBuilder.ToString();
		}
	}

	public struct LockEquipResultData : IReceiveMessage, IMessage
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
			return 2712;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.lockEquipResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct WearSkinResultData : IReceiveMessage, IMessage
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
			return 2713;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.wearSkinResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifySkinActiveData : IReceiveMessage, IMessage
	{
		public int skinCid;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			skinCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2714;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Equip.notifySkinActive");
			stringBuilder.Append(", skinCid=");
			stringBuilder.Append(skinCid);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction upLevelResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpLevelResultData> messageWrapper = (MessageWrapper<UpLevelResultData>)wrapper;
			SC_upLevelResult(session, ref messageWrapper.message);
			MessageWrapperPool<UpLevelResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction upStarResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpStarResultData> messageWrapper = (MessageWrapper<UpStarResultData>)wrapper;
			SC_upStarResult(session, ref messageWrapper.message);
			MessageWrapperPool<UpStarResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction decomposeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<DecomposeResultData> messageWrapper = (MessageWrapper<DecomposeResultData>)wrapper;
			SC_decomposeResult(session, ref messageWrapper.message);
			MessageWrapperPool<DecomposeResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction rebornResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RebornResultData> messageWrapper = (MessageWrapper<RebornResultData>)wrapper;
			SC_rebornResult(session, ref messageWrapper.message);
			MessageWrapperPool<RebornResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction lockEquipResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LockEquipResultData> messageWrapper = (MessageWrapper<LockEquipResultData>)wrapper;
			SC_lockEquipResult(session, ref messageWrapper.message);
			MessageWrapperPool<LockEquipResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction wearSkinResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<WearSkinResultData> messageWrapper = (MessageWrapper<WearSkinResultData>)wrapper;
			SC_wearSkinResult(session, ref messageWrapper.message);
			MessageWrapperPool<WearSkinResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifySkinActive_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifySkinActiveData> messageWrapper = (MessageWrapper<NotifySkinActiveData>)wrapper;
			SC_notifySkinActive(session, messageWrapper.message.skinCid);
			MessageWrapperPool<NotifySkinActiveData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				2708,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpLevelResultData> messageWrapper = MessageWrapperPool<UpLevelResultData>.Get();
					messageWrapper.Init(session, upLevelResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2709,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpStarResultData> messageWrapper = MessageWrapperPool<UpStarResultData>.Get();
					messageWrapper.Init(session, upStarResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2710,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<DecomposeResultData> messageWrapper = MessageWrapperPool<DecomposeResultData>.Get();
					messageWrapper.Init(session, decomposeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2711,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RebornResultData> messageWrapper = MessageWrapperPool<RebornResultData>.Get();
					messageWrapper.Init(session, rebornResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2712,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LockEquipResultData> messageWrapper = MessageWrapperPool<LockEquipResultData>.Get();
					messageWrapper.Init(session, lockEquipResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2713,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<WearSkinResultData> messageWrapper = MessageWrapperPool<WearSkinResultData>.Get();
					messageWrapper.Init(session, wearSkinResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2714,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifySkinActiveData> messageWrapper = MessageWrapperPool<NotifySkinActiveData>.Get();
					messageWrapper.Init(session, notifySkinActive_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_upLevelResult(ISession session, ref UpLevelResultData message)
	{
		_SC_upLevelResult(session, ref message);
	}

	void _SC_upLevelResult(ISession session, ref UpLevelResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2708, message.code);
		Singleton<MsgAsyncAwaiter<UpLevelResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_upStarResult(ISession session, ref UpStarResultData message)
	{
		_SC_upStarResult(session, ref message);
	}

	void _SC_upStarResult(ISession session, ref UpStarResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2709, message.code);
		Singleton<MsgAsyncAwaiter<UpStarResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_decomposeResult(ISession session, ref DecomposeResultData message)
	{
		_SC_decomposeResult(session, ref message);
	}

	void _SC_decomposeResult(ISession session, ref DecomposeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2710, message.code);
		Singleton<MsgAsyncAwaiter<DecomposeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_rebornResult(ISession session, ref RebornResultData message)
	{
		_SC_rebornResult(session, ref message);
	}

	void _SC_rebornResult(ISession session, ref RebornResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2711, message.code);
		Singleton<MsgAsyncAwaiter<RebornResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_lockEquipResult(ISession session, ref LockEquipResultData message)
	{
		_SC_lockEquipResult(session, ref message);
	}

	void _SC_lockEquipResult(ISession session, ref LockEquipResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2712, message.code);
		Singleton<MsgAsyncAwaiter<LockEquipResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_wearSkinResult(ISession session, ref WearSkinResultData message)
	{
		_SC_wearSkinResult(session, ref message);
	}

	void _SC_wearSkinResult(ISession session, ref WearSkinResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2713, message.code);
		Singleton<MsgAsyncAwaiter<WearSkinResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifySkinActive(ISession session, int skinCid);

	UniTask<UpLevelResultData> CS_upLevel(long equipId, Dictionary<int, int> items)
	{
		return _CS_upLevel(equipId, items);
	}

	UniTask<UpLevelResultData> _CS_upLevel(long equipId, Dictionary<int, int> items)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UpLevelResultData>(default);
		}
		UniTask<UpLevelResultData> result = Singleton<MsgAsyncAwaiter<UpLevelResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_upLevel(equipId, items));
			NetProtocolHelper.beginCallRequest?.Invoke(2708);
		}
		return result;
	}

	static SendPackage Pack_for_upLevel(long equipId, Dictionary<int, int> items)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2702;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(equipId);
		outputStream.Write_map_int_int(items);
		return sendPackage;
	}

	UniTask<UpStarResultData> CS_upStar(long equipId)
	{
		return _CS_upStar(equipId);
	}

	UniTask<UpStarResultData> _CS_upStar(long equipId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UpStarResultData>(default);
		}
		UniTask<UpStarResultData> result = Singleton<MsgAsyncAwaiter<UpStarResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_upStar(equipId));
			NetProtocolHelper.beginCallRequest?.Invoke(2709);
		}
		return result;
	}

	static SendPackage Pack_for_upStar(long equipId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2703;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(equipId);
		return sendPackage;
	}

	UniTask<DecomposeResultData> CS_decompose(List<long> equipIds)
	{
		return _CS_decompose(equipIds);
	}

	UniTask<DecomposeResultData> _CS_decompose(List<long> equipIds)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<DecomposeResultData>(default);
		}
		UniTask<DecomposeResultData> result = Singleton<MsgAsyncAwaiter<DecomposeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_decompose(equipIds));
			NetProtocolHelper.beginCallRequest?.Invoke(2710);
		}
		return result;
	}

	static SendPackage Pack_for_decompose(List<long> equipIds)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2704;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(equipIds);
		return sendPackage;
	}

	UniTask<RebornResultData> CS_reborn(long equipId)
	{
		return _CS_reborn(equipId);
	}

	UniTask<RebornResultData> _CS_reborn(long equipId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RebornResultData>(default);
		}
		UniTask<RebornResultData> result = Singleton<MsgAsyncAwaiter<RebornResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_reborn(equipId));
			NetProtocolHelper.beginCallRequest?.Invoke(2711);
		}
		return result;
	}

	static SendPackage Pack_for_reborn(long equipId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2705;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(equipId);
		return sendPackage;
	}

	UniTask<LockEquipResultData> CS_lockEquip(List<long> equipIds, bool isLock)
	{
		return _CS_lockEquip(equipIds, isLock);
	}

	UniTask<LockEquipResultData> _CS_lockEquip(List<long> equipIds, bool isLock)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<LockEquipResultData>(default);
		}
		UniTask<LockEquipResultData> result = Singleton<MsgAsyncAwaiter<LockEquipResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_lockEquip(equipIds, isLock));
			NetProtocolHelper.beginCallRequest?.Invoke(2712);
		}
		return result;
	}

	static SendPackage Pack_for_lockEquip(List<long> equipIds, bool isLock)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2706;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_list_long(equipIds);
		outputStream.Write_boolean(isLock);
		return sendPackage;
	}

	UniTask<WearSkinResultData> CS_wearSkin(int skinCid, long equipId)
	{
		return _CS_wearSkin(skinCid, equipId);
	}

	UniTask<WearSkinResultData> _CS_wearSkin(int skinCid, long equipId)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<WearSkinResultData>(default);
		}
		UniTask<WearSkinResultData> result = Singleton<MsgAsyncAwaiter<WearSkinResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_wearSkin(skinCid, equipId));
			NetProtocolHelper.beginCallRequest?.Invoke(2713);
		}
		return result;
	}

	static SendPackage Pack_for_wearSkin(int skinCid, long equipId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2707;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(skinCid);
		outputStream.Write_long(equipId);
		return sendPackage;
	}
}
