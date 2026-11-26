using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CustomPetColor : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__value;

	private int? __pbn__weight;

	[ProtoMember(1, Name = "value")]
	public int value
	{
		get
		{
			return __pbn__value.GetValueOrDefault();
		}
		set
		{
			__pbn__value = value;
		}
	}

	[ProtoMember(2, Name = "weight")]
	public int weight
	{
		get
		{
			return __pbn__weight.GetValueOrDefault();
		}
		set
		{
			__pbn__weight = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetValue(int value)
	{
		if (!ProtoPoolBase.CheckDefault(value))
		{
			this.value = value;
		}
	}

	public bool ShouldSerializeValue()
	{
		return __pbn__value.HasValue;
	}

	public void ResetValue()
	{
		__pbn__value = null;
	}

	public void SetWeight(int weight)
	{
		if (!ProtoPoolBase.CheckDefault(weight))
		{
			this.weight = weight;
		}
	}

	public bool ShouldSerializeWeight()
	{
		return __pbn__weight.HasValue;
	}

	public void ResetWeight()
	{
		__pbn__weight = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetValue();
		ResetWeight();
	}
}
