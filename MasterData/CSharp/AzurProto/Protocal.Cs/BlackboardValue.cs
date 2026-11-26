using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BlackboardValue : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__treeId;

	private string __pbn__name;

	private int? __pbn__type;

	private int? __pbn__intValue;

	private float? __pbn__floatValue;

	private bool? __pbn__boolValue;

	private ulong? __pbn__entityValue;

	[ProtoMember(1)]
	public int treeId
	{
		get
		{
			return __pbn__treeId.GetValueOrDefault();
		}
		set
		{
			__pbn__treeId = value;
		}
	}

	[ProtoMember(2, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(3, Name = "type")]
	public int type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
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
	public Position vector3Value { get; set; }

	[ProtoMember(8)]
	public ulong entityValue
	{
		get
		{
			return __pbn__entityValue.GetValueOrDefault();
		}
		set
		{
			__pbn__entityValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTreeId(int treeId)
	{
		if (!ProtoPoolBase.CheckDefault(treeId))
		{
			this.treeId = treeId;
		}
	}

	public bool ShouldSerializeTreeId()
	{
		return __pbn__treeId.HasValue;
	}

	public void ResetTreeId()
	{
		__pbn__treeId = null;
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetType(int type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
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

	public void SetEntityValue(ulong entityValue)
	{
		if (!ProtoPoolBase.CheckDefault(entityValue))
		{
			this.entityValue = entityValue;
		}
	}

	public bool ShouldSerializeEntityValue()
	{
		return __pbn__entityValue.HasValue;
	}

	public void ResetEntityValue()
	{
		__pbn__entityValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTreeId();
		ResetName();
		ResetType();
		ResetIntValue();
		ResetFloatValue();
		ResetBoolValue();
		if (vector3Value != null)
		{
			ProtoFactory.Recycle(vector3Value);
			vector3Value = null;
		}
		ResetEntityValue();
	}
}
