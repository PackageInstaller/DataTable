using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Azur.Gameplay.World.Service;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.EasyRPC;

public class EasyRpc
{
	private static Dictionary<EasyRpcFunc, Action<VarList>> m_RpcFuncMap = new Dictionary<EasyRpcFunc, Action<VarList>>();

	private static Dictionary<EasyRpcFunc, Type[]> m_FuncParamsType = new Dictionary<EasyRpcFunc, Type[]>();

	[EasyRpcFunc(EasyRpcFunc.PrintTest, new Type[]
	{
		typeof(float),
		typeof(double),
		typeof(int),
		typeof(bool)
	}, "PrintTest")]
	private static void PrintTest(ClientStub stub, VarList args)
	{
		float arg = args.GetFloat(0);
		double arg2 = args.GetDouble(1);
		int arg3 = args.GetInt(2);
		bool arg4 = args.GetBool(3);
		MJLog.LogError("EasyRPC PrintTest  {0} {1} {2} {3}", arg, arg2, arg3, arg4);
		if (stub.GetOwner() is MonsterEntity monsterEntity)
		{
			MJLog.LogError("EasyRPC 我是一个monster  {0}", monsterEntity.data.transform.name);
		}
		else if (stub.GetOwner() is AzurUnit arg5)
		{
			MJLog.LogError("EasyRPC 我是一个AzurUnit  {0}", arg5);
		}
	}

	[EasyRpcFunc(EasyRpcFunc.EntityTest, new Type[] { }, "EntityTest")]
	private static void EntityTest(ClientStub stub, VarList args)
	{
		if (stub.GetOwner() is MonsterEntity monsterEntity)
		{
			MJLog.LogError("EasyRPC EntityTest  {0}", monsterEntity.data.transform.name);
		}
	}

	public static void MainCall(EasyRpcFunc p, VarList param, ulong uuid)
	{
		if (m_RpcFuncMap.TryGetValue(p, out var _) && m_FuncParamsType.TryGetValue(p, out var value2))
		{
			m_RpcFuncMap.get_Item(p)(param);
			for (int i = 0; i < value2.Length; i++)
			{
				WorldConst.EWorldSyncCommonInfoKey key = (WorldConst.EWorldSyncCommonInfoKey)(101 + i);
				if (value2[i] == typeof(float))
				{
					AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(uuid, key, param.GetFloat(i));
				}
				else if (value2[i] == typeof(double))
				{
					AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(uuid, key, (float)param.GetDouble(i));
				}
				else if (value2[i] == typeof(int))
				{
					AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(uuid, key, param.GetInt(i));
				}
				else if (value2[i] == typeof(bool))
				{
					AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(uuid, key, param.GetBool(i));
				}
			}
			AzurWorld.service.entity.WorldCommonInfo.SendWorldCommonInfo(uuid, WorldConst.EWorldSyncCommonInfoKey.EasyRpcFunc, (int)p);
		}
		else
		{
			MJLog.LogError("尝试呼叫一个不存在的EasyRpc方法{0}, 客户端代码版本{1}", p, 1);
		}
	}

	public static void RemoteCall(EasyRpcFunc p, ulong uuid)
	{
		if (m_RpcFuncMap.TryGetValue(p, out var _) && m_FuncParamsType.TryGetValue(p, out var value2))
		{
			VarList varList = VarList.Get();
			for (int i = 0; i < value2.Length; i++)
			{
				WorldConst.EWorldSyncCommonInfoKey key = (WorldConst.EWorldSyncCommonInfoKey)(101 + i);
				SyncWorldCommonInfoBlock syncInfo = AzurWorld.service.entity.WorldCommonInfo.GetSyncInfo(uuid, key);
				if (syncInfo == null)
				{
					MJLog.LogError("EasyRpc参数未同步{0}, 客户端代码版本{1}", p, 1);
					return;
				}
				if (value2[i] == typeof(float))
				{
					varList.AddFloat(syncInfo.FloatValue);
				}
				else if (value2[i] == typeof(double))
				{
					varList.AddDouble(syncInfo.FloatValue);
				}
				else if (value2[i] == typeof(int))
				{
					varList.AddInt(syncInfo.IntValue);
				}
				else if (value2[i] == typeof(bool))
				{
					varList.AddBool(syncInfo.BoolValue);
				}
			}
			m_RpcFuncMap.get_Item(p)(varList);
		}
		else
		{
			MJLog.LogError("尝试呼叫一个不存在的EasyRpc方法{0}, 客户端代码版本{1}", p, 1);
		}
	}

	public static void RegisterFunc(EasyRpcFunc pointer, Action<VarList> func, Type[] argsType)
	{
		m_RpcFuncMap.set_Item(pointer, func);
		m_FuncParamsType.set_Item(pointer, argsType);
	}
}
