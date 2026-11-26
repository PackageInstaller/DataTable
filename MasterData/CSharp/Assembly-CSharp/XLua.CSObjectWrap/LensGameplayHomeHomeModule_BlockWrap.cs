using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_BlockWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Block);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 29, 3, 1);
		Utils.RegisterFunc(L, -3, "GetHomeBlock", _m_GetHomeBlock);
		Utils.RegisterFunc(L, -3, "GetHomeBlockByBlockGroup", _m_GetHomeBlockByBlockGroup);
		Utils.RegisterFunc(L, -3, "GetHomeBlockByBlockId", _m_GetHomeBlockByBlockId);
		Utils.RegisterFunc(L, -3, "GetAllBlocks", _m_GetAllBlocks);
		Utils.RegisterFunc(L, -3, "GetCachedTDHomeBlock", _m_GetCachedTDHomeBlock);
		Utils.RegisterFunc(L, -3, "GetInteractBlockIdAndGridIdWithPlayerByOffset", _m_GetInteractBlockIdAndGridIdWithPlayerByOffset);
		Utils.RegisterFunc(L, -3, "OnIsUnLockByBlockId", _m_OnIsUnLockByBlockId);
		Utils.RegisterFunc(L, -3, "GetHomeBuild", _m_GetHomeBuild);
		Utils.RegisterFunc(L, -3, "GetRestBlock", _m_GetRestBlock);
		Utils.RegisterFunc(L, -3, "GetRestBlockById", _m_GetRestBlockById);
		Utils.RegisterFunc(L, -3, "LookAtBuild", _m_LookAtBuild);
		Utils.RegisterFunc(L, -3, "LookAtBuilding", _m_LookAtBuilding);
		Utils.RegisterFunc(L, -3, "ExitLookAtBuilding", _m_ExitLookAtBuilding);
		Utils.RegisterFunc(L, -3, "LookAtBlock", _m_LookAtBlock);
		Utils.RegisterFunc(L, -3, "SetEditBuild", _m_SetEditBuild);
		Utils.RegisterFunc(L, -3, "InitDefaultEditBuild", _m_InitDefaultEditBuild);
		Utils.RegisterFunc(L, -3, "GetDefaultEditBuild", _m_GetDefaultEditBuild);
		Utils.RegisterFunc(L, -3, "OnSetDefaultEditBuild", _m_OnSetDefaultEditBuild);
		Utils.RegisterFunc(L, -3, "ClearEditBuild", _m_ClearEditBuild);
		Utils.RegisterFunc(L, -3, "OnGetBlockLayer", _m_OnGetBlockLayer);
		Utils.RegisterFunc(L, -3, "OnGetBlockLayerList", _m_OnGetBlockLayerList);
		Utils.RegisterFunc(L, -3, "OnGetBlockByType", _m_OnGetBlockByType);
		Utils.RegisterFunc(L, -3, "OnCheckGridIdInBlockArea", _m_OnCheckGridIdInBlockArea);
		Utils.RegisterFunc(L, -3, "OnIsEditorState", _m_OnIsEditorState);
		Utils.RegisterFunc(L, -3, "OnIsRanchBlockWithPlay", _m_OnIsRanchBlockWithPlay);
		Utils.RegisterFunc(L, -3, "OnIsIdleBlockWithPlay", _m_OnIsIdleBlockWithPlay);
		Utils.RegisterFunc(L, -3, "OnIsBuildBlockWithPlay", _m_OnIsBuildBlockWithPlay);
		Utils.RegisterFunc(L, -3, "OnGetPlayBackPosition", _m_OnGetPlayBackPosition);
		Utils.RegisterFunc(L, -3, "OnGetIdleBuildAreaPos", _m_OnGetIdleBuildAreaPos);
		Utils.RegisterFunc(L, -2, "currEditBuild", _g_get_currEditBuild);
		Utils.RegisterFunc(L, -2, "DefaultEditBuild", _g_get_DefaultEditBuild);
		Utils.RegisterFunc(L, -2, "BlockEditor", _g_get_BlockEditor);
		Utils.RegisterFunc(L, -1, "BlockEditor", _s_set_BlockEditor);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				HomeModule_Block o = new HomeModule_Block();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Block constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			BaseHomeBlock homeBlock = homeModule_Block.GetHomeBlock(blockId);
			objectTranslator.Push(L, homeBlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBlockByBlockGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint blockGroupId = LuaRef.xlua_touint(L, 2);
			List<BaseHomeBlock> blockList = (List<BaseHomeBlock>)objectTranslator.GetObject(L, 3, typeof(List<BaseHomeBlock>));
			List<BaseHomeBlock> homeBlockByBlockGroup = homeModule_Block.GetHomeBlockByBlockGroup(blockGroupId, ref blockList);
			objectTranslator.Push(L, homeBlockByBlockGroup);
			objectTranslator.Push(L, blockList);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBlockByBlockId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			List<BaseHomeBlock> blockList = (List<BaseHomeBlock>)objectTranslator.GetObject(L, 3, typeof(List<BaseHomeBlock>));
			List<BaseHomeBlock> homeBlockByBlockId = homeModule_Block.GetHomeBlockByBlockId(blockId, ref blockList);
			objectTranslator.Push(L, homeBlockByBlockId);
			objectTranslator.Push(L, blockList);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBlocks(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<BaseHomeBlock> allBlocks = ((HomeModule_Block)objectTranslator.FastGetCSObj(L, 1)).GetAllBlocks();
			objectTranslator.Push(L, allBlocks);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCachedTDHomeBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			TDHomeBlock cachedTDHomeBlock = homeModule_Block.GetCachedTDHomeBlock(blockId);
			objectTranslator.Push(L, cachedTDHomeBlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInteractBlockIdAndGridIdWithPlayerByOffset(IntPtr L)
	{
		try
		{
			HomeModule_Block homeModule_Block = (HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float offset = (float)LuaRef.lua_tonumber(L, 2);
				bool needUnLock = LuaRef.lua_toboolean(L, 3);
				homeModule_Block.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var gridId, offset, needUnLock);
				LuaRef.xlua_pushuint(L, blockId);
				LuaRef.xlua_pushuint(L, gridId);
				return 2;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				float offset2 = (float)LuaRef.lua_tonumber(L, 2);
				homeModule_Block.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId2, out var gridId2, offset2);
				LuaRef.xlua_pushuint(L, blockId2);
				LuaRef.xlua_pushuint(L, gridId2);
				return 2;
			}
			if (num == 1)
			{
				homeModule_Block.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId3, out var gridId3);
				LuaRef.xlua_pushuint(L, blockId3);
				LuaRef.xlua_pushuint(L, gridId3);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Block.GetInteractBlockIdAndGridIdWithPlayerByOffset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsUnLockByBlockId(IntPtr L)
	{
		try
		{
			HomeModule_Block homeModule_Block = (HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			bool value = homeModule_Block.OnIsUnLockByBlockId(blockId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomeBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			BaseHomeBuild homeBuild = homeModule_Block.GetHomeBuild(guid);
			objectTranslator.Push(L, homeBuild);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRestBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeRestBlock restBlock = ((HomeModule_Block)objectTranslator.FastGetCSObj(L, 1)).GetRestBlock();
			objectTranslator.Push(L, restBlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRestBlockById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			HomeRestBlock restBlockById = homeModule_Block.GetRestBlockById(configId);
			objectTranslator.Push(L, restBlockById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAtBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			homeModule_Block.LookAtBuild(guid, out var dis, out var focusTrans, out var centerTrans, out var mainUIFocusTrans);
			LuaRef.lua_pushnumber(L, dis);
			objectTranslator.Push(L, focusTrans);
			objectTranslator.Push(L, centerTrans);
			objectTranslator.Push(L, mainUIFocusTrans);
			return 4;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAtBuilding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint guid = LuaRef.xlua_touint(L, 2);
			homeModule_Block.LookAtBuilding(guid, out var dis, out var focusTrans, out var centerTrans, out var mainUIFocusTrans);
			LuaRef.lua_pushnumber(L, dis);
			objectTranslator.Push(L, focusTrans);
			objectTranslator.Push(L, centerTrans);
			objectTranslator.Push(L, mainUIFocusTrans);
			return 4;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitLookAtBuilding(IntPtr L)
	{
		try
		{
			((HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitLookAtBuilding();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LookAtBlock(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint blockId = LuaRef.xlua_touint(L, 2);
			homeModule_Block.LookAtBlock(blockId, out var dis, out var focusTrans);
			LuaRef.lua_pushnumber(L, dis);
			objectTranslator.Push(L, focusTrans);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEditBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			BaseHomeBuild editBuild = (BaseHomeBuild)objectTranslator.GetObject(L, 2, typeof(BaseHomeBuild));
			homeModule_Block.SetEditBuild(editBuild);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitDefaultEditBuild(IntPtr L)
	{
		try
		{
			HomeModule_Block homeModule_Block = (HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint groupType = LuaRef.xlua_touint(L, 2);
			uint blockId = LuaRef.xlua_touint(L, 3);
			homeModule_Block.InitDefaultEditBuild(groupType, blockId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultEditBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHomeBuild defaultEditBuild = ((HomeModule_Block)objectTranslator.FastGetCSObj(L, 1)).GetDefaultEditBuild();
			objectTranslator.Push(L, defaultEditBuild);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetDefaultEditBuild(IntPtr L)
	{
		try
		{
			HomeModule_Block homeModule_Block = (HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint buildId = LuaRef.xlua_touint(L, 2);
			homeModule_Block.OnSetDefaultEditBuild(buildId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearEditBuild(IntPtr L)
	{
		try
		{
			((HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEditBuild();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetBlockLayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			int blockId = LuaRef.xlua_tointeger(L, 2);
			HomeBuildBlockConfig.BlockLayer o = homeModule_Block.OnGetBlockLayer(blockId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetBlockLayerList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeBlockType v);
			List<HomeBuildBlockConfig.BlockLayer> o = homeModule_Block.OnGetBlockLayerList(v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetBlockByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			uint groupType = LuaRef.xlua_touint(L, 2);
			uint blockId = LuaRef.xlua_touint(L, 3);
			HomeBuildBlock o = homeModule_Block.OnGetBlockByType(groupType, blockId);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCheckGridIdInBlockArea(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				uint blockId = LuaRef.xlua_touint(L, 2);
				uint gridId = LuaRef.xlua_touint(L, 3);
				bool value = homeModule_Block.OnCheckGridIdInBlockArea(blockId, gridId);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
			{
				uint blockId2 = LuaRef.xlua_touint(L, 2);
				objectTranslator.Get(L, 3, out Vector2 val);
				bool value2 = homeModule_Block.OnCheckGridIdInBlockArea(blockId2, val);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Block.OnCheckGridIdInBlockArea!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsEditorState(IntPtr L)
	{
		try
		{
			bool value = ((HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnIsEditorState();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsRanchBlockWithPlay(IntPtr L)
	{
		try
		{
			HomeModule_Block homeModule_Block = (HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offset = LuaRef.xlua_tointeger(L, 2);
				bool value = homeModule_Block.OnIsRanchBlockWithPlay(offset);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = homeModule_Block.OnIsRanchBlockWithPlay();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Block.OnIsRanchBlockWithPlay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsIdleBlockWithPlay(IntPtr L)
	{
		try
		{
			HomeModule_Block homeModule_Block = (HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int offsetBuild = LuaRef.xlua_tointeger(L, 2);
				int offsetRanch = LuaRef.xlua_tointeger(L, 3);
				bool value = homeModule_Block.OnIsIdleBlockWithPlay(offsetBuild, offsetRanch);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offsetBuild2 = LuaRef.xlua_tointeger(L, 2);
				bool value2 = homeModule_Block.OnIsIdleBlockWithPlay(offsetBuild2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 1)
			{
				bool value3 = homeModule_Block.OnIsIdleBlockWithPlay();
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Block.OnIsIdleBlockWithPlay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnIsBuildBlockWithPlay(IntPtr L)
	{
		try
		{
			HomeModule_Block homeModule_Block = (HomeModule_Block)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int offsetBuild = LuaRef.xlua_tointeger(L, 2);
				bool value = homeModule_Block.OnIsBuildBlockWithPlay(offsetBuild);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = homeModule_Block.OnIsBuildBlockWithPlay();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Block.OnIsBuildBlockWithPlay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetPlayBackPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			float minDis = (float)LuaRef.lua_tonumber(L, 2);
			float maxDis = (float)LuaRef.lua_tonumber(L, 3);
			Vector2 val = homeModule_Block.OnGetPlayBackPosition(minDis, maxDis);
			objectTranslator.PushUnityEngineVector2(L, val);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetIdleBuildAreaPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HomeModule_Block)objectTranslator.FastGetCSObj(L, 1)).OnGetIdleBuildAreaPos(out var minPos, out var maxPos);
			objectTranslator.PushUnityEngineVector2(L, minPos);
			objectTranslator.PushUnityEngineVector2(L, maxPos);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currEditBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Block.currEditBuild);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DefaultEditBuild(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Block.DefaultEditBuild);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BlockEditor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Block.BlockEditor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BlockEditor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Block homeModule_Block = (HomeModule_Block)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeBlockEditor v);
			homeModule_Block.BlockEditor = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
