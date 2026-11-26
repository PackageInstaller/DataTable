using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldSyncCommonValue : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class Value : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private int? __pbn__intValue;

		private float? __pbn__floatValue;

		private bool? __pbn__boolValue;

		[ProtoMember(1, DataFormat = DataFormat.ZigZag)]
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

		[ProtoMember(2)]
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

		[ProtoMember(3)]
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

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetIntValue();
			ResetFloatValue();
			ResetBoolValue();
		}
	}

	private IExtension __pbn__extensionData;

	private uint? __pbn__key;

	[ProtoMember(1, Name = "key")]
	public uint key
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

	[ProtoMember(2)]
	public Value value { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKey(uint key)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKey();
		if (value != null)
		{
			ProtoFactory.Recycle(value);
			value = null;
		}
	}
}
