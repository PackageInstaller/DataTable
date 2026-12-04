using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetLoadPlayer : INetClientModule
{
	public struct GetRoleListResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<RoleInfoPOD> roleList;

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
			roleList = (inputStream.HasRemaining() ? inputStream.Read_list_pod(RoleInfoPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1206;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.getRoleListResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", roleList=");
			stringBuilder.Append(ListExtensions.ToString(roleList));
			return stringBuilder.ToString();
		}
	}

	public struct ChooseRoleResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public string message;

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
			message = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
		}

		public int GetMessageId()
		{
			return 1207;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.chooseRoleResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", message=");
			stringBuilder.Append(message);
			return stringBuilder.ToString();
		}
	}

	public struct CreateRoleResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public RoleInfoPOD role;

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
			role = (inputStream.HasRemaining() ? inputStream.Read_pod(RoleInfoPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1208;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.createRoleResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", role=");
			stringBuilder.Append(role);
			return stringBuilder.ToString();
		}
	}

	public struct LoadPlayerResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public PlayerPOD player;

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
			player = (inputStream.HasRemaining() ? inputStream.Read_pod(PlayerPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1209;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LoadPlayer.loadPlayerResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", player=");
			stringBuilder.Append(player);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction getRoleListResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<GetRoleListResultData> messageWrapper = (MessageWrapper<GetRoleListResultData>)wrapper;
			SC_getRoleListResult(session, ref messageWrapper.message);
			MessageWrapperPool<GetRoleListResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction chooseRoleResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ChooseRoleResultData> messageWrapper = (MessageWrapper<ChooseRoleResultData>)wrapper;
			SC_chooseRoleResult(session, ref messageWrapper.message);
			MessageWrapperPool<ChooseRoleResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction createRoleResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CreateRoleResultData> messageWrapper = (MessageWrapper<CreateRoleResultData>)wrapper;
			SC_createRoleResult(session, ref messageWrapper.message);
			MessageWrapperPool<CreateRoleResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction loadPlayerResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LoadPlayerResultData> messageWrapper = (MessageWrapper<LoadPlayerResultData>)wrapper;
			SC_loadPlayerResult(session, ref messageWrapper.message);
			MessageWrapperPool<LoadPlayerResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1206,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<GetRoleListResultData> messageWrapper = MessageWrapperPool<GetRoleListResultData>.Get();
					messageWrapper.Init(session, getRoleListResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1207,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ChooseRoleResultData> messageWrapper = MessageWrapperPool<ChooseRoleResultData>.Get();
					messageWrapper.Init(session, chooseRoleResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1208,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CreateRoleResultData> messageWrapper = MessageWrapperPool<CreateRoleResultData>.Get();
					messageWrapper.Init(session, createRoleResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1209,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LoadPlayerResultData> messageWrapper = MessageWrapperPool<LoadPlayerResultData>.Get();
					messageWrapper.Init(session, loadPlayerResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_getRoleListResult(ISession session, ref GetRoleListResultData message)
	{
		_SC_getRoleListResult(session, ref message);
	}

	void _SC_getRoleListResult(ISession session, ref GetRoleListResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1206, message.code);
		Singleton<MsgAsyncAwaiter<GetRoleListResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_chooseRoleResult(ISession session, ref ChooseRoleResultData message)
	{
		_SC_chooseRoleResult(session, ref message);
	}

	void _SC_chooseRoleResult(ISession session, ref ChooseRoleResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1207, message.code);
		Singleton<MsgAsyncAwaiter<ChooseRoleResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_createRoleResult(ISession session, ref CreateRoleResultData message)
	{
		_SC_createRoleResult(session, ref message);
	}

	void _SC_createRoleResult(ISession session, ref CreateRoleResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1208, message.code);
		Singleton<MsgAsyncAwaiter<CreateRoleResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_loadPlayerResult(ISession session, ref LoadPlayerResultData message)
	{
		_SC_loadPlayerResult(session, ref message);
	}

	void _SC_loadPlayerResult(ISession session, ref LoadPlayerResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1209, message.code);
		Singleton<MsgAsyncAwaiter<LoadPlayerResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<GetRoleListResultData> CS_getRoleList()
	{
		return _CS_getRoleList();
	}

	UniTask<GetRoleListResultData> _CS_getRoleList()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<GetRoleListResultData>(default);
		}
		UniTask<GetRoleListResultData> result = Singleton<MsgAsyncAwaiter<GetRoleListResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_getRoleList());
			NetProtocolHelper.beginCallRequest?.Invoke(1206);
		}
		return result;
	}

	static SendPackage Pack_for_getRoleList()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1202;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<ChooseRoleResultData> CS_chooseRole(long pid)
	{
		return _CS_chooseRole(pid);
	}

	UniTask<ChooseRoleResultData> _CS_chooseRole(long pid)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ChooseRoleResultData>(default);
		}
		UniTask<ChooseRoleResultData> result = Singleton<MsgAsyncAwaiter<ChooseRoleResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_chooseRole(pid));
			NetProtocolHelper.beginCallRequest?.Invoke(1207);
		}
		return result;
	}

	static SendPackage Pack_for_chooseRole(long pid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1203;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(pid);
		return sendPackage;
	}

	UniTask<CreateRoleResultData> CS_createRole(int roleCid, string name)
	{
		return _CS_createRole(roleCid, name);
	}

	UniTask<CreateRoleResultData> _CS_createRole(int roleCid, string name)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CreateRoleResultData>(default);
		}
		UniTask<CreateRoleResultData> result = Singleton<MsgAsyncAwaiter<CreateRoleResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_createRole(roleCid, name));
			NetProtocolHelper.beginCallRequest?.Invoke(1208);
		}
		return result;
	}

	static SendPackage Pack_for_createRole(int roleCid, string name)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1204;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(roleCid);
		outputStream.Write_string(name);
		return sendPackage;
	}

	UniTask<LoadPlayerResultData> CS_loadPlayer()
	{
		return _CS_loadPlayer();
	}

	UniTask<LoadPlayerResultData> _CS_loadPlayer()
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<LoadPlayerResultData>(default);
		}
		UniTask<LoadPlayerResultData> result = Singleton<MsgAsyncAwaiter<LoadPlayerResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_loadPlayer());
			NetProtocolHelper.beginCallRequest?.Invoke(1209);
		}
		return result;
	}

	static SendPackage Pack_for_loadPlayer()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1205;
		sendPackage.StartWrite();
		return sendPackage;
	}
}
