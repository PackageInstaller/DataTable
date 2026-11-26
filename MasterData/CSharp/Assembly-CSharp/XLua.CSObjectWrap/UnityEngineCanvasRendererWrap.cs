using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineCanvasRendererWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CanvasRenderer);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 10, 6);
		Utils.RegisterFunc(L, -3, "SetColor", _m_SetColor);
		Utils.RegisterFunc(L, -3, "GetColor", _m_GetColor);
		Utils.RegisterFunc(L, -3, "EnableRectClipping", _m_EnableRectClipping);
		Utils.RegisterFunc(L, -3, "DisableRectClipping", _m_DisableRectClipping);
		Utils.RegisterFunc(L, -3, "SetMaterial", _m_SetMaterial);
		Utils.RegisterFunc(L, -3, "GetMaterial", _m_GetMaterial);
		Utils.RegisterFunc(L, -3, "SetPopMaterial", _m_SetPopMaterial);
		Utils.RegisterFunc(L, -3, "GetPopMaterial", _m_GetPopMaterial);
		Utils.RegisterFunc(L, -3, "SetTexture", _m_SetTexture);
		Utils.RegisterFunc(L, -3, "SetAlphaTexture", _m_SetAlphaTexture);
		Utils.RegisterFunc(L, -3, "SetMesh", _m_SetMesh);
		Utils.RegisterFunc(L, -3, "GetMesh", _m_GetMesh);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "GetAlpha", _m_GetAlpha);
		Utils.RegisterFunc(L, -3, "SetAlpha", _m_SetAlpha);
		Utils.RegisterFunc(L, -3, "GetInheritedAlpha", _m_GetInheritedAlpha);
		Utils.RegisterFunc(L, -2, "hasPopInstruction", _g_get_hasPopInstruction);
		Utils.RegisterFunc(L, -2, "materialCount", _g_get_materialCount);
		Utils.RegisterFunc(L, -2, "popMaterialCount", _g_get_popMaterialCount);
		Utils.RegisterFunc(L, -2, "absoluteDepth", _g_get_absoluteDepth);
		Utils.RegisterFunc(L, -2, "hasMoved", _g_get_hasMoved);
		Utils.RegisterFunc(L, -2, "cullTransparentMesh", _g_get_cullTransparentMesh);
		Utils.RegisterFunc(L, -2, "hasRectClipping", _g_get_hasRectClipping);
		Utils.RegisterFunc(L, -2, "relativeDepth", _g_get_relativeDepth);
		Utils.RegisterFunc(L, -2, "cull", _g_get_cull);
		Utils.RegisterFunc(L, -2, "clippingSoftness", _g_get_clippingSoftness);
		Utils.RegisterFunc(L, -1, "hasPopInstruction", _s_set_hasPopInstruction);
		Utils.RegisterFunc(L, -1, "materialCount", _s_set_materialCount);
		Utils.RegisterFunc(L, -1, "popMaterialCount", _s_set_popMaterialCount);
		Utils.RegisterFunc(L, -1, "cullTransparentMesh", _s_set_cullTransparentMesh);
		Utils.RegisterFunc(L, -1, "cull", _s_set_cull);
		Utils.RegisterFunc(L, -1, "clippingSoftness", _s_set_clippingSoftness);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "SplitUIVertexStreams", _m_SplitUIVertexStreams_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateUIVertexStream", _m_CreateUIVertexStream_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddUIVertexStream", _m_AddUIVertexStream_xlua_st_);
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
				CanvasRenderer o = new CanvasRenderer();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.CanvasRenderer constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			canvasRenderer.SetColor(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Color color = ((CanvasRenderer)objectTranslator.FastGetCSObj(L, 1)).GetColor();
			objectTranslator.PushUnityEngineColor(L, color);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableRectClipping(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Rect v);
			canvasRenderer.EnableRectClipping(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisableRectClipping(IntPtr L)
	{
		try
		{
			((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisableRectClipping();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Material>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				Material material = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
				int index = LuaRef.xlua_tointeger(L, 3);
				canvasRenderer.SetMaterial(material, index);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Material>(L, 2) && objectTranslator.Assignable<Texture>(L, 3))
			{
				Material material2 = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
				Texture texture = (Texture)objectTranslator.GetObject(L, 3, typeof(Texture));
				canvasRenderer.SetMaterial(material2, texture);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.CanvasRenderer.SetMaterial!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				Material material2 = canvasRenderer.GetMaterial();
				objectTranslator.Push(L, material2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int index = LuaRef.xlua_tointeger(L, 2);
					Material material = canvasRenderer.GetMaterial(index);
					objectTranslator.Push(L, material);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.CanvasRenderer.GetMaterial!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPopMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			Material material = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
			int index = LuaRef.xlua_tointeger(L, 3);
			canvasRenderer.SetPopMaterial(material, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPopMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			Material popMaterial = canvasRenderer.GetPopMaterial(index);
			objectTranslator.Push(L, popMaterial);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			Texture texture = (Texture)objectTranslator.GetObject(L, 2, typeof(Texture));
			canvasRenderer.SetTexture(texture);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAlphaTexture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			Texture alphaTexture = (Texture)objectTranslator.GetObject(L, 2, typeof(Texture));
			canvasRenderer.SetAlphaTexture(alphaTexture);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMesh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			Mesh mesh = (Mesh)objectTranslator.GetObject(L, 2, typeof(Mesh));
			canvasRenderer.SetMesh(mesh);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMesh(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Mesh mesh = ((CanvasRenderer)objectTranslator.FastGetCSObj(L, 1)).GetMesh();
			objectTranslator.Push(L, mesh);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAlpha(IntPtr L)
	{
		try
		{
			float alpha = ((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAlpha();
			LuaRef.lua_pushnumber(L, alpha);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAlpha(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float alpha = (float)LuaRef.lua_tonumber(L, 2);
			canvasRenderer.SetAlpha(alpha);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInheritedAlpha(IntPtr L)
	{
		try
		{
			float inheritedAlpha = ((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetInheritedAlpha();
			LuaRef.lua_pushnumber(L, inheritedAlpha);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SplitUIVertexStreams_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 8 && objectTranslator.Assignable<List<UIVertex>>(L, 1) && objectTranslator.Assignable<List<Vector3>>(L, 2) && objectTranslator.Assignable<List<Color32>>(L, 3) && objectTranslator.Assignable<List<Vector4>>(L, 4) && objectTranslator.Assignable<List<Vector4>>(L, 5) && objectTranslator.Assignable<List<Vector3>>(L, 6) && objectTranslator.Assignable<List<Vector4>>(L, 7) && objectTranslator.Assignable<List<int>>(L, 8))
			{
				List<UIVertex> verts = (List<UIVertex>)objectTranslator.GetObject(L, 1, typeof(List<UIVertex>));
				List<Vector3> positions = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
				List<Color32> colors = (List<Color32>)objectTranslator.GetObject(L, 3, typeof(List<Color32>));
				List<Vector4> uv0S = (List<Vector4>)objectTranslator.GetObject(L, 4, typeof(List<Vector4>));
				List<Vector4> uv1S = (List<Vector4>)objectTranslator.GetObject(L, 5, typeof(List<Vector4>));
				List<Vector3> normals = (List<Vector3>)objectTranslator.GetObject(L, 6, typeof(List<Vector3>));
				List<Vector4> tangents = (List<Vector4>)objectTranslator.GetObject(L, 7, typeof(List<Vector4>));
				List<int> indices = (List<int>)objectTranslator.GetObject(L, 8, typeof(List<int>));
				CanvasRenderer.SplitUIVertexStreams(verts, positions, colors, uv0S, uv1S, normals, tangents, indices);
				return 0;
			}
			if (num == 10 && objectTranslator.Assignable<List<UIVertex>>(L, 1) && objectTranslator.Assignable<List<Vector3>>(L, 2) && objectTranslator.Assignable<List<Color32>>(L, 3) && objectTranslator.Assignable<List<Vector4>>(L, 4) && objectTranslator.Assignable<List<Vector4>>(L, 5) && objectTranslator.Assignable<List<Vector4>>(L, 6) && objectTranslator.Assignable<List<Vector4>>(L, 7) && objectTranslator.Assignable<List<Vector3>>(L, 8) && objectTranslator.Assignable<List<Vector4>>(L, 9) && objectTranslator.Assignable<List<int>>(L, 10))
			{
				List<UIVertex> verts2 = (List<UIVertex>)objectTranslator.GetObject(L, 1, typeof(List<UIVertex>));
				List<Vector3> positions2 = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
				List<Color32> colors2 = (List<Color32>)objectTranslator.GetObject(L, 3, typeof(List<Color32>));
				List<Vector4> uv0S2 = (List<Vector4>)objectTranslator.GetObject(L, 4, typeof(List<Vector4>));
				List<Vector4> uv1S2 = (List<Vector4>)objectTranslator.GetObject(L, 5, typeof(List<Vector4>));
				List<Vector4> uv2S = (List<Vector4>)objectTranslator.GetObject(L, 6, typeof(List<Vector4>));
				List<Vector4> uv3S = (List<Vector4>)objectTranslator.GetObject(L, 7, typeof(List<Vector4>));
				List<Vector3> normals2 = (List<Vector3>)objectTranslator.GetObject(L, 8, typeof(List<Vector3>));
				List<Vector4> tangents2 = (List<Vector4>)objectTranslator.GetObject(L, 9, typeof(List<Vector4>));
				List<int> indices2 = (List<int>)objectTranslator.GetObject(L, 10, typeof(List<int>));
				CanvasRenderer.SplitUIVertexStreams(verts2, positions2, colors2, uv0S2, uv1S2, uv2S, uv3S, normals2, tangents2, indices2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.CanvasRenderer.SplitUIVertexStreams!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateUIVertexStream_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 8 && objectTranslator.Assignable<List<UIVertex>>(L, 1) && objectTranslator.Assignable<List<Vector3>>(L, 2) && objectTranslator.Assignable<List<Color32>>(L, 3) && objectTranslator.Assignable<List<Vector4>>(L, 4) && objectTranslator.Assignable<List<Vector4>>(L, 5) && objectTranslator.Assignable<List<Vector3>>(L, 6) && objectTranslator.Assignable<List<Vector4>>(L, 7) && objectTranslator.Assignable<List<int>>(L, 8))
			{
				List<UIVertex> verts = (List<UIVertex>)objectTranslator.GetObject(L, 1, typeof(List<UIVertex>));
				List<Vector3> positions = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
				List<Color32> colors = (List<Color32>)objectTranslator.GetObject(L, 3, typeof(List<Color32>));
				List<Vector4> uv0S = (List<Vector4>)objectTranslator.GetObject(L, 4, typeof(List<Vector4>));
				List<Vector4> uv1S = (List<Vector4>)objectTranslator.GetObject(L, 5, typeof(List<Vector4>));
				List<Vector3> normals = (List<Vector3>)objectTranslator.GetObject(L, 6, typeof(List<Vector3>));
				List<Vector4> tangents = (List<Vector4>)objectTranslator.GetObject(L, 7, typeof(List<Vector4>));
				List<int> indices = (List<int>)objectTranslator.GetObject(L, 8, typeof(List<int>));
				CanvasRenderer.CreateUIVertexStream(verts, positions, colors, uv0S, uv1S, normals, tangents, indices);
				return 0;
			}
			if (num == 10 && objectTranslator.Assignable<List<UIVertex>>(L, 1) && objectTranslator.Assignable<List<Vector3>>(L, 2) && objectTranslator.Assignable<List<Color32>>(L, 3) && objectTranslator.Assignable<List<Vector4>>(L, 4) && objectTranslator.Assignable<List<Vector4>>(L, 5) && objectTranslator.Assignable<List<Vector4>>(L, 6) && objectTranslator.Assignable<List<Vector4>>(L, 7) && objectTranslator.Assignable<List<Vector3>>(L, 8) && objectTranslator.Assignable<List<Vector4>>(L, 9) && objectTranslator.Assignable<List<int>>(L, 10))
			{
				List<UIVertex> verts2 = (List<UIVertex>)objectTranslator.GetObject(L, 1, typeof(List<UIVertex>));
				List<Vector3> positions2 = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
				List<Color32> colors2 = (List<Color32>)objectTranslator.GetObject(L, 3, typeof(List<Color32>));
				List<Vector4> uv0S2 = (List<Vector4>)objectTranslator.GetObject(L, 4, typeof(List<Vector4>));
				List<Vector4> uv1S2 = (List<Vector4>)objectTranslator.GetObject(L, 5, typeof(List<Vector4>));
				List<Vector4> uv2S = (List<Vector4>)objectTranslator.GetObject(L, 6, typeof(List<Vector4>));
				List<Vector4> uv3S = (List<Vector4>)objectTranslator.GetObject(L, 7, typeof(List<Vector4>));
				List<Vector3> normals2 = (List<Vector3>)objectTranslator.GetObject(L, 8, typeof(List<Vector3>));
				List<Vector4> tangents2 = (List<Vector4>)objectTranslator.GetObject(L, 9, typeof(List<Vector4>));
				List<int> indices2 = (List<int>)objectTranslator.GetObject(L, 10, typeof(List<int>));
				CanvasRenderer.CreateUIVertexStream(verts2, positions2, colors2, uv0S2, uv1S2, uv2S, uv3S, normals2, tangents2, indices2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.CanvasRenderer.CreateUIVertexStream!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddUIVertexStream_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && objectTranslator.Assignable<List<UIVertex>>(L, 1) && objectTranslator.Assignable<List<Vector3>>(L, 2) && objectTranslator.Assignable<List<Color32>>(L, 3) && objectTranslator.Assignable<List<Vector4>>(L, 4) && objectTranslator.Assignable<List<Vector4>>(L, 5) && objectTranslator.Assignable<List<Vector3>>(L, 6) && objectTranslator.Assignable<List<Vector4>>(L, 7))
			{
				List<UIVertex> verts = (List<UIVertex>)objectTranslator.GetObject(L, 1, typeof(List<UIVertex>));
				List<Vector3> positions = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
				List<Color32> colors = (List<Color32>)objectTranslator.GetObject(L, 3, typeof(List<Color32>));
				List<Vector4> uv0S = (List<Vector4>)objectTranslator.GetObject(L, 4, typeof(List<Vector4>));
				List<Vector4> uv1S = (List<Vector4>)objectTranslator.GetObject(L, 5, typeof(List<Vector4>));
				List<Vector3> normals = (List<Vector3>)objectTranslator.GetObject(L, 6, typeof(List<Vector3>));
				List<Vector4> tangents = (List<Vector4>)objectTranslator.GetObject(L, 7, typeof(List<Vector4>));
				CanvasRenderer.AddUIVertexStream(verts, positions, colors, uv0S, uv1S, normals, tangents);
				return 0;
			}
			if (num == 9 && objectTranslator.Assignable<List<UIVertex>>(L, 1) && objectTranslator.Assignable<List<Vector3>>(L, 2) && objectTranslator.Assignable<List<Color32>>(L, 3) && objectTranslator.Assignable<List<Vector4>>(L, 4) && objectTranslator.Assignable<List<Vector4>>(L, 5) && objectTranslator.Assignable<List<Vector4>>(L, 6) && objectTranslator.Assignable<List<Vector4>>(L, 7) && objectTranslator.Assignable<List<Vector3>>(L, 8) && objectTranslator.Assignable<List<Vector4>>(L, 9))
			{
				List<UIVertex> verts2 = (List<UIVertex>)objectTranslator.GetObject(L, 1, typeof(List<UIVertex>));
				List<Vector3> positions2 = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
				List<Color32> colors2 = (List<Color32>)objectTranslator.GetObject(L, 3, typeof(List<Color32>));
				List<Vector4> uv0S2 = (List<Vector4>)objectTranslator.GetObject(L, 4, typeof(List<Vector4>));
				List<Vector4> uv1S2 = (List<Vector4>)objectTranslator.GetObject(L, 5, typeof(List<Vector4>));
				List<Vector4> uv2S = (List<Vector4>)objectTranslator.GetObject(L, 6, typeof(List<Vector4>));
				List<Vector4> uv3S = (List<Vector4>)objectTranslator.GetObject(L, 7, typeof(List<Vector4>));
				List<Vector3> normals2 = (List<Vector3>)objectTranslator.GetObject(L, 8, typeof(List<Vector3>));
				List<Vector4> tangents2 = (List<Vector4>)objectTranslator.GetObject(L, 9, typeof(List<Vector4>));
				CanvasRenderer.AddUIVertexStream(verts2, positions2, colors2, uv0S2, uv1S2, uv2S, uv3S, normals2, tangents2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.CanvasRenderer.AddUIVertexStream!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasPopInstruction(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, canvasRenderer.hasPopInstruction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_materialCount(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, canvasRenderer.materialCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_popMaterialCount(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, canvasRenderer.popMaterialCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_absoluteDepth(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, canvasRenderer.absoluteDepth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasMoved(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, canvasRenderer.hasMoved);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cullTransparentMesh(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, canvasRenderer.cullTransparentMesh);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasRectClipping(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, canvasRenderer.hasRectClipping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_relativeDepth(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, canvasRenderer.relativeDepth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cull(IntPtr L)
	{
		try
		{
			CanvasRenderer canvasRenderer = (CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, canvasRenderer.cull);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clippingSoftness(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, canvasRenderer.clippingSoftness);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasPopInstruction(IntPtr L)
	{
		try
		{
			((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasPopInstruction = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_materialCount(IntPtr L)
	{
		try
		{
			((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).materialCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_popMaterialCount(IntPtr L)
	{
		try
		{
			((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).popMaterialCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cullTransparentMesh(IntPtr L)
	{
		try
		{
			((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cullTransparentMesh = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cull(IntPtr L)
	{
		try
		{
			((CanvasRenderer)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cull = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clippingSoftness(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CanvasRenderer canvasRenderer = (CanvasRenderer)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			canvasRenderer.clippingSoftness = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
