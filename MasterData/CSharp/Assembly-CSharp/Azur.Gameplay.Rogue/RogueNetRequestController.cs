using System;
using Azur.Gameplay.Core.Net;
using XLua;

namespace Azur.Gameplay.Rogue;

public class RogueNetRequestController : RogueBaseController
{
	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
	}

	public void ReqEnterRoom(uint roomGuid, OnNetMsgCallback callback = null)
	{
	}

	public void ReqSelectCarpDragon(uint id, uint type, OnNetMsgCallback callback = null)
	{
	}

	public void ReqLikeEventSelect(uint gatherId, uint eventId)
	{
	}

	public void ReqLikeEventTriggerNext(int eventId, OnNetMsgCallback callback = null)
	{
	}

	public void ReqRogueLikeShopInfo(uint npcid, uint npcGuid)
	{
	}

	public void ReqRogueLikeBuy(uint id, OnNetMsgCallback callback)
	{
	}

	public void ReqRogueChallengeAgain(OnNetMsgCallback callback = null)
	{
	}

	public void ReqRogueLikeRoomRestart(OnNetMsgCallback callback = null)
	{
	}

	public void ReqRogueQuit(OnNetMsgCallback callback = null)
	{
	}

	public void ReqRogueBoxGet(uint chestId, OnNetMsgCallback callback = null)
	{
	}

	public void ReqRogueRefreshSelection(uint type, uint npcId = 0u, uint npcGuid = 0u)
	{
	}

	public void ReqRogueDungeonPause(OnNetMsgCallback callback = null)
	{
	}

	public void ReqCreateRogue(uint levelID, LuaTable format, OnNetMsgCallback callback)
	{
	}

	public void OneClickToClaimRogueRewards(uint type)
	{
	}

	public void OnClaimSingleReward(uint id)
	{
	}

	public void ReqTeamInfo(Action<LuaTable> callback)
	{
	}

	public void ReqSaveTeamInfo(ulong mainControl, ulong heroId_1, ulong petId_1, ulong heroId_2, ulong petId_2, ulong heroId_3, ulong petId_3)
	{
	}

	public void ReqActiveRogueSkill(int skillId)
	{
	}

	public void ReqResetRogueSkill()
	{
	}

	public void ReqResetRogueDungeonResume(uint mode, OnNetMsgCallback callback = null)
	{
	}
}
