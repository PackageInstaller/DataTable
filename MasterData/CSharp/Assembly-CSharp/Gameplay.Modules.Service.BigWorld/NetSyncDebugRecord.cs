using System.Collections.Generic;
using System.Text;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;

namespace Gameplay.Modules.Service.BigWorld;

public class NetSyncDebugRecord
{
	public static bool OpenNetSyncDebug = false;

	public static int AttributeMsgCount { get; private set; }

	public static int FsmMsgCount { get; private set; }

	public static float LastAttributeMsgTime { get; private set; } = -1f;

	public static float LastFsmMsgTime { get; private set; } = -1f;

	public static ulong LastAttributeMsgUuid { get; private set; }

	public static ulong LastFsmMsgUuid { get; private set; }

	public static void ClearStats()
	{
		AttributeMsgCount = 0;
		FsmMsgCount = 0;
		LastAttributeMsgTime = -1f;
		LastFsmMsgTime = -1f;
		LastAttributeMsgUuid = 0uL;
		LastFsmMsgUuid = 0uL;
	}

	private static void DebugNetSync(string tag, ulong uuid, string netDataInfo)
	{
		if (OpenNetSyncDebug)
		{
			_ = (EntityManager.GetAliveEntityByUUIDFast(uuid)?.GetEntity<AliveEntity>())?.data.entityId;
		}
	}

	public static void DebugNetSync(string tag, ulong uuid, List<AttributeEntry> entryInfos)
	{
		if (!OpenNetSyncDebug)
		{
			return;
		}
		AttributeMsgCount++;
		LastAttributeMsgTime = Time.time;
		LastAttributeMsgUuid = uuid;
		StringBuilder stringBuilder = new StringBuilder();
		if (entryInfos != null)
		{
			for (int i = 0; i < entryInfos.Count; i++)
			{
				AppendAttributeEntry(stringBuilder, entryInfos.get_Item(i));
			}
		}
		DebugNetSync(tag, uuid, stringBuilder.ToString());
	}

	public static void DebugNetSync(Fsm fsm, string tag, ulong uuid, int paramNameIndex, int value)
	{
		if (!OpenNetSyncDebug)
		{
			return;
		}
		string arg = null;
		foreach (KeyValuePair<string, int> item in fsm.globalData.parameterIndexDic)
		{
			if (item.Value == paramNameIndex)
			{
				arg = item.Key;
				break;
			}
		}
		DebugNetSync(tag, uuid, $"paramName:{arg} value:{value}");
	}

	public static void DebugNetSync(Fsm fsm, string tag, ulong uuid, int paramNameIndex)
	{
		if (!OpenNetSyncDebug)
		{
			return;
		}
		string text = null;
		foreach (KeyValuePair<string, int> item in fsm.globalData.parameterIndexDic)
		{
			if (item.Value == paramNameIndex)
			{
				text = item.Key;
				break;
			}
		}
		DebugNetSync(tag, uuid, "paramName:" + text + " triggerValue");
	}

	public static void DebugNetSync(Fsm fsm, string tag, ulong uuid, int paramNameIndex, float value)
	{
		if (!OpenNetSyncDebug)
		{
			return;
		}
		string arg = null;
		foreach (KeyValuePair<string, int> item in fsm.globalData.parameterIndexDic)
		{
			if (item.Value == paramNameIndex)
			{
				arg = item.Key;
				break;
			}
		}
		DebugNetSync(tag, uuid, $"paramName:{arg} value:{value}");
	}

	public static void DebugNetSync(Fsm fsm, string tag, ulong uuid, int paramNameIndex, bool value)
	{
		if (!OpenNetSyncDebug)
		{
			return;
		}
		string arg = null;
		foreach (KeyValuePair<string, int> item in fsm.globalData.parameterIndexDic)
		{
			if (item.Value == paramNameIndex)
			{
				arg = item.Key;
				break;
			}
		}
		DebugNetSync(tag, uuid, $"paramName:{arg} value:{value}");
	}

	public static void DebugNetSync(string tag, ulong uuid, int attrKey, int value)
	{
		if (OpenNetSyncDebug)
		{
			DebugNetSync(tag, uuid, $"attr:{(EAttributeType)attrKey} value:{value}");
		}
	}

	public static void DebugNetSync(string tag, ulong uuid, int attrKey, float value)
	{
		if (OpenNetSyncDebug)
		{
			DebugNetSync(tag, uuid, $"attr:{(EAttributeType)attrKey} value:{value}");
		}
	}

