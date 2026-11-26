using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FsmParamChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetId;

	private string __pbn__paramName;

	private int? __pbn__paramType;

	private int? __pbn__intValue;

	private float? __pbn__floatValue;

	private bool? __pbn__boolValue;

	private bool? __pbn__triggerValue;

	private ulong? __pbn__customParama;

	private ulong? __pbn__elementUniqueId;

	private uint? __pbn__paramNameIndex;

	[ProtoMember(1)]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	[ProtoMember(2)]
	[DefaultValue("")]
	public string paramName
	{
		get
		{
			return __pbn__paramName ?? "";
		}
		set
		{
			__pbn__paramName = value;
		}
	}

	[ProtoMember(3)]
	public int paramType
	{
		get
		{
			return __pbn__paramType.GetValueOrDefault();
		}
		set
		{
			__pbn__paramType = value;
		}
	}

	[ProtoMember(4, DataFormat = DataFormat.ZigZag)]
	public int intValue
	{
		get
		{
			return __pbn__intValue.GetValueOrDefault();
		}
		set
		{
			__pbn__intValue = value;
		}
	}

	[ProtoMember(5)]
	public float floatValue
	{
		get
		{
			return __pbn__floatValue.GetValueOrDefault();
		}
		set
		{
			__pbn__floatValue = value;
		}
	}

	[ProtoMember(6)]
	public bool boolValue
	{
		get
		{
			return __pbn__boolValue == true;
		}
		set
		{
			__pbn__boolValue = value;
		}
	}

	[ProtoMember(7)]
	public bool triggerValue
	{
		get
		{
			return __pbn__triggerValue == true;
		}
		set
		{
			__pbn__triggerValue = value;
		}
	}

	[ProtoMember(8)]
	public ulong customParama
	{
		get
		{
			return __pbn__customParama.GetValueOrDefault();
		}
		set
		{
			__pbn__customParama = value;
		}
	}

	[ProtoMember(9)]
	public ulong elementUniqueId
	{
		get
		{
			return __pbn__elementUniqueId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementUniqueId = value;
		}
	}

	[ProtoMember(10)]
	public uint paramNameIndex
	{
		get
		{
			return __pbn__paramNameIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__paramNameIndex = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public void SetParamName(string paramName)
	{
		if (!ProtoPoolBase.CheckDefault(paramName))
		{
			this.paramName = paramName;
		}
	}

	public bool ShouldSerializeParamName()
	{
		return __pbn__paramName != null;
	}

	public void ResetParamName()
	{
		__pbn__paramName = null;
	}

	public void SetParamType(int paramType)
	{
		if (!ProtoPoolBase.CheckDefault(paramType))
		{
			this.paramType = paramType;
		}
	}

	public bool ShouldSerializeParamType()
	{
		return __pbn__paramType.HasValue;
	}

	public void ResetParamType()
	{
		__pbn__paramType = null;
	}

	public void SetIntValue(int intValue)
	{
		if (!ProtoPoolBase.CheckDefault(intValue))
		{
			this.intValue = intValue;
		}
	}

	public bool ShouldSerializeIntValue()
	{
		return __pbn__intValue.HasValue;
	}

	public void ResetIntValue()
	{
		__pbn__intValue = null;
	}

	public void SetFloatValue(float floatValue)
	{
		if (!ProtoPoolBase.CheckDefault(floatValue))
		{
			this.floatValue = floatValue;
		}
	}

	public bool ShouldSerializeFloatValue()
	{
		return __pbn__floatValue.HasValue;
	}

	public void ResetFloatValue()
	{
		__pbn__floatValue = null;
	}

	public void SetBoolValue(bool boolValue)
	{
		if (!ProtoPoolBase.CheckDefault(boolValue))
		{
			this.boolValue = boolValue;
		}
	}

	public bool ShouldSerializeBoolValue()
	{
		return __pbn__boolValue.HasValue;
	}

	public void ResetBoolValue()
	{
		__pbn__boolValue = null;
	}

	public void SetTriggerValue(bool triggerValue)
	{
		if (!ProtoPoolBase.CheckDefault(triggerValue))
		{
			this.triggerValue = triggerValue;
		}
	}

	public bool ShouldSerializeTriggerValue()
	{
		return __pbn__triggerValue.HasValue;
	}

	public void ResetTriggerValue()
	{
		__pbn__triggerValue = null;
	}

	public void SetCustomParama(ulong customParama)
	{
		if (!ProtoPoolBase.CheckDefault(customParama))
		{
			this.customParama = customParama;
		}
	}

	public bool ShouldSerializeCustomParama()
	{
		return __pbn__customParama.HasValue;
	}

	public void ResetCustomParama()
	{
		__pbn__customParama = null;
	}

	public void SetElementUniqueId(ulong elementUniqueId)
	{
		if (!ProtoPoolBase.CheckDefault(elementUniqueId))
		{
			this.elementUniqueId = elementUniqueId;
		}
	}

	public bool ShouldSerializeElementUniqueId()
	{
		return __pbn__elementUniqueId.HasValue;
	}

	public void ResetElementUniqueId()
	{
		__pbn__elementUniqueId = null;
	}

	public void SetParamNameIndex(uint paramNameIndex)
	{
		if (!ProtoPoolBase.CheckDefault(paramNameIndex))
		{
			this.paramNameIndex = paramNameIndex;
		}
	}

	public bool ShouldSerializeParamNameIndex()
	{
		return __pbn__paramNameIndex.HasValue;
	}

	public void ResetParamNameIndex()
	{
		__pbn__paramNameIndex = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetId();
		ResetParamName();
		ResetParamType();
		ResetIntValue();
		ResetFloatValue();
		ResetBoolValue();
		ResetTriggerValue();
		ResetCustomParama();
		ResetElementUniqueId();
		ResetParamNameIndex();
	}
}
