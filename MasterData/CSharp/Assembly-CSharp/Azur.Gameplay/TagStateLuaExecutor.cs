using System;
using XLua;

namespace Azur.Gameplay;

public class TagStateLuaExecutor : TagStateExecutor<LuaTable>
{
	public TagStateLuaExecutor(TagState state, Action<LuaTable> onExecute = null, Action<EStateEndType> endExecute = null)
		: base(state, onExecute, endExecute)
	{
	}
}
