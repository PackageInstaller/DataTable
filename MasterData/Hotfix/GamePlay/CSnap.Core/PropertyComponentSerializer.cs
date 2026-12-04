#define LOG_PUBLISH
using System.Collections.Generic;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Core;

public class PropertyComponentSerializer : ComponentSerializer<PropertyComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 48;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		Dictionary<EPropertyEnum, float> dictBuffer = TempCacheBuffer<EPropertyEnum, float>.GetDictBuffer();
		Dictionary<EPropertyEnum, float> dictBuffer2 = TempCacheBuffer<EPropertyEnum, float>.GetDictBuffer();
		lhs.ReadValueDict(dictBuffer);
		rhs.ReadValueDict(dictBuffer2);
		flag = flag && dictBuffer.BitwiseEquals(dictBuffer2);
		TempCacheBuffer<EPropertyEnum, float>.ReleaseDictBuffer(dictBuffer);
		TempCacheBuffer<EPropertyEnum, float>.ReleaseDictBuffer(dictBuffer2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, dictBuffer, dictBuffer2);
			return flag;
		}
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PropertyComponent propertyComponent = ComponentSerializer<PropertyComponent>.Cast(lhs);
		PropertyComponent propertyComponent2 = ComponentSerializer<PropertyComponent>.Cast(rhs);
		if (propertyComponent == null || propertyComponent2 == null)
		{
			return false;
		}
		bool flag = true && propertyComponent.PropertyDictionary.BitwiseEquals(propertyComponent2.PropertyDictionary);
		if (!flag)
		{
			return flag;
		}
		return flag && propertyComponent.OwnerId.Equals(propertyComponent2.OwnerId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PropertyComponent propertyComponent = ComponentSerializer<PropertyComponent>.Cast(from);
		PropertyComponent propertyComponent2 = ComponentSerializer<PropertyComponent>.Cast(to);
		if (propertyComponent == null || propertyComponent2 == null)
		{
			return;
		}
		propertyComponent2.PropertyDictionary.Clear();
		foreach (KeyValuePair<EPropertyEnum, float> item in propertyComponent.PropertyDictionary)
		{
			propertyComponent2.PropertyDictionary.Add(item.Key, item.Value);
		}
		propertyComponent2.OwnerId = propertyComponent.OwnerId;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PropertyComponent propertyComponent = ComponentSerializer<PropertyComponent>.Cast(component);
		if (propertyComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddValueDict(propertyComponent.PropertyDictionary);
			stream.AddUInt(propertyComponent.OwnerId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PropertyComponent propertyComponent = ComponentSerializer<PropertyComponent>.Cast(component);
		if (propertyComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			stream.ReadValueDict(propertyComponent.PropertyDictionary);
		}
		else
		{
			stream.ReadValueDict(propertyComponent.PropertyDictionary);
		}
		uint num = stream.ReadUInt();
		if (num != propertyComponent.OwnerId)
		{
			propertyComponent.OwnerId = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag2;
	}
}
