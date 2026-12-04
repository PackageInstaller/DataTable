using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class NetProtocolHelper
{
	public delegate void BeginCallRequest(int messageId);

	public delegate void EndCallRequest(int messageId, int code);

	public static BeginCallRequest beginCallRequest;

	public static EndCallRequest endCallRequest;

	public static void ServerLog(int messageId, string message)
	{
		if (messageId != 1002004 && messageId != 1002025)
		{
			Debug.Log(message);
		}
	}

	public static bool SendMessage(ISession session, MessageResult messageResult)
	{
		session.GetExecutor().Execute(() =>
		{
			SendPackage pack = messageResult.ToPackage();
			session.SendPack(pack);
		});
		return true;
	}

	public static bool SendMessage(ISession session, MessageNotify messageNotify)
	{
		if (session == null)
		{
			return false;
		}
		session.GetExecutor().Execute(() =>
		{
			SendPackage pack = messageNotify.ToPackage();
			session.SendPack(pack);
		});
		return true;
	}

	public static void BroadcastMessage(List<ISession> sessions, MessageNotify messageNotify)
	{
		if (sessions.Count != 0)
		{
			if (sessions.Count != 1)
			{
				throw new Exception("not support local mode BroadcastMessage");
			}
			SendMessage(sessions.get_Item(0), messageNotify);
		}
	}

	public static void Init()
	{
		ItemPOD.DynamicFactory = PODPool<ItemPOD>.Init(10);
		ItemShowPOD.DynamicFactory = PODPool<ItemShowPOD>.Init(10);
		HeroPOD.DynamicFactory = PODPool<HeroPOD>.Init(10);
		QuestPOD.DynamicFactory = PODPool<QuestPOD>.Init(10);
		UpdatePlayerInfoPOD.DynamicFactory = PODPool<UpdatePlayerInfoPOD>.Init(2);
		SChatPOD.DynamicFactory = PODPool<SChatPOD>.Init(20);
		PlayerSimplePOD.DynamicFactory = PODPool<PlayerSimplePOD>.Init(5);
		BattleUpdatePOD.DynamicFactory = PODPool<BattleUpdatePOD>.Init(20);
		LevelEntityPOD.DynamicFactory = PODPool<LevelEntityPOD>.Init(10);
		LevelBuffChangePOD.DynamicFactory = PODPool<LevelBuffChangePOD>.Init(10);
		PetPOD.DynamicFactory = PODPool<PetPOD>.Init(16);
		LevelEntityMapPOD.DynamicFactory = PODPool<LevelEntityMapPOD>.Init(20);
		LevelHeroAttrSyncPOD.DynamicFactory = PODPool<LevelHeroAttrSyncPOD>.Init(20);
		ChatRoomPOD.DynamicFactory = PODPool<ChatRoomPOD>.Init(4);
		FriendPOD.DynamicFactory = PODPool<FriendPOD>.Init(20);
		OperationEventDataPOD.DynamicFactory = PODPool<OperationEventDataPOD>.Init(20);
		RequestSaveLevelPOD.Serial_saveData = (object saveData, SOutputStream stream) =>
		{
			LevelSavePOD levelSavePOD = (LevelSavePOD)saveData;
			stream.Write_bytes(((IPOD)levelSavePOD).Serial(32));
		};
		CreateLevelPOD.UnSerial_saveData = (SInputStream stream) =>
		{
			byte[] array = stream.Read_bytes();
			if (array != null)
			{
				LevelSavePOD levelSavePOD = new LevelSavePOD();
				((IPOD)levelSavePOD).UnSerial(array);
				return levelSavePOD;
			}
			return (object)null;
		};
		GetLevelSavePOD.UnSerial_saveData = (SInputStream stream) =>
		{
			byte[] array = stream.Read_bytes();
			if (array != null)
			{
				LevelSavePOD levelSavePOD = new LevelSavePOD();
				((IPOD)levelSavePOD).UnSerial(array);
				return levelSavePOD;
			}
			return (object)null;
		};
		BattleUpdatePOD.Serial_data = BattleUpdateFactory.SerializeCommand;
		BattleUpdatePOD.UnSerial_data = BattleUpdateFactory.TryParseUpdate;
	}

	public static SendPackage GetSendPackage()
	{
		return ConcurrentClassPool<SendPackage>.Get();
	}

	public static void ReturnSendPackage(SendPackage sendPackage)
	{
		ConcurrentClassPool<SendPackage>.Put(sendPackage);
	}

	public static void ClientLog(int messageId, string message)
	{
		if (messageId <= 1000004)
		{
			if (messageId != 1004 && messageId != 1008)
			{
				_ = 1000004;
			}
		}
		else if (messageId <= 1002004)
		{
			if (messageId != 1000008)
			{
				_ = 1002004;
			}
		}
		else if (messageId != 1002025)
		{
			_ = 1002026;
		}
	}
}
