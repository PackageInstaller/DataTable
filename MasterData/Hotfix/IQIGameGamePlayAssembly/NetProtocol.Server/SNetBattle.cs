using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetBattle : INetServerModule
{
	public class LocalNotifyCreateBattle : MessageNotify
	{
		private LogicPlayerPOD playerPOD;

		private CreateBattlePOD battlePOD;

		public LocalNotifyCreateBattle(LogicPlayerPOD playerPOD, CreateBattlePOD battlePOD)
		{
			this.playerPOD = playerPOD;
			this.battlePOD = battlePOD;
		}

		public override int GetMessageId()
		{
			return 3205;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3205;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_pod(playerPOD);
			outputStream.Write_pod(battlePOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.SC_localNotifyCreateBattle { ");
			stringBuilder.Append("playerPOD=");
			stringBuilder.Append(playerPOD);
			stringBuilder.Append(", battlePOD=");
			stringBuilder.Append(battlePOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class LocalNotifyShutdownBattle : MessageNotify
	{
		private long battleId;

		public LocalNotifyShutdownBattle(long battleId)
		{
			this.battleId = battleId;
		}

		public override int GetMessageId()
		{
			return 3206;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3206;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_long(battleId);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.SC_localNotifyShutdownBattle { ");
			stringBuilder.Append("battleId=");
			stringBuilder.Append(battleId);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyBattleSettlement : MessageNotify
	{
		private BattleSettlementPOD battleSettlementPOD;

		public NotifyBattleSettlement(BattleSettlementPOD battleSettlementPOD)
		{
			this.battleSettlementPOD = battleSettlementPOD;
		}

		public override int GetMessageId()
		{
			return 3207;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3207;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(battleSettlementPOD);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.SC_notifyBattleSettlement { ");
			stringBuilder.Append("battleSettlementPOD=");
			stringBuilder.Append(battleSettlementPOD);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class LocalNotifyBattleStartRequest : IReceiveMessage, IMessage
	{
		internal long battleId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			battleId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 3202;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.localNotifyBattleStart");
			stringBuilder.Append(", battleId=");
			stringBuilder.Append(battleId);
			return stringBuilder.ToString();
		}
	}

	private class LocalNotifyBattleEndRequest : IReceiveMessage, IMessage
	{
		internal long battleId;

		internal BattleEndPOD resultData;

		internal BattleStatisticsPOD statisticsPOD;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			battleId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			resultData = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleEndPOD.DynamicFactory) : null);
			statisticsPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleStatisticsPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3203;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.localNotifyBattleEnd");
			stringBuilder.Append(", battleId=");
			stringBuilder.Append(battleId);
			stringBuilder.Append(", resultData=");
			stringBuilder.Append(resultData);
			stringBuilder.Append(", statisticsPOD=");
			stringBuilder.Append(statisticsPOD);
			return stringBuilder.ToString();
		}
	}

	private class LocalNotifyBattleExitRequest : IReceiveMessage, IMessage
	{
		internal long battleId;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			battleId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 3204;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.localNotifyBattleExit");
			stringBuilder.Append(", battleId=");
			stringBuilder.Append(battleId);
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				3202,
				(ISession session, IReceiveMessage data) =>
				{
					LocalNotifyBattleStartRequest localNotifyBattleStartRequest = (LocalNotifyBattleStartRequest)data;
					CS_localNotifyBattleStart(session, localNotifyBattleStartRequest.battleId);
					return VoidMessageResult.Instance;
				}
			},
			{
				3203,
				(ISession session, IReceiveMessage data) =>
				{
					LocalNotifyBattleEndRequest localNotifyBattleEndRequest = (LocalNotifyBattleEndRequest)data;
					CS_localNotifyBattleEnd(session, localNotifyBattleEndRequest.battleId, localNotifyBattleEndRequest.resultData, localNotifyBattleEndRequest.statisticsPOD);
					return VoidMessageResult.Instance;
				}
			},
			{
				3204,
				(ISession session, IReceiveMessage data) =>
				{
					LocalNotifyBattleExitRequest localNotifyBattleExitRequest = (LocalNotifyBattleExitRequest)data;
					CS_localNotifyBattleExit(session, localNotifyBattleExitRequest.battleId);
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
				3202,
				() => new LocalNotifyBattleStartRequest()
			},
			{
				3203,
				() => new LocalNotifyBattleEndRequest()
			},
			{
				3204,
				() => new LocalNotifyBattleExitRequest()
			}
		};
	}

	protected bool CS_localNotifyBattleStart(ISession session, long battleId);

	protected bool CS_localNotifyBattleEnd(ISession session, long battleId, BattleEndPOD resultData, BattleStatisticsPOD statisticsPOD);

	protected bool CS_localNotifyBattleExit(ISession session, long battleId);

	bool SC_localNotifyCreateBattle(ISession session, LogicPlayerPOD playerPOD, CreateBattlePOD battlePOD)
	{
		return NetProtocolHelper.SendMessage(session, new LocalNotifyCreateBattle(playerPOD, battlePOD));
	}

	void SC_localNotifyCreateBattle_Broadcast(List<ISession> sessions, LogicPlayerPOD playerPOD, CreateBattlePOD battlePOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new LocalNotifyCreateBattle(playerPOD, battlePOD));
	}

	bool SC_localNotifyShutdownBattle(ISession session, long battleId)
	{
		return NetProtocolHelper.SendMessage(session, new LocalNotifyShutdownBattle(battleId));
	}

	void SC_localNotifyShutdownBattle_Broadcast(List<ISession> sessions, long battleId)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new LocalNotifyShutdownBattle(battleId));
	}

	bool SC_notifyBattleSettlement(ISession session, BattleSettlementPOD battleSettlementPOD)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyBattleSettlement(battleSettlementPOD));
	}

	void SC_notifyBattleSettlement_Broadcast(List<ISession> sessions, BattleSettlementPOD battleSettlementPOD)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyBattleSettlement(battleSettlementPOD));
	}
}
