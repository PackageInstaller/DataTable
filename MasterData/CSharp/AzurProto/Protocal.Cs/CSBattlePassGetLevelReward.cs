using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBattlePassGetLevelReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__level;

	private bool? __pbn__isPaid;

	[ProtoMember(1, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(2, Name = "is_paid")]
	public bool isPaid
	{
		get
		{
			return __pbn__isPaid == true;
		}
		set
		{
			__pbn__isPaid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetIsPaid(bool isPaid)
	{
		if (!ProtoPoolBase.CheckDefault(isPaid))
		{
			this.isPaid = isPaid;
		}
	}

	public bool ShouldSerializeIsPaid()
	{
		return __pbn__isPaid.HasValue;
	}

	public void ResetIsPaid()
	{
		__pbn__isPaid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLevel();
		ResetIsPaid();
	}
}
