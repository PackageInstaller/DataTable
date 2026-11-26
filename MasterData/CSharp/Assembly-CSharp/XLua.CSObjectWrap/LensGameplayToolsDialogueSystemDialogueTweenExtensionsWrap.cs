using System;
using Lens.Gameplay.Tools.DialogueSystem;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsDialogueSystemDialogueTweenExtensionsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DialogueTweenExtensions);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Tools.DialogueSystem.DialogueTweenExtensions does not have a constructor!");
	}
}
