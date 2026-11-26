using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonsterGrorpWallActive : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__enemyGroupId;

	[ProtoMember(1, Name = "enemy_group_id")]
	public uint enemyGroupId
	{
		get
		{
			return __pbn__enemyGroupId.GetValueOrDefault();
		}
		set
		{
			__pbn__enemyGroupId = value;
		}
	}

	[ProtoMember(2, Name = "pos")]
	public Position pos { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEnemyGroupId(uint enemyGroupId)
	{
		if (!ProtoPoolBase.CheckDefault(enemyGroupId))
		{
			this.enemyGroupId = enemyGroupId;
		}
	}

	public bool ShouldSerializeEnemyGroupId()
	{
		return __pbn__enemyGroupId.HasValue;
	}

	public void ResetEnemyGroupId()
	{
		__pbn__enemyGroupId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEnemyGroupId();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
	}
}
