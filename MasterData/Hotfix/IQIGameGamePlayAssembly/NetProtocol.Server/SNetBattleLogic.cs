using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetBattleLogic : INetServerModule
{
	public class CastSkillResult : MessageResult
	{
		public CastSkillResult(Task<CastSkillResult> future)
			: base(future)
		{
		}

		public CastSkillResult(int code)
			: base(code)
		{
		}

		public new CastSkillResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<CastSkillResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1003012;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003012;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_CastSkillResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class AutoBattleResult : MessageResult
	{
		private bool open;

		public AutoBattleResult(Task<AutoBattleResult> future)
			: base(future)
		{
		}

		public AutoBattleResult(int code)
			: base(code)
		{
		}

		public new AutoBattleResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal AutoBattleResult(int code, bool open)
		{
			base.code = code;
			this.open = open;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<AutoBattleResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1003013;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003013;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_boolean(open);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_AutoBattleResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", open=");
			stringBuilder.Append(open);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class ReadyToStartResult : MessageResult
	{
		public ReadyToStartResult(Task<ReadyToStartResult> future)
			: base(future)
		{
		}

		public ReadyToStartResult(int code)
			: base(code)
		{
		}

		public new ReadyToStartResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<ReadyToStartResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1003014;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003014;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(code);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_ReadyToStartResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyEnter : MessageNotify
	{
		private BattleEnterPOD battle;

		public NotifyEnter(BattleEnterPOD battle)
		{
			this.battle = battle;
		}

		public override int GetMessageId()
		{
			return 1003015;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003015;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(battle);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_NotifyEnter { ");
			stringBuilder.Append("battle=");
			stringBuilder.Append(battle);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyLeave : MessageNotify
	{
		public override int GetMessageId()
		{
			return 1003016;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003016;
			sendPackage.StartWrite();
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_NotifyLeave { ");
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStart : MessageNotify
	{
		public override int GetMessageId()
		{
			return 1003017;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003017;
			sendPackage.StartWrite();
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_NotifyStart { ");
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyEnd : MessageNotify
	{
		private BattleEndPOD endPOD;

		public NotifyEnd(BattleEndPOD endPOD)
		{
			this.endPOD = endPOD;
		}

		public override int GetMessageId()
		{
			return 1003018;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003018;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(endPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_NotifyEnd { ");
			stringBuilder.Append("endPOD=");
			stringBuilder.Append(endPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyUpdates : MessageNotify
	{
		private BattleUpdatesPOD updates;

		public NotifyUpdates(BattleUpdatesPOD updates)
		{
			this.updates = updates;
		}

		public override int GetMessageId()
		{
			return 1003019;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003019;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(updates);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_NotifyUpdates { ");
			stringBuilder.Append("updates=");
			stringBuilder.Append(updates);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyRestart : MessageNotify
	{
		private BattleEnterPOD restartPOD;

		private int restartCount;

		public NotifyRestart(BattleEnterPOD restartPOD, int restartCount)
		{
			this.restartPOD = restartPOD;
			this.restartCount = restartCount;
		}

		public override int GetMessageId()
		{
			return 1003020;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1003020;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_pod(restartPOD);
			outputStream.Write_int(restartCount);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SC_NotifyRestart { ");
			stringBuilder.Append("restartPOD=");
			stringBuilder.Append(restartPOD);
			stringBuilder.Append(", restartCount=");
			stringBuilder.Append(restartCount);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class ReadyToStartRequest : IReceiveMessage, IMessage
	{
		internal int randomSeed;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			randomSeed = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1003002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.ReadyToStart");
			stringBuilder.Append(", randomSeed=");
			stringBuilder.Append(randomSeed);
			return stringBuilder.ToString();
		}
	}

	private class RequestLeaveRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1003003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.RequestLeave");
			return stringBuilder.ToString();
		}
	}

	private class CastSkillRequest : IReceiveMessage, IMessage
	{
		internal BattleSkillPOD skillPOD;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			skillPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleSkillPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1003004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.CastSkill");
			stringBuilder.Append(", skillPOD=");
			stringBuilder.Append(skillPOD);
			return stringBuilder.ToString();
		}
	}

	private class CastCompleteRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1003005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.CastComplete");
			return stringBuilder.ToString();
		}
	}

	private class AutoBattleRequest : IReceiveMessage, IMessage
	{
		internal BattleAutoPOD openPOD;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			openPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleAutoPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1003006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.AutoBattle");
			stringBuilder.Append(", openPOD=");
			stringBuilder.Append(openPOD);
			return stringBuilder.ToString();
		}
	}

	private class SubstituteRequest : IReceiveMessage, IMessage
	{
		internal int oldGuid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			oldGuid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1003007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.Substitute");
			stringBuilder.Append(", oldGuid=");
			stringBuilder.Append(oldGuid);
			return stringBuilder.ToString();
		}
	}

	private class SkipBattleRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1003008;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.SkipBattle");
			return stringBuilder.ToString();
		}
	}

	private class RequestGuideBattleRequest : IReceiveMessage, IMessage
	{
		internal int guideBattleCid;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			guideBattleCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1003009;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.RequestGuideBattle");
			stringBuilder.Append(", guideBattleCid=");
			stringBuilder.Append(guideBattleCid);
			return stringBuilder.ToString();
		}
	}

	private class RestartBattleRequest : IReceiveMessage, IMessage
	{
		internal int restartCound;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			restartCound = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1003010;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.RestartBattle");
			stringBuilder.Append(", restartCound=");
			stringBuilder.Append(restartCound);
			return stringBuilder.ToString();
		}
	}

	private class GiveUpBattleRequest : IReceiveMessage, IMessage
	{
		public void FromPackage(ReceivePackage package)
		{
			_ = package.InputStream;
		}

		public int GetMessageId()
		{
			return 1003011;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("BattleLogic.GiveUpBattle");
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1003002,
				(ISession session, IReceiveMessage data) =>
				{
					ReadyToStartRequest readyToStartRequest = (ReadyToStartRequest)data;
					return CS_ReadyToStart(session, readyToStartRequest.randomSeed);
				}
			},
			{
				1003003,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (RequestLeaveRequest)data;
					CS_RequestLeave(session);
					return VoidMessageResult.Instance;
				}
			},
			{
				1003004,
				(ISession session, IReceiveMessage data) =>
				{
					CastSkillRequest castSkillRequest = (CastSkillRequest)data;
					return CS_CastSkill(session, castSkillRequest.skillPOD);
				}
			},
			{
				1003005,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (CastCompleteRequest)data;
					CS_CastComplete(session);
					return VoidMessageResult.Instance;
				}
			},
			{
				1003006,
				(ISession session, IReceiveMessage data) =>
				{
					AutoBattleRequest autoBattleRequest = (AutoBattleRequest)data;
					return CS_AutoBattle(session, autoBattleRequest.openPOD);
				}
			},
			{
				1003007,
				(ISession session, IReceiveMessage data) =>
				{
					SubstituteRequest substituteRequest = (SubstituteRequest)data;
					CS_Substitute(session, substituteRequest.oldGuid);
					return VoidMessageResult.Instance;
				}
			},
			{
				1003008,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (SkipBattleRequest)data;
					CS_SkipBattle(session);
					return VoidMessageResult.Instance;
				}
			},
			{
				1003009,
				(ISession session, IReceiveMessage data) =>
				{
					RequestGuideBattleRequest requestGuideBattleRequest = (RequestGuideBattleRequest)data;
					CS_RequestGuideBattle(session, requestGuideBattleRequest.guideBattleCid);
					return VoidMessageResult.Instance;
				}
			},
			{
				1003010,
				(ISession session, IReceiveMessage data) =>
				{
					RestartBattleRequest restartBattleRequest = (RestartBattleRequest)data;
					CS_RestartBattle(session, restartBattleRequest.restartCound);
					return VoidMessageResult.Instance;
				}
			},
			{
				1003011,
				(ISession session, IReceiveMessage data) =>
				{
					_ = (GiveUpBattleRequest)data;
					CS_GiveUpBattle(session);
					return VoidMessageResult.Instance;
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1003002,
				() => new ReadyToStartRequest()
			},
			{
				1003003,
				() => new RequestLeaveRequest()
			},
			{
				1003004,
				() => new CastSkillRequest()
			},
			{
				1003005,
				() => new CastCompleteRequest()
			},
			{
				1003006,
				() => new AutoBattleRequest()
			},
			{
				1003007,
				() => new SubstituteRequest()
			},
			{
				1003008,
				() => new SkipBattleRequest()
			},
			{
				1003009,
				() => new RequestGuideBattleRequest()
			},
			{
				1003010,
				() => new RestartBattleRequest()
			},
			{
				1003011,
				() => new GiveUpBattleRequest()
			}
		};
	}

	protected ReadyToStartResult CS_ReadyToStart(ISession session, int randomSeed);

	protected bool CS_RequestLeave(ISession session);

	protected CastSkillResult CS_CastSkill(ISession session, BattleSkillPOD skillPOD);

	protected bool CS_CastComplete(ISession session);

	protected AutoBattleResult CS_AutoBattle(ISession session, BattleAutoPOD openPOD);

	protected bool CS_Substitute(ISession session, int oldGuid);

	protected bool CS_SkipBattle(ISession session);

	protected bool CS_RequestGuideBattle(ISession session, int guideBattleCid);

	protected bool CS_RestartBattle(ISession session, int restartCound);

	protected bool CS_GiveUpBattle(ISession session);

	CastSkillResult SC_CastSkillResult(Task<CastSkillResult> future)
	{
		return new CastSkillResult(future);
	}

	CastSkillResult SC_CastSkillResult(int code)
	{
		return new CastSkillResult(code);
	}

	AutoBattleResult SC_AutoBattleResult(Task<AutoBattleResult> future)
	{
		return new AutoBattleResult(future);
	}

	AutoBattleResult SC_AutoBattleResult(int code, bool open)
	{
		return new AutoBattleResult(code, open);
	}

	AutoBattleResult SC_AutoBattleResult(int code)
	{
		return new AutoBattleResult(code);
	}

	ReadyToStartResult SC_ReadyToStartResult(Task<ReadyToStartResult> future)
	{
		return new ReadyToStartResult(future);
	}

	ReadyToStartResult SC_ReadyToStartResult(int code)
	{
		return new ReadyToStartResult(code);
	}

	bool SC_NotifyEnter(ISession session, BattleEnterPOD battle)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyEnter(battle));
	}

	void SC_NotifyEnter_Broadcast(List<ISession> sessions, BattleEnterPOD battle)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyEnter(battle));
	}

	bool SC_NotifyLeave(ISession session)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyLeave());
	}

	void SC_NotifyLeave_Broadcast(List<ISession> sessions)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyLeave());
	}

	bool SC_NotifyStart(ISession session)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStart());
	}

	void SC_NotifyStart_Broadcast(List<ISession> sessions)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStart());
	}

	bool SC_NotifyEnd(ISession session, BattleEndPOD endPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyEnd(endPOD));
	}

	void SC_NotifyEnd_Broadcast(List<ISession> sessions, BattleEndPOD endPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyEnd(endPOD));
	}

	bool SC_NotifyUpdates(ISession session, BattleUpdatesPOD updates)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyUpdates(updates));
	}

	void SC_NotifyUpdates_Broadcast(List<ISession> sessions, BattleUpdatesPOD updates)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyUpdates(updates));
	}

	bool SC_NotifyRestart(ISession session, BattleEnterPOD restartPOD, int restartCount)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyRestart(restartPOD, restartCount));
	}

	void SC_NotifyRestart_Broadcast(List<ISession> sessions, BattleEnterPOD restartPOD, int restartCount)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyRestart(restartPOD, restartCount));
	}
}
