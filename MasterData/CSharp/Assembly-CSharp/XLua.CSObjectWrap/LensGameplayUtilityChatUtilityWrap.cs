using System;
using System.Collections.Generic;
using Lens.Gameplay.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilityChatUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ChatUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 15, 0, 0);
		Utils.RegisterFunc(L, -4, "InitChatMaxMessagesNum", _m_InitChatMaxMessagesNum_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetChatOppositeInfo", _m_GetChatOppositeInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetChatOppositeInfo", _m_SetChatOppositeInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddPrivateMessage", _m_AddPrivateMessage_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddPrivateArrayMessageWithoutSave", _m_AddPrivateArrayMessageWithoutSave_xlua_st_);
		Utils.RegisterFunc(L, -4, "SavePrivateMessagesByHand", _m_SavePrivateMessagesByHand_xlua_st_);
		Utils.RegisterFunc(L, -4, "SavePrivateMessagesLastIndex", _m_SavePrivateMessagesLastIndex_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPrivateConversationMessages", _m_GetPrivateConversationMessages_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPrivateMessageSavePath", _m_GetPrivateMessageSavePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLocalPrivateMessagePlayerId", _m_GetLocalPrivateMessagePlayerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeleteLocalMessages", _m_DeleteLocalMessages_xlua_st_);
		Utils.RegisterFunc(L, -4, "SerializeToJson", _m_SerializeToJson_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeserializeFromJson", _m_DeserializeFromJson_xlua_st_);
		Utils.RegisterFunc(L, -4, "WriteToFile", _m_WriteToFile_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Utility.ChatUtility does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitChatMaxMessagesNum_xlua_st_(IntPtr L)
	{
		try
		{
			ChatUtility.InitChatMaxMessagesNum(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetChatOppositeInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int playerUid = LuaRef.xlua_tointeger(L, 1);
			int oppositeUid = LuaRef.xlua_tointeger(L, 2);
			ChatOppositeInfo chatOppositeInfo = ChatUtility.GetChatOppositeInfo(playerUid, oppositeUid);
			objectTranslator.Push(L, chatOppositeInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetChatOppositeInfo_xlua_st_(IntPtr L)
	{
		try
		{
			int playerUid = LuaRef.xlua_tointeger(L, 1);
			int oppositeUid = LuaRef.xlua_tointeger(L, 2);
			string name = Lua.lua_tostring(L, 3);
			int lv = LuaRef.xlua_tointeger(L, 4);
			int preffix_title = LuaRef.xlua_tointeger(L, 5);
			int suffix_title = LuaRef.xlua_tointeger(L, 6);
			int profile_frame = LuaRef.xlua_tointeger(L, 7);
			string little_avatar = Lua.lua_tostring(L, 8);
			ChatUtility.SetChatOppositeInfo(playerUid, oppositeUid, name, lv, preffix_title, suffix_title, profile_frame, little_avatar);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPrivateMessage_xlua_st_(IntPtr L)
	{
		try
		{
			bool isLocalSender = LuaRef.lua_toboolean(L, 1);
			int playerUid = LuaRef.xlua_tointeger(L, 2);
			int oppositeUid = LuaRef.xlua_tointeger(L, 3);
			string content = Lua.lua_tostring(L, 4);
			int type = LuaRef.xlua_tointeger(L, 5);
			int timestamp = LuaRef.xlua_tointeger(L, 6);
			int lastIndex = LuaRef.xlua_tointeger(L, 7);
			string name = Lua.lua_tostring(L, 8);
			int lv = LuaRef.xlua_tointeger(L, 9);
			int preffix_title = LuaRef.xlua_tointeger(L, 10);
			int suffix_title = LuaRef.xlua_tointeger(L, 11);
			int profile_frame = LuaRef.xlua_tointeger(L, 12);
			string little_avatar = Lua.lua_tostring(L, 13);
			int bubbleId = LuaRef.xlua_tointeger(L, 14);
			ChatUtility.AddPrivateMessage(isLocalSender, playerUid, oppositeUid, content, type, timestamp, lastIndex, name, lv, preffix_title, suffix_title, profile_frame, little_avatar, bubbleId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPrivateArrayMessageWithoutSave_xlua_st_(IntPtr L)
	{
		try
		{
			bool isLocalSender = LuaRef.lua_toboolean(L, 1);
			int playerUid = LuaRef.xlua_tointeger(L, 2);
			int oppositeUid = LuaRef.xlua_tointeger(L, 3);
			string content = Lua.lua_tostring(L, 4);
			int type = LuaRef.xlua_tointeger(L, 5);
			int timestamp = LuaRef.xlua_tointeger(L, 6);
			int lastIndex = LuaRef.xlua_tointeger(L, 7);
			int bubbleId = LuaRef.xlua_tointeger(L, 8);
			ChatUtility.AddPrivateArrayMessageWithoutSave(isLocalSender, playerUid, oppositeUid, content, type, timestamp, lastIndex, bubbleId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SavePrivateMessagesByHand_xlua_st_(IntPtr L)
	{
		try
		{
			int playerUid = LuaRef.xlua_tointeger(L, 1);
			int oppositeUid = LuaRef.xlua_tointeger(L, 2);
			ChatUtility.SavePrivateMessagesByHand(playerUid, oppositeUid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SavePrivateMessagesLastIndex_xlua_st_(IntPtr L)
	{
		try
		{
			int playerUid = LuaRef.xlua_tointeger(L, 1);
			int oppositeUid = LuaRef.xlua_tointeger(L, 2);
			int lastIndex = LuaRef.xlua_tointeger(L, 3);
			ChatUtility.SavePrivateMessagesLastIndex(playerUid, oppositeUid, lastIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPrivateConversationMessages_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int playerUid = LuaRef.xlua_tointeger(L, 1);
			int oppositeUid = LuaRef.xlua_tointeger(L, 2);
			ChatSession privateConversationMessages = ChatUtility.GetPrivateConversationMessages(playerUid, oppositeUid);
			objectTranslator.Push(L, privateConversationMessages);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPrivateMessageSavePath_xlua_st_(IntPtr L)
	{
		try
		{
			int playerUid = LuaRef.xlua_tointeger(L, 1);
			int oppositeUid = LuaRef.xlua_tointeger(L, 2);
			string privateMessageSavePath = ChatUtility.GetPrivateMessageSavePath(playerUid, oppositeUid);
			Lua.lua_pushstring(L, privateMessageSavePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLocalPrivateMessagePlayerId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> localPrivateMessagePlayerId = ChatUtility.GetLocalPrivateMessagePlayerId(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, localPrivateMessagePlayerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeleteLocalMessages_xlua_st_(IntPtr L)
	{
		try
		{
			int playerUid = LuaRef.xlua_tointeger(L, 1);
			int oppositeUid = LuaRef.xlua_tointeger(L, 2);
			ChatUtility.DeleteLocalMessages(playerUid, oppositeUid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SerializeToJson_xlua_st_(IntPtr L)
	{
		try
		{
			string str = ChatUtility.SerializeToJson((ChatSession)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(ChatSession)));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeserializeFromJson_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ChatSession o = ChatUtility.DeserializeFromJson(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WriteToFile_xlua_st_(IntPtr L)
	{
		try
		{
			ChatSession session = (ChatSession)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(ChatSession));
			string filePath = Lua.lua_tostring(L, 2);
			ChatUtility.WriteToFile(session, filePath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
