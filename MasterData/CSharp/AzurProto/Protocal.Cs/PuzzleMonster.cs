using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PuzzleMonster : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__index;

	private uint? __pbn__enemyGroup;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(3, Name = "index")]
	public uint index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(4, Name = "enemy_group")]
	public uint enemyGroup
	{
		get
		{
			return __pbn__enemyGroup.GetValueOrDefault();
		}
		set
		{
			__pbn__enemyGroup = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetIndex(uint index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public void SetEnemyGroup(uint enemyGroup)
	{
		if (!ProtoPoolBase.CheckDefault(enemyGroup))
		{
			this.enemyGroup = enemyGroup;
		}
	}

	public bool ShouldSerializeEnemyGroup()
	{
		return __pbn__enemyGroup.HasValue;
	}

	public void ResetEnemyGroup()
	{
		__pbn__enemyGroup = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetIndex();
		ResetEnemyGroup();
	}
}
