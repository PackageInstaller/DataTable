using System;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.World;
using UnityEngine;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayWorldCameraCaptureUtilWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CameraCaptureUtil);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 14, 0, 0);
		Utils.RegisterFunc(L, -4, "CaptureFrameToRT", _m_CaptureFrameToRT_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureFrameToRTAsync", _m_CaptureFrameToRTAsync_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureFrameToTexture2D", _m_CaptureFrameToTexture2D_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureFrameToTexture2DWithBilit", _m_CaptureFrameToTexture2DWithBilit_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureFrameToTexture2D2", _m_CaptureFrameToTexture2D2_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureToRT", _m_CaptureToRT_xlua_st_);
		Utils.RegisterFunc(L, -4, "HorizontalFlipTexture", _m_HorizontalFlipTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "ScaleTexture", _m_ScaleTexture_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddWatermark", _m_AddWatermark_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTextureFromRT", _m_GetTextureFromRT_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetRTFromRT", _m_GetRTFromRT_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAlphaOne", _m_SetAlphaOne_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureSetRT", _m_CaptureSetRT_xlua_st_);
		Utils.RegisterFunc(L, -4, "CropTextureToRatio", _m_CropTextureToRatio_xlua_st_);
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
				CameraCaptureUtil o = new CameraCaptureUtil();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraCaptureUtil constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureFrameToRT_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			RenderTexture renderTexture = (RenderTexture)objectTranslator.GetObject(L, 2, typeof(RenderTexture));
			CameraCaptureUtil.CaptureFrameToRT(camera, renderTexture);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureFrameToRTAsync_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			RenderTexture renderTexture = (RenderTexture)objectTranslator.GetObject(L, 2, typeof(RenderTexture));
			UnityAction onCaptured = objectTranslator.GetDelegate<UnityAction>(L, 3);
			CameraCaptureUtil.CaptureFrameToRTAsync(camera, renderTexture, onCaptured);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureFrameToTexture2D_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			Texture2D texture = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
			objectTranslator.Get(L, 3, out Rect v);
			CameraCaptureUtil.CaptureFrameToTexture2D(camera, texture, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureFrameToTexture2DWithBilit_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			Texture2D texture = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
			objectTranslator.Get(L, 3, out Rect v);
			CameraCaptureUtil.CaptureFrameToTexture2DWithBilit(camera, texture, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureFrameToTexture2D2_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			Texture2D texture = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
			objectTranslator.Get(L, 3, out Rect v);
			CameraCaptureUtil.CaptureFrameToTexture2D2(camera, texture, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureToRT_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
			RenderTexture render_texture = (RenderTexture)objectTranslator.GetObject(L, 2, typeof(RenderTexture));
			CameraCaptureUtil.CaptureToRT(camera, render_texture);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HorizontalFlipTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D o = CameraCaptureUtil.HorizontalFlipTexture((Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScaleTexture_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D source = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
			float targetWidth = (float)LuaRef.lua_tonumber(L, 2);
			float targetHeight = (float)LuaRef.lua_tonumber(L, 3);
			Texture2D o = CameraCaptureUtil.ScaleTexture(source, targetWidth, targetHeight);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddWatermark_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Texture2D>(L, 1) && objectTranslator.Assignable<Texture2D>(L, 2) && objectTranslator.Assignable<Vector2Int>(L, 3))
			{
				Texture2D background = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
				Texture2D watermark = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
				objectTranslator.Get(L, 3, out Vector2Int v);
				Texture2D o = CameraCaptureUtil.AddWatermark(background, watermark, v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Texture2D>(L, 1) && objectTranslator.Assignable<Texture2D>(L, 2))
			{
				Texture2D background2 = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
				Texture2D watermark2 = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
				Texture2D o2 = CameraCaptureUtil.AddWatermark(background2, watermark2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraCaptureUtil.AddWatermark!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTextureFromRT_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<RenderTexture>(L, 1) && objectTranslator.Assignable<Rect>(L, 2))
			{
				RenderTexture rt = (RenderTexture)objectTranslator.GetObject(L, 1, typeof(RenderTexture));
				objectTranslator.Get(L, 2, out Rect v);
				Texture2D textureFromRT = CameraCaptureUtil.GetTextureFromRT(rt, v);
				objectTranslator.Push(L, textureFromRT);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<RenderTexture>(L, 1))
			{
				Texture2D textureFromRT2 = CameraCaptureUtil.GetTextureFromRT((RenderTexture)objectTranslator.GetObject(L, 1, typeof(RenderTexture)));
				objectTranslator.Push(L, textureFromRT2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraCaptureUtil.GetTextureFromRT!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRTFromRT_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RenderTexture rTFromRT = CameraCaptureUtil.GetRTFromRT((RenderTexture)objectTranslator.GetObject(L, 1, typeof(RenderTexture)));
			objectTranslator.Push(L, rTFromRT);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAlphaOne_xlua_st_(IntPtr L)
	{
		try
		{
			CameraCaptureUtil.SetAlphaOne((Texture2D)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Texture2D)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureSetRT_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Camera>(L, 1) && objectTranslator.Assignable<Rect>(L, 2) && objectTranslator.Assignable<Action<RenderTexture>>(L, 3))
			{
				Camera camera = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
				objectTranslator.Get(L, 2, out Rect v);
				UniTask uniTask = CameraCaptureUtil.CaptureSetRT(onComplete: objectTranslator.GetDelegate<Action<RenderTexture>>(L, 3), _camera: camera, _rect: v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Camera>(L, 1) && objectTranslator.Assignable<Rect>(L, 2))
			{
				Camera camera2 = (Camera)objectTranslator.GetObject(L, 1, typeof(Camera));
				objectTranslator.Get(L, 2, out Rect v2);
				UniTask uniTask2 = CameraCaptureUtil.CaptureSetRT(camera2, v2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.World.CameraCaptureUtil.CaptureSetRT!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CropTextureToRatio_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Texture2D source = (Texture2D)objectTranslator.GetObject(L, 1, typeof(Texture2D));
			float targetWidthRatio = (float)LuaRef.lua_tonumber(L, 2);
			float targetHeightRatio = (float)LuaRef.lua_tonumber(L, 3);
			Texture2D o = CameraCaptureUtil.CropTextureToRatio(source, targetWidthRatio, targetHeightRatio);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
