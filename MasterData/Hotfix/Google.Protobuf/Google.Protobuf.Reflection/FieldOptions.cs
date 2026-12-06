using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Collections;

namespace Google.Protobuf.Reflection;

public sealed class FieldOptions : Object, IExtendableMessage<FieldOptions>, IMessage<FieldOptions>, IMessage, IEquatable<FieldOptions>, IDeepCloneable<FieldOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types : Object
	{
		public enum CType : Enum
		{
			[OriginalName("STRING")]
			String,
			[OriginalName("CORD")]
			Cord,
			[OriginalName("STRING_PIECE")]
			StringPiece
		}

		public enum JSType : Enum
		{
			[OriginalName("JS_NORMAL")]
			JsNormal,
			[OriginalName("JS_STRING")]
			JsString,
			[OriginalName("JS_NUMBER")]
			JsNumber
		}
	}

	private static readonly MessageParser<FieldOptions> _parser = new MessageParser<FieldOptions>(() => new FieldOptions());

	private UnknownFieldSet _unknownFields;

	internal ExtensionSet<FieldOptions> _extensions;

	private int _hasBits0;

	public const int CtypeFieldNumber = 1;

	private static readonly Types.CType CtypeDefaultValue = Types.CType.String;

	private Types.CType ctype_;

	public const int PackedFieldNumber = 2;

	private static readonly bool PackedDefaultValue = false;

	private bool packed_;

	public const int JstypeFieldNumber = 6;

	private static readonly Types.JSType JstypeDefaultValue = Types.JSType.JsNormal;

	private Types.JSType jstype_;

	public const int LazyFieldNumber = 5;

	private static readonly bool LazyDefaultValue = false;

	private bool lazy_;

	public const int UnverifiedLazyFieldNumber = 15;

	private static readonly bool UnverifiedLazyDefaultValue = false;

	private bool unverifiedLazy_;

	public const int DeprecatedFieldNumber = 3;

	private static readonly bool DeprecatedDefaultValue = false;

	private bool deprecated_;

	public const int WeakFieldNumber = 10;

	private static readonly bool WeakDefaultValue = false;

	private bool weak_;

	public const int UninterpretedOptionFieldNumber = 999;

	private static readonly FieldCodec<UninterpretedOption> _repeated_uninterpretedOption_codec = FieldCodec.ForMessage(7994u, Google.Protobuf.Reflection.UninterpretedOption.Parser);

	private readonly RepeatedField<UninterpretedOption> uninterpretedOption_ = new RepeatedField<UninterpretedOption>();

	private ExtensionSet<FieldOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FieldOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DescriptorReflection.Descriptor.MessageTypes[12];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.CType Ctype
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return ctype_;
			}
			return CtypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			ctype_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCtype => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Packed
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return packed_;
			}
			return PackedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			packed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacked => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.JSType Jstype
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return jstype_;
			}
			return JstypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			jstype_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJstype => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Lazy
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return lazy_;
			}
			return LazyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			lazy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLazy => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnverifiedLazy
	{
		get
		{
			if ((_hasBits0 & 0x40) != 0)
			{
				return unverifiedLazy_;
			}
			return UnverifiedLazyDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			unverifiedLazy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnverifiedLazy => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Deprecated
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return deprecated_;
			}
			return DeprecatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			deprecated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeprecated => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Weak
	{
		get
		{
			if ((_hasBits0 & 0x20) != 0)
			{
				return weak_;
			}
			return WeakDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			weak_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWeak => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UninterpretedOption> UninterpretedOption => uninterpretedOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions(FieldOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		ctype_ = other.ctype_;
		packed_ = other.packed_;
		jstype_ = other.jstype_;
		lazy_ = other.lazy_;
		unverifiedLazy_ = other.unverifiedLazy_;
		deprecated_ = other.deprecated_;
		weak_ = other.weak_;
		uninterpretedOption_ = other.uninterpretedOption_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions Clone()
	{
		return new FieldOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCtype()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacked()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJstype()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLazy()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnverifiedLazy()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeprecated()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWeak()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FieldOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FieldOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Ctype != other.Ctype)
		{
			return false;
		}
		if (Packed != other.Packed)
		{
			return false;
		}
		if (Jstype != other.Jstype)
		{
			return false;
		}
		if (Lazy != other.Lazy)
		{
			return false;
		}
		if (UnverifiedLazy != other.UnverifiedLazy)
		{
			return false;
		}
		if (Deprecated != other.Deprecated)
		{
			return false;
		}
		if (Weak != other.Weak)
		{
			return false;
		}
		if (!uninterpretedOption_.Equals(other.uninterpretedOption_))
		{
			return false;
		}
		if (!Object.Equals((object)_extensions, (object)other._extensions))
		{
			return false;
		}
		return Object.Equals((object)_unknownFields, (object)other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public unsafe override int GetHashCode()
	{
		int num = 1;
		if (HasCtype)
		{
			num ^= ((Object)Ctype/*cast due to constrained. prefix*/).GetHashCode();
		}
		bool flag;
		if (HasPacked)
		{
			int num2 = num;
			flag = Packed;
			num = num2 ^ ((Boolean*)(&flag))->GetHashCode();
		}
		if (HasJstype)
		{
			num ^= ((Object)Jstype/*cast due to constrained. prefix*/).GetHashCode();
		}
		if (HasLazy)
		{
			int num3 = num;
			flag = Lazy;
			num = num3 ^ ((Boolean*)(&flag))->GetHashCode();
		}
		if (HasUnverifiedLazy)
		{
			int num4 = num;
			flag = UnverifiedLazy;
			num = num4 ^ ((Boolean*)(&flag))->GetHashCode();
		}
		if (HasDeprecated)
		{
			int num5 = num;
			flag = Deprecated;
			num = num5 ^ ((Boolean*)(&flag))->GetHashCode();
		}
		if (HasWeak)
		{
			int num6 = num;
			flag = Weak;
			num = num6 ^ ((Boolean*)(&flag))->GetHashCode();
		}
		num ^= ((Object)uninterpretedOption_).GetHashCode();
		if (_extensions != null)
		{
			num ^= ((Object)_extensions).GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((Object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return String.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasCtype)
		{
			output.WriteRawTag(8);
			output.WriteEnum((int)Ctype);
		}
		if (HasPacked)
		{
			output.WriteRawTag(16);
			output.WriteBool(Packed);
		}
		if (HasDeprecated)
		{
			output.WriteRawTag(24);
			output.WriteBool(Deprecated);
		}
		if (HasLazy)
		{
			output.WriteRawTag(40);
			output.WriteBool(Lazy);
		}
		if (HasJstype)
		{
			output.WriteRawTag(48);
			output.WriteEnum((int)Jstype);
		}
		if (HasWeak)
		{
			output.WriteRawTag(80);
			output.WriteBool(Weak);
		}
		if (HasUnverifiedLazy)
		{
			output.WriteRawTag(120);
			output.WriteBool(UnverifiedLazy);
		}
		uninterpretedOption_.WriteTo(ref output, _repeated_uninterpretedOption_codec);
		if (_extensions != null)
		{
			_extensions.WriteTo(ref output);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HasCtype)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Ctype);
		}
		if (HasPacked)
		{
			num += 2;
		}
		if (HasJstype)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Jstype);
		}
		if (HasLazy)
		{
			num += 2;
		}
		if (HasUnverifiedLazy)
		{
			num += 2;
		}
		if (HasDeprecated)
		{
			num += 2;
		}
		if (HasWeak)
		{
			num += 2;
		}
		num += uninterpretedOption_.CalculateSize(_repeated_uninterpretedOption_codec);
		if (_extensions != null)
		{
			num += _extensions.CalculateSize();
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FieldOptions other)
	{
		if (other != null)
		{
			if (other.HasCtype)
			{
				Ctype = other.Ctype;
			}
			if (other.HasPacked)
			{
				Packed = other.Packed;
			}
			if (other.HasJstype)
			{
				Jstype = other.Jstype;
			}
			if (other.HasLazy)
			{
				Lazy = other.Lazy;
			}
			if (other.HasUnverifiedLazy)
			{
				UnverifiedLazy = other.UnverifiedLazy;
			}
			if (other.HasDeprecated)
			{
				Deprecated = other.Deprecated;
			}
			if (other.HasWeak)
			{
				Weak = other.Weak;
			}
			uninterpretedOption_.Add(other.uninterpretedOption_);
			ExtensionSet.MergeFrom(ref _extensions, other._extensions);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			case 8u:
				Ctype = (Types.CType)input.ReadEnum();
				continue;
			case 16u:
				Packed = input.ReadBool();
				continue;
			case 24u:
				Deprecated = input.ReadBool();
				continue;
			case 40u:
				Lazy = input.ReadBool();
				continue;
			case 48u:
				Jstype = (Types.JSType)input.ReadEnum();
				continue;
			case 80u:
				Weak = input.ReadBool();
				continue;
			case 120u:
				UnverifiedLazy = input.ReadBool();
				continue;
			case 7994u:
				uninterpretedOption_.AddEntriesFrom(ref input, _repeated_uninterpretedOption_codec);
				continue;
			}
			if (!ExtensionSet.TryMergeFieldFrom(ref _extensions, ref input))
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.Get(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<FieldOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		return ExtensionSet.Has(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<FieldOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<FieldOptions, TValue> extension)
	{
		ExtensionSet.Clear(ref _extensions, extension);
	}
}
