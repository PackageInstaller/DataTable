using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeEventEfctInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__effectType;

	private int? __pbn__prosParam;

	[ProtoMember(1, Name = "effect_type")]
	public uint effectType
	{
		get
		{
			return __pbn__effectType.GetValueOrDefault();
		}
		set
		{
			__pbn__effectType = value;
		}
	}

	[ProtoMember(2, Name = "effect_params")]
	public int[] effectParams { get; set; }

	[ProtoMember(3, Name = "pros_param")]
	public int prosParam
	{
		get
		{
			return __pbn__prosParam.GetValueOrDefault();
		}
		set
		{
			__pbn__prosParam = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEffectType(uint effectType)
	{
		if (!ProtoPoolBase.CheckDefault(effectType))
		{
			this.effectType = effectType;
		}
	}

	public bool ShouldSerializeEffectType()
	{
		return __pbn__effectType.HasValue;
	}

	public void ResetEffectType()
	{
		__pbn__effectType = null;
	}

	public void SetProsParam(int prosParam)
	{
		if (!ProtoPoolBase.CheckDefault(prosParam))
		{
			this.prosParam = prosParam;
		}
	}

	public bool ShouldSerializeProsParam()
	{
		return __pbn__prosParam.HasValue;
	}

	public void ResetProsParam()
	{
		__pbn__prosParam = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEffectType();
		effectParams = null;
		ResetProsParam();
	}
}
