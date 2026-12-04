using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_FunctionOn : UIBaseData
{
	public int functionTypeId;

	public Action onFormUIClose;

	public static UD_FunctionOn Create(int functionTypeId, Action onFormUIClose)
	{
		UD_FunctionOn uD_FunctionOn = ClassPool<UD_FunctionOn>.Get();
		uD_FunctionOn.functionTypeId = functionTypeId;
		uD_FunctionOn.onFormUIClose = onFormUIClose;
		return uD_FunctionOn;
	}

	public override void OnPoolReset()
	{
		functionTypeId = 0;
		onFormUIClose = null;
	}
}
