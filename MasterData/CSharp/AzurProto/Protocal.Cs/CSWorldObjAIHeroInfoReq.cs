using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldObjAIHeroInfoReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__enemyPackId;

	[ProtoMember(1, Name = "enemy_pack_id")]
	public uint enemyPackId
	{
		get
		{
			return __pbn__enemyPackId.GetValueOrDefault();
		}
		set
		{
			__pbn__enemyPackId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEnemyPackId(uint enemyPackId)
	{
		if (!ProtoPoolBase.CheckDefault(enemyPackId))
		{
			this.enemyPackId = enemyPackId;
		}
	}

	public bool ShouldSerializeEnemyPackId()
	{
		return __pbn__enemyPackId.HasValue;
	}

	public void ResetEnemyPackId()
	{
		__pbn__enemyPackId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEnemyPackId();
	}
}
