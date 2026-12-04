using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetBattleLogic : INetClientModule
{
	public struct CastSkillResultData : IReceiveMessage, IMessage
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
			return 1003012;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.CastSkillResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct AutoBattleResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public bool open;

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
			open = inputStream.HasRemaining() && inputStream.Read_boolean();
		}

		public int GetMessageId()
		{
			return 1003013;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.AutoBattleResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", open=");
			stringBuilder.Append(open);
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
			return 1003014;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.ReadyToStartResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyEnterData : IReceiveMessage, IMessage
	{
		public BattleEnterPOD battle;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			battle = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleEnterPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1003015;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.NotifyEnter");
			stringBuilder.Append(", battle=");
			stringBuilder.Append(battle);
			return stringBuilder.ToString();
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct NotifyLeaveData : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage _package)
		{
			_ = _package.InputStream;
		}

		public int GetMessageId()
		{
			return 1003016;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.NotifyLeave");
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
			return 1003017;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.NotifyStart");
			return stringBuilder.ToString();
		}
	}

	public struct NotifyEndData : IReceiveMessage, IMessage
	{
		public BattleEndPOD endPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			endPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleEndPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1003018;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.NotifyEnd");
			stringBuilder.Append(", endPOD=");
			stringBuilder.Append(endPOD);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyUpdatesData : IReceiveMessage, IMessage
	{
		public BattleUpdatesPOD updates;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			updates = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleUpdatesPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1003019;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.NotifyUpdates");
			stringBuilder.Append(", updates=");
			stringBuilder.Append(updates);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyRestartData : IReceiveMessage, IMessage
	{
		public BattleEnterPOD restartPOD;

		public int restartCount;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			restartPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleEnterPOD.DynamicFactory) : null);
			restartCount = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1003020;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.NotifyRestart");
			stringBuilder.Append(", restartPOD=");
			stringBuilder.Append(restartPOD);
			stringBuilder.Append(", restartCount=");
			stringBuilder.Append(restartCount);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction CastSkillResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<CastSkillResultData> messageWrapper = (MessageWrapper<CastSkillResultData>)wrapper;
			SC_CastSkillResult(session, ref messageWrapper.message);
			MessageWrapperPool<CastSkillResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction AutoBattleResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<AutoBattleResultData> messageWrapper = (MessageWrapper<AutoBattleResultData>)wrapper;
			SC_AutoBattleResult(session, ref messageWrapper.message);
			MessageWrapperPool<AutoBattleResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction ReadyToStartResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<ReadyToStartResultData> messageWrapper = (MessageWrapper<ReadyToStartResultData>)wrapper;
			SC_ReadyToStartResult(session, ref messageWrapper.message);
			MessageWrapperPool<ReadyToStartResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyEnter_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyEnterData> messageWrapper = (MessageWrapper<NotifyEnterData>)wrapper;
			SC_NotifyEnter(session, messageWrapper.message.battle);
			MessageWrapperPool<NotifyEnterData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyLeave_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyLeaveData> messageWrapper = (MessageWrapper<NotifyLeaveData>)wrapper;
			SC_NotifyLeave(session);
			MessageWrapperPool<NotifyLeaveData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyStart_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartData> messageWrapper = (MessageWrapper<NotifyStartData>)wrapper;
			SC_NotifyStart(session);
			MessageWrapperPool<NotifyStartData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyEnd_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyEndData> messageWrapper = (MessageWrapper<NotifyEndData>)wrapper;
			SC_NotifyEnd(session, messageWrapper.message.endPOD);
			MessageWrapperPool<NotifyEndData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyUpdates_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyUpdatesData> messageWrapper = (MessageWrapper<NotifyUpdatesData>)wrapper;
			SC_NotifyUpdates(session, messageWrapper.message.updates);
			MessageWrapperPool<NotifyUpdatesData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction NotifyRestart_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyRestartData> messageWrapper = (MessageWrapper<NotifyRestartData>)wrapper;
			SC_NotifyRestart(session, messageWrapper.message.restartPOD, messageWrapper.message.restartCount);
			MessageWrapperPool<NotifyRestartData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1003012,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<CastSkillResultData> messageWrapper = MessageWrapperPool<CastSkillResultData>.Get();
					messageWrapper.Init(session, CastSkillResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003013,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<AutoBattleResultData> messageWrapper = MessageWrapperPool<AutoBattleResultData>.Get();
					messageWrapper.Init(session, AutoBattleResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003014,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<ReadyToStartResultData> messageWrapper = MessageWrapperPool<ReadyToStartResultData>.Get();
					messageWrapper.Init(session, ReadyToStartResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003015,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyEnterData> messageWrapper = MessageWrapperPool<NotifyEnterData>.Get();
					messageWrapper.Init(session, NotifyEnter_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003016,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyLeaveData> messageWrapper = MessageWrapperPool<NotifyLeaveData>.Get();
					messageWrapper.Init(session, NotifyLeave_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003017,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartData> messageWrapper = MessageWrapperPool<NotifyStartData>.Get();
					messageWrapper.Init(session, NotifyStart_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003018,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyEndData> messageWrapper = MessageWrapperPool<NotifyEndData>.Get();
					messageWrapper.Init(session, NotifyEnd_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003019,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyUpdatesData> messageWrapper = MessageWrapperPool<NotifyUpdatesData>.Get();
					messageWrapper.Init(session, NotifyUpdates_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1003020,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyRestartData> messageWrapper = MessageWrapperPool<NotifyRestartData>.Get();
					messageWrapper.Init(session, NotifyRestart_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_CastSkillResult(ISession session, ref CastSkillResultData message)
	{
		_SC_CastSkillResult(session, ref message);
	}

	void _SC_CastSkillResult(ISession session, ref CastSkillResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1003012, message.code);
		Singleton<MsgAsyncAwaiter<CastSkillResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_AutoBattleResult(ISession session, ref AutoBattleResultData message)
	{
		_SC_AutoBattleResult(session, ref message);
	}

	void _SC_AutoBattleResult(ISession session, ref AutoBattleResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1003013, message.code);
		Singleton<MsgAsyncAwaiter<AutoBattleResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	void SC_ReadyToStartResult(ISession session, ref ReadyToStartResultData message)
	{
		_SC_ReadyToStartResult(session, ref message);
	}

	void _SC_ReadyToStartResult(ISession session, ref ReadyToStartResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1003014, message.code);
		Singleton<MsgAsyncAwaiter<ReadyToStartResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_NotifyEnter(ISession session, BattleEnterPOD battle);

	protected void SC_NotifyLeave(ISession session);

	protected void SC_NotifyStart(ISession session);

	protected void SC_NotifyEnd(ISession session, BattleEndPOD endPOD);

	protected void SC_NotifyUpdates(ISession session, BattleUpdatesPOD updates);

	protected void SC_NotifyRestart(ISession session, BattleEnterPOD restartPOD, int restartCount);

	UniTask<ReadyToStartResultData> CS_ReadyToStart(int randomSeed)
	{
		return _CS_ReadyToStart(randomSeed);
	}

	UniTask<ReadyToStartResultData> _CS_ReadyToStart(int randomSeed)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<ReadyToStartResultData>(default);
		}
		UniTask<ReadyToStartResultData> result = Singleton<MsgAsyncAwaiter<ReadyToStartResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_ReadyToStart(randomSeed));
			NetProtocolHelper.beginCallRequest?.Invoke(1003014);
		}
		return result;
	}

	static SendPackage Pack_for_ReadyToStart(int randomSeed)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003002;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(randomSeed);
		return sendPackage;
	}

	bool CS_RequestLeave()
	{
		return _CS_RequestLeave();
	}

	bool _CS_RequestLeave()
	{
		return GetSession()?.SendPack(Pack_for_RequestLeave()) ?? false;
	}

	static SendPackage Pack_for_RequestLeave()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003003;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<CastSkillResultData> CS_CastSkill(BattleSkillPOD skillPOD)
	{
		return _CS_CastSkill(skillPOD);
	}

	UniTask<CastSkillResultData> _CS_CastSkill(BattleSkillPOD skillPOD)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<CastSkillResultData>(default);
		}
		UniTask<CastSkillResultData> result = Singleton<MsgAsyncAwaiter<CastSkillResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_CastSkill(skillPOD));
			NetProtocolHelper.beginCallRequest?.Invoke(1003012);
		}
		return result;
	}

	static SendPackage Pack_for_CastSkill(BattleSkillPOD skillPOD)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003004;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(skillPOD);
		return sendPackage;
	}

	bool CS_CastComplete()
	{
		return _CS_CastComplete();
	}

	bool _CS_CastComplete()
	{
		return GetSession()?.SendPack(Pack_for_CastComplete()) ?? false;
	}

	static SendPackage Pack_for_CastComplete()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003005;
		sendPackage.StartWrite();
		return sendPackage;
	}

	UniTask<AutoBattleResultData> CS_AutoBattle(BattleAutoPOD openPOD)
	{
		return _CS_AutoBattle(openPOD);
	}

	UniTask<AutoBattleResultData> _CS_AutoBattle(BattleAutoPOD openPOD)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<AutoBattleResultData>(default);
		}
		UniTask<AutoBattleResultData> result = Singleton<MsgAsyncAwaiter<AutoBattleResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_AutoBattle(openPOD));
			NetProtocolHelper.beginCallRequest?.Invoke(1003013);
		}
		return result;
	}

	static SendPackage Pack_for_AutoBattle(BattleAutoPOD openPOD)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003006;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_pod(openPOD);
		return sendPackage;
	}

	bool CS_Substitute(int oldGuid)
	{
		return _CS_Substitute(oldGuid);
	}

	bool _CS_Substitute(int oldGuid)
	{
		return GetSession()?.SendPack(Pack_for_Substitute(oldGuid)) ?? false;
	}

	static SendPackage Pack_for_Substitute(int oldGuid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003007;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(oldGuid);
		return sendPackage;
	}

	bool CS_SkipBattle()
	{
		return _CS_SkipBattle();
	}

	bool _CS_SkipBattle()
	{
		return GetSession()?.SendPack(Pack_for_SkipBattle()) ?? false;
	}

	static SendPackage Pack_for_SkipBattle()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003008;
		sendPackage.StartWrite();
		return sendPackage;
	}

	bool CS_RequestGuideBattle(int guideBattleCid)
	{
		return _CS_RequestGuideBattle(guideBattleCid);
	}

	bool _CS_RequestGuideBattle(int guideBattleCid)
	{
		return GetSession()?.SendPack(Pack_for_RequestGuideBattle(guideBattleCid)) ?? false;
	}

	static SendPackage Pack_for_RequestGuideBattle(int guideBattleCid)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003009;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(guideBattleCid);
		return sendPackage;
	}

	bool CS_RestartBattle(int restartCound)
	{
		return _CS_RestartBattle(restartCound);
	}

	bool _CS_RestartBattle(int restartCound)
	{
		return GetSession()?.SendPack(Pack_for_RestartBattle(restartCound)) ?? false;
	}

	static SendPackage Pack_for_RestartBattle(int restartCound)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003010;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(restartCound);
		return sendPackage;
	}

	bool CS_GiveUpBattle()
	{
		return _CS_GiveUpBattle();
	}

	bool _CS_GiveUpBattle()
	{
		return GetSession()?.SendPack(Pack_for_GiveUpBattle()) ?? false;
	}

	static SendPackage Pack_for_GiveUpBattle()
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1003011;
		sendPackage.StartWrite();
		return sendPackage;
	}
}
