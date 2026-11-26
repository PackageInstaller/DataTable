using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class UninterpretedOption : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class NamePart : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		[ProtoMember(1, IsRequired = true)]
		public string name_part { get; set; }

		[ProtoMember(2, Name = "is_extension", IsRequired = true)]
		public bool isExtension { get; set; }

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			name_part = null;
			isExtension = false;
		}
	}

	private IExtension __pbn__extensionData;

	private string __pbn__identifierValue;

	private ulong? __pbn__positiveIntValue;

	private long? __pbn__negativeIntValue;

	private double? __pbn__doubleValue;

	private byte[] __pbn__stringValue;

	private string __pbn__aggregateValue;

	[ProtoMember(2, Name = "name")]
	public List<NamePart> names { get; } = new List<NamePart>();

	[ProtoMember(3, Name = "identifier_value")]
	[DefaultValue("")]
	public string identifierValue
	{
		get
		{
			return __pbn__identifierValue ?? "";
		}
		set
		{
			__pbn__identifierValue = value;
		}
	}

	[ProtoMember(4, Name = "positive_int_value")]
	public ulong positiveIntValue
	{
		get
		{
			return __pbn__positiveIntValue.GetValueOrDefault();
		}
		set
		{
			__pbn__positiveIntValue = value;
		}
	}

	[ProtoMember(5, Name = "negative_int_value")]
	public long negativeIntValue
	{
		get
		{
			return __pbn__negativeIntValue.GetValueOrDefault();
		}
		set
		{
			__pbn__negativeIntValue = value;
		}
	}

	[ProtoMember(6, Name = "double_value")]
	public double doubleValue
	{
		get
		{
			return __pbn__doubleValue.GetValueOrDefault();
		}
		set
		{
			__pbn__doubleValue = value;
		}
	}

	[ProtoMember(7, Name = "string_value")]
	public byte[] stringValue
	{
		get
		{
			return __pbn__stringValue;
		}
		set
		{
			__pbn__stringValue = value;
		}
	}

	[ProtoMember(8, Name = "aggregate_value")]
	[DefaultValue("")]
	public string aggregateValue
	{
		get
		{
			return __pbn__aggregateValue ?? "";
		}
		set
		{
			__pbn__aggregateValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIdentifierValue(string identifierValue)
	{
		if (!ProtoPoolBase.CheckDefault(identifierValue))
		{
			this.identifierValue = identifierValue;
		}
	}

	public bool ShouldSerializeIdentifierValue()
	{
		return __pbn__identifierValue != null;
	}

	public void ResetIdentifierValue()
	{
		__pbn__identifierValue = null;
	}

	public void SetPositiveIntValue(ulong positiveIntValue)
	{
		if (!ProtoPoolBase.CheckDefault(positiveIntValue))
		{
			this.positiveIntValue = positiveIntValue;
		}
	}

	public bool ShouldSerializePositiveIntValue()
	{
		return __pbn__positiveIntValue.HasValue;
	}

	public void ResetPositiveIntValue()
	{
		__pbn__positiveIntValue = null;
	}

	public void SetNegativeIntValue(long negativeIntValue)
	{
		if (!ProtoPoolBase.CheckDefault(negativeIntValue))
		{
			this.negativeIntValue = negativeIntValue;
		}
	}

	public bool ShouldSerializeNegativeIntValue()
	{
		return __pbn__negativeIntValue.HasValue;
	}

	public void ResetNegativeIntValue()
	{
		__pbn__negativeIntValue = null;
	}

	public void SetDoubleValue(double doubleValue)
	{
		if (!ProtoPoolBase.CheckDefault(doubleValue))
		{
			this.doubleValue = doubleValue;
		}
	}

	public bool ShouldSerializeDoubleValue()
	{
		return __pbn__doubleValue.HasValue;
	}

	public void ResetDoubleValue()
	{
		__pbn__doubleValue = null;
	}

	public void SetStringValue(byte[] stringValue)
	{
		if (!ProtoPoolBase.CheckDefault(stringValue))
		{
			this.stringValue = stringValue;
		}
	}

	public bool ShouldSerializeStringValue()
	{
		return __pbn__stringValue != null;
	}

	public void ResetStringValue()
	{
		__pbn__stringValue = null;
	}

	public void SetAggregateValue(string aggregateValue)
	{
		if (!ProtoPoolBase.CheckDefault(aggregateValue))
		{
			this.aggregateValue = aggregateValue;
		}
	}

	public bool ShouldSerializeAggregateValue()
	{
		return __pbn__aggregateValue != null;
	}

	public void ResetAggregateValue()
	{
		__pbn__aggregateValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NamePart name in names)
		{
			if (name != null)
			{
				ProtoFactory.Recycle(name);
			}
		}
		names.Clear();
		ResetIdentifierValue();
		ResetPositiveIntValue();
		ResetNegativeIntValue();
		ResetDoubleValue();
		ResetStringValue();
		ResetAggregateValue();
	}
}
