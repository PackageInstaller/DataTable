using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetBattle : INetClientModule
{
	public struct LocalNotifyCreateBattleData : IReceiveMessage, IMessage
	{
		public LogicPlayerPOD playerPOD;

		public CreateBattlePOD battlePOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			playerPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(LogicPlayerPOD.DynamicFactory) : null);
			battlePOD = (inputStream.HasRemaining() ? inputStream.Read_pod(CreateBattlePOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3205;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.localNotifyCreateBattle");
			stringBuilder.Append(", playerPOD=");
			stringBuilder.Append(playerPOD);
			stringBuilder.Append(", battlePOD=");
			stringBuilder.Append(battlePOD);
			return stringBuilder.ToString();
		}
	}

	public struct LocalNotifyShutdownBattleData : IReceiveMessage, IMessage
	{
		public long battleId;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			battleId = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
		}

		public int GetMessageId()
		{
			return 3206;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.localNotifyShutdownBattle");
			stringBuilder.Append(", battleId=");
			stringBuilder.Append(battleId);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyBattleSettlementData : IReceiveMessage, IMessage
	{
		public BattleSettlementPOD battleSettlementPOD;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			battleSettlementPOD = (inputStream.HasRemaining() ? inputStream.Read_pod(BattleSettlementPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3207;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Battle.notifyBattleSettlement");
			stringBuilder.Append(", battleSettlementPOD=");
			stringBuilder.Append(battleSettlementPOD);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction localNotifyCreateBattle_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LocalNotifyCreateBattleData> messageWrapper = (MessageWrapper<LocalNotifyCreateBattleData>)wrapper;
			SC_localNotifyCreateBattle(session, messageWrapper.message.playerPOD, messageWrapper.message.battlePOD);
			MessageWrapperPool<LocalNotifyCreateBattleData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction localNotifyShutdownBattle_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<LocalNotifyShutdownBattleData> messageWrapper = (MessageWrapper<LocalNotifyShutdownBattleData>)wrapper;
			SC_localNotifyShutdownBattle(session, messageWrapper.message.battleId);
			MessageWrapperPool<LocalNotifyShutdownBattleData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyBattleSettlement_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyBattleSettlementData> messageWrapper = (MessageWrapper<NotifyBattleSettlementData>)wrapper;
			SC_notifyBattleSettlement(session, messageWrapper.message.battleSettlementPOD);
			MessageWrapperPool<NotifyBattleSettlementData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3205,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LocalNotifyCreateBattleData> messageWrapper = MessageWrapperPool<LocalNotifyCreateBattleData>.Get();
					messageWrapper.Init(session, localNotifyCreateBattle_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3206,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<LocalNotifyShutdownBattleData> messageWrapper = MessageWrapperPool<LocalNotifyShutdownBattleData>.Get();
					messageWrapper.Init(session, localNotifyShutdownBattle_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3207,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyBattleSettlementData> messageWrapper = MessageWrapperPool<NotifyBattleSettlementData>.Get();
					messageWrapper.Init(session, notifyBattleSettlement_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	protected void SC_localNotifyCreateBattle(ISession session, LogicPlayerPOD playerPOD, CreateBattlePOD battlePOD);

	protected void SC_localNotifyShutdownBattle(ISession session, long battleId);

	protected void SC_notifyBattleSettlement(ISession session, BattleSettlementPOD battleSettlementPOD);

	bool CS_localNotifyBattleStart(long battleId)
	{
		return _CS_localNotifyBattleStart(battleId);
	}

	bool _CS_localNotifyBattleStart(long battleId)
	{
		return GetSession()?.SendPack(Pack_for_localNotifyBattleStart(battleId)) ?? false;
	}

	static SendPackage Pack_for_localNotifyBattleStart(long battleId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3202;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(battleId);
		return sendPackage;
	}

	bool CS_localNotifyBattleEnd(long battleId, BattleEndPOD resultData, BattleStatisticsPOD statisticsPOD)
	{
		return _CS_localNotifyBattleEnd(battleId, resultData, statisticsPOD);
	}

	bool _CS_localNotifyBattleEnd(long battleId, BattleEndPOD resultData, BattleStatisticsPOD statisticsPOD)
	{
		return GetSession()?.SendPack(Pack_for_localNotifyBattleEnd(battleId, resultData, statisticsPOD)) ?? false;
	}

	static SendPackage Pack_for_localNotifyBattleEnd(long battleId, BattleEndPOD resultData, BattleStatisticsPOD statisticsPOD)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3203;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_long(battleId);
		outputStream.Write_pod(resultData);
		outputStream.Write_pod(statisticsPOD);
		return sendPackage;
	}

	bool CS_localNotifyBattleExit(long battleId)
	{
		return _CS_localNotifyBattleExit(battleId);
	}

	bool _CS_localNotifyBattleExit(long battleId)
	{
		return GetSession()?.SendPack(Pack_for_localNotifyBattleExit(battleId)) ?? false;
	}

	static SendPackage Pack_for_localNotifyBattleExit(long battleId)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3204;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_long(battleId);
		return sendPackage;
	}
}
