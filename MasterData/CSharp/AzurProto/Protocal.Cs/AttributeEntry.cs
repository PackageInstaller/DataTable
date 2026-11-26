using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AttributeEntry : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__key;

	private int? __pbn__i32Value;

	private long? __pbn__i64Value;

	private float? __pbn__f32Value;

	private double? __pbn__f64Value;

	private string __pbn__strValue;

	private bool? __pbn__boolValue;

	private byte[] __pbn__binaryValue;

	[ProtoMember(1, Name = "key")]
	public int key
	{
		get
		{
			return __pbn__key.GetValueOrDefault();
		}
		set
		{
			__pbn__key = value;
		}
	}

	[ProtoMember(2, Name = "i32_value", DataFormat = DataFormat.ZigZag)]
	public int i32Value
	{
		get
		{
			return __pbn__i32Value.GetValueOrDefault();
		}
		set
		{
			__pbn__i32Value = value;
		}
	}

	[ProtoMember(3, Name = "i64_value")]
	public long i64Value
	{
		get
		{
			return __pbn__i64Value.GetValueOrDefault();
		}
		set
		{
			__pbn__i64Value = value;
		}
	}

	[ProtoMember(4, Name = "f32_value")]
	public float f32Value
	{
		get
		{
			return __pbn__f32Value.GetValueOrDefault();
		}
		set
		{
			__pbn__f32Value = value;
		}
	}

	[ProtoMember(5, Name = "f64_value")]
	public double f64Value
	{
		get
		{
			return __pbn__f64Value.GetValueOrDefault();
		}
		set
		{
			__pbn__f64Value = value;
		}
	}

	[ProtoMember(6, Name = "str_value")]
	[DefaultValue("")]
	public string strValue
	{
		get
		{
			return __pbn__strValue ?? "";
		}
		set
		{
			__pbn__strValue = value;
		}
	}

	[ProtoMember(7, Name = "bool_value")]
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

	[ProtoMember(8, Name = "binary_value")]
	public byte[] binaryValue
	{
		get
		{
			return __pbn__binaryValue;
		}
		set
		{
			__pbn__binaryValue = value;
		}
	}

	[ProtoMember(9, Name = "ui32_values")]
	public uint[] ui32Values { get; set; }

	[ProtoMember(10, Name = "ui64_values")]
	public ulong[] ui64Values { get; set; }

	[ProtoMember(11, Name = "bool_values")]
	public bool[] boolValues { get; set; }

	[ProtoMember(12, Name = "float_values")]
	public float[] floatValues { get; set; }

	[ProtoMember(13, Name = "ui64_dic_values")]
	public ulong[] ui64DicValues { get; set; }

	[ProtoMember(14, Name = "si32_values", DataFormat = DataFormat.ZigZag)]
	public int[] si32Values { get; set; }

	[ProtoMember(15, Name = "si64_values", DataFormat = DataFormat.ZigZag)]
	public long[] si64Values { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKey(int key)
	{
		if (!ProtoPoolBase.CheckDefault(key))
		{
			this.key = key;
		}
	}

	public bool ShouldSerializeKey()
	{
		return __pbn__key.HasValue;
	}

	public void ResetKey()
	{
		__pbn__key = null;
	}

	public void SetI32Value(int i32Value)
	{
		if (!ProtoPoolBase.CheckDefault(i32Value))
		{
			this.i32Value = i32Value;
		}
	}

	public bool ShouldSerializeI32Value()
	{
		return __pbn__i32Value.HasValue;
	}

	public void ResetI32Value()
	{
		__pbn__i32Value = null;
	}

	public void SetI64Value(long i64Value)
	{
		if (!ProtoPoolBase.CheckDefault(i64Value))
		{
			this.i64Value = i64Value;
		}
	}

	public bool ShouldSerializeI64Value()
	{
		return __pbn__i64Value.HasValue;
	}

	public void ResetI64Value()
	{
		__pbn__i64Value = null;
	}

	public void SetF32Value(float f32Value)
	{
		if (!ProtoPoolBase.CheckDefault(f32Value))
		{
			this.f32Value = f32Value;
		}
	}

	public bool ShouldSerializeF32Value()
	{
		return __pbn__f32Value.HasValue;
	}

	public void ResetF32Value()
	{
		__pbn__f32Value = null;
	}

	public void SetF64Value(double f64Value)
	{
		if (!ProtoPoolBase.CheckDefault(f64Value))
		{
			this.f64Value = f64Value;
		}
	}

	public bool ShouldSerializeF64Value()
	{
		return __pbn__f64Value.HasValue;
	}

	public void ResetF64Value()
	{
		__pbn__f64Value = null;
	}

	public void SetStrValue(string strValue)
	{
		if (!ProtoPoolBase.CheckDefault(strValue))
		{
			this.strValue = strValue;
		}
	}

	public bool ShouldSerializeStrValue()
	{
		return __pbn__strValue != null;
	}

	public void ResetStrValue()
	{
		__pbn__strValue = null;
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

	public void SetBinaryValue(byte[] binaryValue)
	{
		if (!ProtoPoolBase.CheckDefault(binaryValue))
		{
			this.binaryValue = binaryValue;
		}
	}

	public bool ShouldSerializeBinaryValue()
	{
		return __pbn__binaryValue != null;
	}

	public void ResetBinaryValue()
	{
		__pbn__binaryValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKey();
		ResetI32Value();
		ResetI64Value();
		ResetF32Value();
		ResetF64Value();
		ResetStrValue();
		ResetBoolValue();
		ResetBinaryValue();
		ui32Values = null;
		ui64Values = null;
		boolValues = null;
		floatValues = null;
		ui64DicValues = null;
		si32Values = null;
		si64Values = null;
	}

	public uint[] RentUi32Values(int length)
	{
		ProtoArrayPool<uint>.Return(ui32Values);
		ui32Values = ProtoArrayPool<uint>.RentExact(length);
		return ui32Values;
	}

	public ulong[] RentUi64DicValues(int length)
	{
		ProtoArrayPool<ulong>.Return(ui64DicValues);
		ui64DicValues = ProtoArrayPool<ulong>.RentExact(length);
		return ui64DicValues;
	}

	public long[] RentSi64Values(int length)
	{
		ProtoArrayPool<long>.Return(si64Values);
		si64Values = ProtoArrayPool<long>.RentExact(length);
		return si64Values;
	}

	public bool[] RentBoolValues(int length)
	{
		ProtoArrayPool<bool>.Return(boolValues);
		boolValues = ProtoArrayPool<bool>.RentExact(length);
		return boolValues;
	}

	internal override void OnBeforeRecycle()
	{
		base.OnBeforeRecycle();
		ProtoArrayPool<uint>.Return(ui32Values);
		ui32Values = null;
		ProtoArrayPool<ulong>.Return(ui64DicValues);
		ui64DicValues = null;
		ProtoArrayPool<long>.Return(si64Values);
		si64Values = null;
		ProtoArrayPool<bool>.Return(boolValues);
		boolValues = null;
	}
}
