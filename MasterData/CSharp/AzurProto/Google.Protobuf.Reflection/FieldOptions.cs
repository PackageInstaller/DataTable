using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class FieldOptions : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum CType
	{
		[ProtoEnum(Name = "STRING")]
		String,
		[ProtoEnum(Name = "CORD")]
		Cord,
		[ProtoEnum(Name = "STRING_PIECE")]
		StringPiece
	}

	[ProtoContract]
	public enum JSType
	{
		[ProtoEnum(Name = "JS_NORMAL")]
		JsNormal,
		[ProtoEnum(Name = "JS_STRING")]
		JsString,
		[ProtoEnum(Name = "JS_NUMBER")]
		JsNumber
	}

	private IExtension __pbn__extensionData;

	private CType? __pbn__ctype;

	private bool? __pbn__packed;

	private JSType? __pbn__jstype;

	private bool? __pbn__lazy;

	private bool? __pbn__deprecated;

	private bool? __pbn__weak;

	[ProtoMember(1, Name = "ctype")]
	[DefaultValue(CType.String)]
	public CType ctype
	{
		get
		{
			return __pbn__ctype.GetValueOrDefault();
		}
		set
		{
			__pbn__ctype = value;
		}
	}

	[ProtoMember(2, Name = "packed")]
	public bool packed
	{
		get
		{
			return __pbn__packed == true;
		}
		set
		{
			__pbn__packed = value;
		}
	}

	[ProtoMember(6, Name = "jstype")]
	[DefaultValue(JSType.JsNormal)]
	public JSType jstype
	{
		get
		{
			return __pbn__jstype.GetValueOrDefault();
		}
		set
		{
			__pbn__jstype = value;
		}
	}

	[ProtoMember(5, Name = "lazy")]
	[DefaultValue(false)]
	public bool lazy
	{
		get
		{
			return __pbn__lazy == true;
		}
		set
		{
			__pbn__lazy = value;
		}
	}

	[ProtoMember(3, Name = "deprecated")]
	[DefaultValue(false)]
	public bool deprecated
	{
		get
		{
			return __pbn__deprecated == true;
		}
		set
		{
			__pbn__deprecated = value;
		}
	}

	[ProtoMember(10, Name = "weak")]
	[DefaultValue(false)]
	public bool weak
	{
		get
		{
			return __pbn__weak == true;
		}
		set
		{
			__pbn__weak = value;
		}
	}

	[ProtoMember(999, Name = "uninterpreted_option")]
	public List<UninterpretedOption> uninterpretedOptions { get; } = new List<UninterpretedOption>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCtype(CType ctype)
	{
		if (!ProtoPoolBase.CheckDefault(in ctype))
		{
			this.ctype = ctype;
		}
	}

	public bool ShouldSerializeCtype()
	{
		return __pbn__ctype.HasValue;
	}

	public void ResetCtype()
	{
		__pbn__ctype = null;
	}

	public void SetPacked(bool packed)
	{
		if (!ProtoPoolBase.CheckDefault(packed))
		{
			this.packed = packed;
		}
	}

	public bool ShouldSerializePacked()
	{
		return __pbn__packed.HasValue;
	}

	public void ResetPacked()
	{
		__pbn__packed = null;
	}

	public void SetJstype(JSType jstype)
	{
		if (!ProtoPoolBase.CheckDefault(in jstype))
		{
			this.jstype = jstype;
		}
	}

	public bool ShouldSerializeJstype()
	{
		return __pbn__jstype.HasValue;
	}

	public void ResetJstype()
	{
		__pbn__jstype = null;
	}

	public void SetLazy(bool lazy)
	{
		if (!ProtoPoolBase.CheckDefault(lazy))
		{
			this.lazy = lazy;
		}
	}

	public bool ShouldSerializeLazy()
	{
		return __pbn__lazy.HasValue;
	}

	public void ResetLazy()
	{
		__pbn__lazy = null;
	}

	public void SetDeprecated(bool deprecated)
	{
		if (!ProtoPoolBase.CheckDefault(deprecated))
		{
			this.deprecated = deprecated;
		}
	}

	public bool ShouldSerializeDeprecated()
	{
		return __pbn__deprecated.HasValue;
	}

	public void ResetDeprecated()
	{
		__pbn__deprecated = null;
	}

	public void SetWeak(bool weak)
	{
		if (!ProtoPoolBase.CheckDefault(weak))
		{
			this.weak = weak;
		}
	}

	public bool ShouldSerializeWeak()
	{
		return __pbn__weak.HasValue;
	}

	public void ResetWeak()
	{
		__pbn__weak = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCtype();
		ResetPacked();
		ResetJstype();
		ResetLazy();
		ResetDeprecated();
		ResetWeak();
		foreach (UninterpretedOption uninterpretedOption in uninterpretedOptions)
		{
			if (uninterpretedOption != null)
			{
				ProtoFactory.Recycle(uninterpretedOption);
			}
		}
		uninterpretedOptions.Clear();
	}
}
