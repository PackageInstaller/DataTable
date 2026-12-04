using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetHome : INetClientModule
{
	public struct EnterHomeResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public HomePOD homePOD;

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
			homePOD = (inputStream.HasRemaining() ? inputStream.Read_pod(HomePOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 4107;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.enterHomeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", homePOD=");
			stringBuilder.Append(homePOD);
			return stringBuilder.ToString();
		}
	}

	public struct ExitHomeResultData : IReceiveMessage, IMessage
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
			return 4108;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.exitHomeResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SaveEntitysResultData : IReceiveMessage, IMessage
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
			return 4109;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.saveEntitysResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SaveNpcsResultData : IReceiveMessage, IMessage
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
			return 4110;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.saveNpcsResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct SaveFloorTilesResultData : IReceiveMessage, IMessage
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
			return 4111;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Home.saveFloorTilesResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction enterHomeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<EnterHomeResultData> messageWrapper = (MessageWrapper<EnterHomeResultData>)wrapper;
			SC_enterHomeResult(session, ref messageWrapper.message);
			MessageWrapperPool<EnterHomeResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction exitHomeResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ExitHomeResultData> messageWrapper = (MessageWrapper<ExitHomeResultData>)wrapper;
			SC_exitHomeResult(session, ref messageWrapper.message);
			MessageWrapperPool<ExitHomeResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction saveEntitysResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SaveEntitysResultData> messageWrapper = (MessageWrapper<SaveEntitysResultData>)wrapper;
			SC_saveEntitysResult(session, ref messageWrapper.message);
			MessageWrapperPool<SaveEntitysResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction saveNpcsResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SaveNpcsResultData> messageWrapper = (MessageWrapper<SaveNpcsResultData>)wrapper;
			SC_saveNpcsResult(session, ref messageWrapper.message);
			MessageWrapperPool<SaveNpcsResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction saveFloorTilesResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<SaveFloorTilesResultData> messageWrapper = (MessageWrapper<SaveFloorTilesResultData>)wrapper;
			SC_saveFloorTilesResult(session, ref messageWrapper.message);
			MessageWrapperPool<SaveFloorTilesResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				4107,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<EnterHomeResultData> messageWrapper = MessageWrapperPool<EnterHomeResultData>.Get();
					messageWrapper.Init(session, enterHomeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4108,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ExitHomeResultData> messageWrapper = MessageWrapperPool<ExitHomeResultData>.Get();
					messageWrapper.Init(session, exitHomeResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4109,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SaveEntitysResultData> messageWrapper = MessageWrapperPool<SaveEntitysResultData>.Get();
					messageWrapper.Init(session, saveEntitysResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4110,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SaveNpcsResultData> messageWrapper = MessageWrapperPool<SaveNpcsResultData>.Get();
					messageWrapper.Init(session, saveNpcsResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				4111,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<SaveFloorTilesResultData> messageWrapper = MessageWrapperPool<SaveFloorTilesResultData>.Get();
					messageWrapper.Init(session, saveFloorTilesResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_enterHomeResult(ISession session, ref EnterHomeResultData message)
	{
		_SC_enterHomeResult(session, ref message);
	}

	void _SC_enterHomeResult(ISession session, ref EnterHomeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4107, message.code);
		Singleton<MsgAsyncAwaiter<EnterHomeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_exitHomeResult(ISession session, ref ExitHomeResultData message)
	{
		_SC_exitHomeResult(session, ref message);
	}

	void _SC_exitHomeResult(ISession session, ref ExitHomeResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4108, message.code);
		Singleton<MsgAsyncAwaiter<ExitHomeResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_saveEntitysResult(ISession session, ref SaveEntitysResultData message)
	{
		_SC_saveEntitysResult(session, ref message);
	}

	void _SC_saveEntitysResult(ISession session, ref SaveEntitysResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4109, message.code);
		Singleton<MsgAsyncAwaiter<SaveEntitysResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_saveNpcsResult(ISession session, ref SaveNpcsResultData message)
	{
		_SC_saveNpcsResult(session, ref message);
	}

	void _SC_saveNpcsResult(ISession session, ref SaveNpcsResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4110, message.code);
		Singleton<MsgAsyncAwaiter<SaveNpcsResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_saveFloorTilesResult(ISession session, ref SaveFloorTilesResultData message)
	{
		_SC_saveFloorTilesResult(session, ref message);
	}

	void _SC_saveFloorTilesResult(ISession session, ref SaveFloorTilesResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(4111, message.code);
		Singleton<MsgAsyncAwaiter<SaveFloorTilesResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<EnterHomeResultData> CS_enterHome()
	{
		return _CS_enterHome();
	}

	UniTask<EnterHomeResultData> _CS_enterHome()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<EnterHomeResultData>(default);
		}
		UniTask<EnterHomeResultData> result = Singleton<MsgAsyncAwaiter<EnterHomeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_enterHome());
			NetProtocolHelper.beginCallRequest?.Invoke(4107);
		}
		return result;
	}

	static SendPackage Pack_for_enterHome()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4102;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<ExitHomeResultData> CS_exitHome()
	{
		return _CS_exitHome();
	}

	UniTask<ExitHomeResultData> _CS_exitHome()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ExitHomeResultData>(default);
		}
		UniTask<ExitHomeResultData> result = Singleton<MsgAsyncAwaiter<ExitHomeResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_exitHome());
			NetProtocolHelper.beginCallRequest?.Invoke(4108);
		}
		return result;
	}

	static SendPackage Pack_for_exitHome()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4103;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<SaveEntitysResultData> CS_saveEntitys(List<HomeEntityPOD> addEntitys, List<HomeEntityPOD> updateEntitys, List<int> deleteEntitys)
	{
		return _CS_saveEntitys(addEntitys, updateEntitys, deleteEntitys);
	}

	UniTask<SaveEntitysResultData> _CS_saveEntitys(List<HomeEntityPOD> addEntitys, List<HomeEntityPOD> updateEntitys, List<int> deleteEntitys)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SaveEntitysResultData>(default);
		}
		UniTask<SaveEntitysResultData> result = Singleton<MsgAsyncAwaiter<SaveEntitysResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_saveEntitys(addEntitys, updateEntitys, deleteEntitys));
			NetProtocolHelper.beginCallRequest?.Invoke(4109);
		}
		return result;
	}

	static SendPackage Pack_for_saveEntitys(List<HomeEntityPOD> addEntitys, List<HomeEntityPOD> updateEntitys, List<int> deleteEntitys)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4104;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_list_pod(addEntitys);
		outputStream.Write_list_pod(updateEntitys);
		outputStream.Write_list_int(deleteEntitys);
		return sendPackage;
	}

	UniTask<SaveNpcsResultData> CS_saveNpcs(List<HomeNPCPOD> updateNpcs)
	{
		return _CS_saveNpcs(updateNpcs);
	}

	UniTask<SaveNpcsResultData> _CS_saveNpcs(List<HomeNPCPOD> updateNpcs)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SaveNpcsResultData>(default);
		}
		UniTask<SaveNpcsResultData> result = Singleton<MsgAsyncAwaiter<SaveNpcsResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_saveNpcs(updateNpcs));
			NetProtocolHelper.beginCallRequest?.Invoke(4110);
		}
		return result;
	}

	static SendPackage Pack_for_saveNpcs(List<HomeNPCPOD> updateNpcs)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4105;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_list_pod(updateNpcs);
		return sendPackage;
	}

	UniTask<SaveFloorTilesResultData> CS_saveFloorTiles(Dictionary<int, int> floorList)
	{
		return _CS_saveFloorTiles(floorList);
	}

	UniTask<SaveFloorTilesResultData> _CS_saveFloorTiles(Dictionary<int, int> floorList)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<SaveFloorTilesResultData>(default);
		}
		UniTask<SaveFloorTilesResultData> result = Singleton<MsgAsyncAwaiter<SaveFloorTilesResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_saveFloorTiles(floorList));
			NetProtocolHelper.beginCallRequest?.Invoke(4111);
		}
		return result;
	}

	static SendPackage Pack_for_saveFloorTiles(Dictionary<int, int> floorList)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 4106;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_map_int_int(floorList);
		return sendPackage;
	}
}
