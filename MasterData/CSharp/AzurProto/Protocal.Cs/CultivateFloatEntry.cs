using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CultivateFloatEntry : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__entryKey;

	private float? __pbn__entryVal;

	[ProtoMember(1, Name = "entry_key")]
	public uint entryKey
	{
		get
		{
			return __pbn__entryKey.GetValueOrDefault();
		}
		set
		{
			__pbn__entryKey = value;
		}
	}

	[ProtoMember(2, Name = "entry_val")]
	public float entryVal
	{
		get
		{
			return __pbn__entryVal.GetValueOrDefault();
		}
		set
		{
			__pbn__entryVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEntryKey(uint entryKey)
	{
		if (!ProtoPoolBase.CheckDefault(entryKey))
		{
			this.entryKey = entryKey;
		}
	}

	public bool ShouldSerializeEntryKey()
	{
		return __pbn__entryKey.HasValue;
	}

	public void ResetEntryKey()
	{
		__pbn__entryKey = null;
	}

	public void SetEntryVal(float entryVal)
	{
		if (!ProtoPoolBase.CheckDefault(entryVal))
		{
			this.entryVal = entryVal;
		}
	}

	public bool ShouldSerializeEntryVal()
	{
		return __pbn__entryVal.HasValue;
	}

	public void ResetEntryVal()
	{
		__pbn__entryVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEntryKey();
		ResetEntryVal();
	}
}
