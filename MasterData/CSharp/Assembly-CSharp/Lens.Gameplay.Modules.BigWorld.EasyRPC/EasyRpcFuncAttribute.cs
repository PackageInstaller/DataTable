using System;
using System.Reflection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld.EasyRPC;

[AttributeUsage(AttributeTargets.Method)]
public class EasyRpcFuncAttribute : Attribute
{
	public EasyRpcFuncAttribute(EasyRpcFunc pFunc, Type[] argsType, string functionName)
	{
		MethodInfo methodInfo = typeof(EasyRpc).GetMethodInfo(functionName);
		if (methodInfo == null)
		{
			MJLog.LogError("RPC函数参数属性命名传错了");
			return;
		}
		foreach (Type type in argsType)
		{
			if (type != typeof(int) && type != typeof(float) && type != typeof(double) && type != typeof(bool))
			{
				MJLog.LogError("RPC函数参数不支持  {0}", functionName);
				return;
			}
		}
		Action<VarList> func = methodInfo.CreateDelegate(typeof(Action<VarList>)) as Action<VarList>;
		EasyRpc.RegisterFunc(pFunc, func, argsType);
	}
}