	public static void DebugNetSync(string tag, ulong uuid, int attrKey, long value)
	{
		if (OpenNetSyncDebug)
		{
			DebugNetSync(tag, uuid, $"attr:{(EAttributeType)attrKey} value:{value}");
		}
	}

	public static void DebugNetSync(string tag, ulong uuid, int attrKey, string value)
	{
		if (OpenNetSyncDebug)
		{
			DebugNetSync(tag, uuid, $"attr:{(EAttributeType)attrKey} value:{value}");
		}
	}

	public static void DebugNetSync(string tag, ulong uuid, int attrKey, bool value)
	{
		if (OpenNetSyncDebug)
		{
			DebugNetSync(tag, uuid, $"attr:{(EAttributeType)attrKey} value:{value}");
		}
	}

	public static void DebugNetSync(string tag, ulong uuid, EFsmStateType curStateType, EFsmStateType targetStateType)
	{
		if (OpenNetSyncDebug)
		{
			AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUIDFast(uuid)?.GetEntity<AliveEntity>();
			int num = aliveEntity?.data.entityId ?? (-1);
			long num2 = ((aliveEntity != null) ? DataUtil.GetUuid2PlayerId(uuid) : 0);
			DebugNetSync(tag, uuid, $"playerId:{num2} uid:{num} curState:{curStateType} targetState:{targetStateType}");
		}
	}

	public static void DebugNetSync(string tag, CSFsmInfo fsmInfo)
	{
		if (!OpenNetSyncDebug || fsmInfo == null)
		{
			return;
		}
		FsmMsgCount++;
		LastFsmMsgTime = Time.time;
		if (fsmInfo.changes.Count > 0)
		{
			LastFsmMsgUuid = fsmInfo.changes.get_Item(0).targetId;
		}
		for (int i = 0; i < fsmInfo.changes.Count; i++)
		{
			FsmChange fsmChange = fsmInfo.changes.get_Item(i);
			StringBuilder stringBuilder = new StringBuilder();
			List<FsmParamChange> paramChanges = fsmChange.paramChanges;
			for (int j = 0; j < paramChanges.Count; j++)
			{
				AppendFsmParamChange(stringBuilder, paramChanges.get_Item(j));
			}
			if (fsmChange.stateChanges != null)
			{
				AppendFsmStateChange(stringBuilder, fsmChange.stateChanges);
			}
			DebugNetSync(tag, fsmChange.targetId, stringBuilder.ToString());
		}
	}

	private static void AppendAttributeEntry(StringBuilder sb, AttributeEntry entry)
	{
		sb.Append("[attr key:").Append(entry.key).Append('(')
			.Append((EAttributeType)entry.key)
			.Append(')');
		if (entry.ShouldSerializeI32Value())
		{
			sb.Append(" i32:").Append(entry.i32Value);
		}
		if (entry.ShouldSerializeI64Value())
		{
			sb.Append(" i64:").Append(entry.i64Value);
		}
		if (entry.ShouldSerializeF32Value())
		{
			sb.Append(" f32:").Append(entry.f32Value);
		}
		if (entry.ShouldSerializeStrValue())
		{
			sb.Append(" str:").Append(entry.strValue);
		}
		if (entry.ShouldSerializeBoolValue())
		{
			sb.Append(" bool:").Append(entry.boolValue);
		}
		sb.Append(']');
	}

	private static void AppendFsmParamChange(StringBuilder sb, FsmParamChange paramChange)
	{
		sb.Append("[fsmParam name:").Append(paramChange.paramName).Append(" nameIndex:")
			.Append(paramChange.paramNameIndex)
			.Append(" type:")
			.Append(paramChange.paramType)
			.Append('(')
			.Append((EAnimatorControllerParameterType)paramChange.paramType)
			.Append(')')
			.Append(" int:")
			.Append(paramChange.intValue)
			.Append(" float:")
			.Append(paramChange.floatValue)
			.Append(" bool:")
			.Append(paramChange.boolValue)
			.Append(" elementId:")
			.Append(paramChange.elementUniqueId)
			.Append(']');
	}

	private static void AppendFsmStateChange(StringBuilder sb, FsmStateChange stateChange)
	{
		sb.Append("[fsmState source:").Append(stateChange.sourceStateType).Append('(')
			.Append((EFsmStateType)stateChange.sourceStateType)
			.Append(')')
			.Append(" target:")
			.Append(stateChange.targetStateType)
			.Append('(')
			.Append((EFsmStateType)stateChange.targetStateType)
			.Append(')')
			.Append(" elementId:")
			.Append(stateChange.elementUniqueId)
			.Append(']');
	}
}
