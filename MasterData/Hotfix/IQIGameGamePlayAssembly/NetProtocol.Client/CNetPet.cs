using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetPet : INetClientModule
{
	public struct FreeResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> getItems;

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
			getItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2206;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.freeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			return stringBuilder.ToString();
		}
	}

	public struct UpLevelResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public PetPOD petPOD;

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
			petPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(PetPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2207;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.upLevelResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", petPOD=");
			stringBuilder.Append(petPOD);
			return stringBuilder.ToString();
		}
	}

	public struct RenameResultData : IReceiveMessage, IMessage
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
			return 2208;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.renameResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct LockResultData : IReceiveMessage, IMessage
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
			return 2209;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.lockResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPetActiveData : IReceiveMessage, IMessage
	{
		public PetPOD petPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			petPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(PetPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2210;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.notifyPetActive");
			stringBuilder.Append(", petPOD=");
			stringBuilder.Append(petPOD);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPetBagCapacityData : IReceiveMessage, IMessage
	{
		public int capacity;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			capacity = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 2211;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.notifyPetBagCapacity");
			stringBuilder.Append(", capacity=");
			stringBuilder.Append(capacity);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPetRemoveData : IReceiveMessage, IMessage
	{
		public List<long> removeList;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			removeList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 2212;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.notifyPetRemove");
			stringBuilder.Append(", removeList=");
			stringBuilder.Append(ListExtensions.ToString(removeList));
			return stringBuilder.ToString();
		}
	}

	public struct MixResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> getItems;

		public PetPOD targetPet;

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
			getItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
			targetPet = (inputStream.HasRemaining() ? inputStream.Read_pod(PetPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2216;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.mixResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", getItems=");
			stringBuilder.Append(ListExtensions.ToString(getItems));
			stringBuilder.Append(", targetPet=");
			stringBuilder.Append(targetPet);
			return stringBuilder.ToString();
		}
	}

	public struct ReSelectAttrResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public PetAttrPOD newAttr;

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
			newAttr = (inputStream.HasRemaining() ? inputStream.Read_pod(PetAttrPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2217;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.reSelectAttrResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", newAttr=");
			stringBuilder.Append(newAttr);
			return stringBuilder.ToString();
		}
	}

	public struct ReSelectAttrConfirmResultData : IReceiveMessage, IMessage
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
			return 2218;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.reSelectAttrConfirmResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyPetUpdateData : IReceiveMessage, IMessage
	{
		public PetPOD pet;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			pet = (inputStream.HasRemaining() ? inputStream.Read_pod(PetPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 2219;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.notifyPetUpdate");
			stringBuilder.Append(", pet=");
			stringBuilder.Append(pet);
			return stringBuilder.ToString();
		}
	}

	public struct IncubateResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int petIncubateFatigue;

		public List<long> petId;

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
			petIncubateFatigue = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			petId = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
		}

		public int GetMessageId()
		{
			return 2221;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet.incubateResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", petIncubateFatigue=");
			stringBuilder.Append(petIncubateFatigue);
			stringBuilder.Append(", petId=");
			stringBuilder.Append(ListExtensions.ToString(petId));
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction freeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<FreeResultData> messageWrapper = (MessageWrapper<FreeResultData>)wrapper;
			SC_freeResult(session, ref messageWrapper.message);
			MessageWrapperPool<FreeResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction upLevelResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<UpLevelResultData> messageWrapper = (MessageWrapper<UpLevelResultData>)wrapper;
			SC_upLevelResult(session, ref messageWrapper.message);
			MessageWrapperPool<UpLevelResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction renameResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<RenameResultData> messageWrapper = (MessageWrapper<RenameResultData>)wrapper;
			SC_renameResult(session, ref messageWrapper.message);
			MessageWrapperPool<RenameResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction lockResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LockResultData> messageWrapper = (MessageWrapper<LockResultData>)wrapper;
			SC_lockResult(session, ref messageWrapper.message);
			MessageWrapperPool<LockResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyPetActive_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPetActiveData> messageWrapper = (MessageWrapper<NotifyPetActiveData>)wrapper;
			SC_notifyPetActive(session, messageWrapper.message.petPOD);
			MessageWrapperPool<NotifyPetActiveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyPetBagCapacity_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPetBagCapacityData> messageWrapper = (MessageWrapper<NotifyPetBagCapacityData>)wrapper;
			SC_notifyPetBagCapacity(session, messageWrapper.message.capacity);
			MessageWrapperPool<NotifyPetBagCapacityData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyPetRemove_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPetRemoveData> messageWrapper = (MessageWrapper<NotifyPetRemoveData>)wrapper;
			SC_notifyPetRemove(session, messageWrapper.message.removeList);
			MessageWrapperPool<NotifyPetRemoveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction mixResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<MixResultData> messageWrapper = (MessageWrapper<MixResultData>)wrapper;
			SC_mixResult(session, ref messageWrapper.message);
			MessageWrapperPool<MixResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction reSelectAttrResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReSelectAttrResultData> messageWrapper = (MessageWrapper<ReSelectAttrResultData>)wrapper;
			SC_reSelectAttrResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReSelectAttrResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction reSelectAttrConfirmResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReSelectAttrConfirmResultData> messageWrapper = (MessageWrapper<ReSelectAttrConfirmResultData>)wrapper;
			SC_reSelectAttrConfirmResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReSelectAttrConfirmResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyPetUpdate_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyPetUpdateData> messageWrapper = (MessageWrapper<NotifyPetUpdateData>)wrapper;
			SC_notifyPetUpdate(session, messageWrapper.message.pet);
			MessageWrapperPool<NotifyPetUpdateData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction incubateResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<IncubateResultData> messageWrapper = (MessageWrapper<IncubateResultData>)wrapper;
			SC_incubateResult(session, ref messageWrapper.message);
			MessageWrapperPool<IncubateResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				2206,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<FreeResultData> messageWrapper = MessageWrapperPool<FreeResultData>.Get();
					messageWrapper.Init(session, freeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2207,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<UpLevelResultData> messageWrapper = MessageWrapperPool<UpLevelResultData>.Get();
					messageWrapper.Init(session, upLevelResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2208,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<RenameResultData> messageWrapper = MessageWrapperPool<RenameResultData>.Get();
					messageWrapper.Init(session, renameResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2209,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LockResultData> messageWrapper = MessageWrapperPool<LockResultData>.Get();
					messageWrapper.Init(session, lockResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2210,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPetActiveData> messageWrapper = MessageWrapperPool<NotifyPetActiveData>.Get();
					messageWrapper.Init(session, notifyPetActive_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2211,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPetBagCapacityData> messageWrapper = MessageWrapperPool<NotifyPetBagCapacityData>.Get();
					messageWrapper.Init(session, notifyPetBagCapacity_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2212,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPetRemoveData> messageWrapper = MessageWrapperPool<NotifyPetRemoveData>.Get();
					messageWrapper.Init(session, notifyPetRemove_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2216,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<MixResultData> messageWrapper = MessageWrapperPool<MixResultData>.Get();
					messageWrapper.Init(session, mixResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2217,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReSelectAttrResultData> messageWrapper = MessageWrapperPool<ReSelectAttrResultData>.Get();
					messageWrapper.Init(session, reSelectAttrResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2218,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReSelectAttrConfirmResultData> messageWrapper = MessageWrapperPool<ReSelectAttrConfirmResultData>.Get();
					messageWrapper.Init(session, reSelectAttrConfirmResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2219,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyPetUpdateData> messageWrapper = MessageWrapperPool<NotifyPetUpdateData>.Get();
					messageWrapper.Init(session, notifyPetUpdate_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				2221,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<IncubateResultData> messageWrapper = MessageWrapperPool<IncubateResultData>.Get();
					messageWrapper.Init(session, incubateResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_freeResult(ISession session, ref FreeResultData message)
	{
		_SC_freeResult(session, ref message);
	}

	void _SC_freeResult(ISession session, ref FreeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2206, message.code);
		Singleton<MsgAsyncAwaiter<FreeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_upLevelResult(ISession session, ref UpLevelResultData message)
	{
		_SC_upLevelResult(session, ref message);
	}

	void _SC_upLevelResult(ISession session, ref UpLevelResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2207, message.code);
		Singleton<MsgAsyncAwaiter<UpLevelResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_renameResult(ISession session, ref RenameResultData message)
	{
		_SC_renameResult(session, ref message);
	}

	void _SC_renameResult(ISession session, ref RenameResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2208, message.code);
		Singleton<MsgAsyncAwaiter<RenameResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_lockResult(ISession session, ref LockResultData message)
	{
		_SC_lockResult(session, ref message);
	}

	void _SC_lockResult(ISession session, ref LockResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2209, message.code);
		Singleton<MsgAsyncAwaiter<LockResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyPetActive(ISession session, PetPOD petPOD);

	protected void SC_notifyPetBagCapacity(ISession session, int capacity);

	protected void SC_notifyPetRemove(ISession session, List<long> removeList);

	void SC_mixResult(ISession session, ref MixResultData message)
	{
		_SC_mixResult(session, ref message);
	}

	void _SC_mixResult(ISession session, ref MixResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2216, message.code);
		Singleton<MsgAsyncAwaiter<MixResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_reSelectAttrResult(ISession session, ref ReSelectAttrResultData message)
	{
		_SC_reSelectAttrResult(session, ref message);
	}

	void _SC_reSelectAttrResult(ISession session, ref ReSelectAttrResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2217, message.code);
		Singleton<MsgAsyncAwaiter<ReSelectAttrResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_reSelectAttrConfirmResult(ISession session, ref ReSelectAttrConfirmResultData message)
	{
		_SC_reSelectAttrConfirmResult(session, ref message);
	}

	void _SC_reSelectAttrConfirmResult(ISession session, ref ReSelectAttrConfirmResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2218, message.code);
		Singleton<MsgAsyncAwaiter<ReSelectAttrConfirmResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyPetUpdate(ISession session, PetPOD pet);

	void SC_incubateResult(ISession session, ref IncubateResultData message)
	{
		_SC_incubateResult(session, ref message);
	}

	void _SC_incubateResult(ISession session, ref IncubateResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(2221, message.code);
		Singleton<MsgAsyncAwaiter<IncubateResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<FreeResultData> CS_free(List<long> idList)
	{
		return _CS_free(idList);
	}

	UniTask<FreeResultData> _CS_free(List<long> idList)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<FreeResultData>(default);
		}
		UniTask<FreeResultData> result = Singleton<MsgAsyncAwaiter<FreeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_free(idList));
			NetProtocolHelper.beginCallRequest?.Invoke(2206);
		}
		return result;
	}

	static SendPackage Pack_for_free(List<long> idList)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2202;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_long(idList);
		return sendPackage;
	}

	UniTask<UpLevelResultData> CS_upLevel(long id, int itemCount)
	{
		return _CS_upLevel(id, itemCount);
	}

	UniTask<UpLevelResultData> _CS_upLevel(long id, int itemCount)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<UpLevelResultData>(default);
		}
		UniTask<UpLevelResultData> result = Singleton<MsgAsyncAwaiter<UpLevelResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_upLevel(id, itemCount));
			NetProtocolHelper.beginCallRequest?.Invoke(2207);
		}
		return result;
	}

	static SendPackage Pack_for_upLevel(long id, int itemCount)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2203;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(id);
		outputStream.Write_int(itemCount);
		return sendPackage;
	}

	UniTask<RenameResultData> CS_rename(long id, string newName)
	{
		return _CS_rename(id, newName);
	}

	UniTask<RenameResultData> _CS_rename(long id, string newName)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<RenameResultData>(default);
		}
		UniTask<RenameResultData> result = Singleton<MsgAsyncAwaiter<RenameResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_rename(id, newName));
			NetProtocolHelper.beginCallRequest?.Invoke(2208);
		}
		return result;
	}

	static SendPackage Pack_for_rename(long id, string newName)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2204;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(id);
		outputStream.Write_string(newName);
		return sendPackage;
	}

	UniTask<LockResultData> CS_lock(long id, bool isLock)
	{
		return _CS_lock(id, isLock);
	}

	UniTask<LockResultData> _CS_lock(long id, bool isLock)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<LockResultData>(default);
		}
		UniTask<LockResultData> result = Singleton<MsgAsyncAwaiter<LockResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_lock(id, isLock));
			NetProtocolHelper.beginCallRequest?.Invoke(2209);
		}
		return result;
	}

	static SendPackage Pack_for_lock(long id, bool isLock)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2205;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(id);
		outputStream.Write_boolean(isLock);
		return sendPackage;
	}

	UniTask<MixResultData> CS_mix(long srcId, long targetId, int attrIndex)
	{
		return _CS_mix(srcId, targetId, attrIndex);
	}

	UniTask<MixResultData> _CS_mix(long srcId, long targetId, int attrIndex)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<MixResultData>(default);
		}
		UniTask<MixResultData> result = Singleton<MsgAsyncAwaiter<MixResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_mix(srcId, targetId, attrIndex));
			NetProtocolHelper.beginCallRequest?.Invoke(2216);
		}
		return result;
	}

	static SendPackage Pack_for_mix(long srcId, long targetId, int attrIndex)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2213;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(srcId);
		outputStream.Write_long(targetId);
		outputStream.Write_int(attrIndex);
		return sendPackage;
	}

	UniTask<ReSelectAttrResultData> CS_reSelectAttr(long id, int attrIndex)
	{
		return _CS_reSelectAttr(id, attrIndex);
	}

	UniTask<ReSelectAttrResultData> _CS_reSelectAttr(long id, int attrIndex)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReSelectAttrResultData>(default);
		}
		UniTask<ReSelectAttrResultData> result = Singleton<MsgAsyncAwaiter<ReSelectAttrResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_reSelectAttr(id, attrIndex));
			NetProtocolHelper.beginCallRequest?.Invoke(2217);
		}
		return result;
	}

	static SendPackage Pack_for_reSelectAttr(long id, int attrIndex)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2214;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(id);
		outputStream.Write_int(attrIndex);
		return sendPackage;
	}

	UniTask<ReSelectAttrConfirmResultData> CS_reSelectAttrConfirm(long id, bool save)
	{
		return _CS_reSelectAttrConfirm(id, save);
	}

	UniTask<ReSelectAttrConfirmResultData> _CS_reSelectAttrConfirm(long id, bool save)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReSelectAttrConfirmResultData>(default);
		}
		UniTask<ReSelectAttrConfirmResultData> result = Singleton<MsgAsyncAwaiter<ReSelectAttrConfirmResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_reSelectAttrConfirm(id, save));
			NetProtocolHelper.beginCallRequest?.Invoke(2218);
		}
		return result;
	}

	static SendPackage Pack_for_reSelectAttrConfirm(long id, bool save)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2215;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(id);
		outputStream.Write_boolean(save);
		return sendPackage;
	}

	UniTask<IncubateResultData> CS_incubate(int itemCid, int count)
	{
		return _CS_incubate(itemCid, count);
	}

	UniTask<IncubateResultData> _CS_incubate(int itemCid, int count)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<IncubateResultData>(default);
		}
		UniTask<IncubateResultData> result = Singleton<MsgAsyncAwaiter<IncubateResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_incubate(itemCid, count));
			NetProtocolHelper.beginCallRequest?.Invoke(2221);
		}
		return result;
	}

	static SendPackage Pack_for_incubate(int itemCid, int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 2220;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(itemCid);
		outputStream.Write_int(count);
		return sendPackage;
	}
}
