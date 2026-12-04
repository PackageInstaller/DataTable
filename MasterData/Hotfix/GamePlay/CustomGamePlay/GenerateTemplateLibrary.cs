using System;
using System.Collections.Generic;

namespace CustomGamePlay;

public class GenerateTemplateLibrary
{
	private readonly Dictionary<Type, Func<object>> delayWrap = new Dictionary<Type, Func<object>>();

	private static Template_Gen_Initer_Register__ s_gen_reg_dumb_obj = new Template_Gen_Initer_Register__();

	public void DelayWrapLoader(Type type, Func<object> loader)
	{
		delayWrap[type] = loader;
	}

	public bool TryDelayWrapLoader(Type type, out object compotent)
	{
		compotent = null;
		if (delayWrap.TryGetValue(type, out Func<object> value))
		{
			compotent = value();
			return true;
		}
		return false;
	}

	public void CleanUp()
	{
		delayWrap.Clear();
	}
}
