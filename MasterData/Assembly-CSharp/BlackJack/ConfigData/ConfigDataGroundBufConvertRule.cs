using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGroundBufConvertRule : IMessage<ConfigDataGroundBufConvertRule>, IMessage, IEquatable<ConfigDataGroundBufConvertRule>, IDeepCloneable<ConfigDataGroundBufConvertRule>
{
	private static readonly MessageParser<ConfigDataGroundBufConvertRule> _parser = new MessageParser<ConfigDataGroundBufConvertRule>(() => new ConfigDataGroundBufConvertRule());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OldGroundBufFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_OldGroundBuf_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> OldGroundBuf_ = CommonFields.DefaultInts;

	public const int NewGroundBufFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_NewGroundBuf_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> NewGroundBuf_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGroundBufConvertRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGroundBufConvertRuleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OldGroundBuf => OldGroundBuf_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NewGroundBuf => NewGroundBuf_;

	[DebuggerNonUserCode]
	public ConfigDataGroundBufConvertRule()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGroundBufConvertRule(ConfigDataGroundBufConvertRule _1)
		: this()
	{
		ID_ = _1.ID_;
		OldGroundBuf_ = _1.OldGroundBuf_.Clone();
		NewGroundBuf_ = _1.NewGroundBuf_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGroundBufConvertRule Clone()
	{
		return new ConfigDataGroundBufConvertRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGroundBufConvertRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGroundBufConvertRule _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!OldGroundBuf_.Equals(_1.OldGroundBuf_))
		{
			return false;
		}
		if (!NewGroundBuf_.Equals(_1.NewGroundBuf_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= OldGroundBuf_.GetHashCode();
		num ^= NewGroundBuf_.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		OldGroundBuf_.WriteTo(_1, _repeated_OldGroundBuf_codec);
		NewGroundBuf_.WriteTo(_1, _repeated_NewGroundBuf_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += OldGroundBuf_.CalculateSize(_repeated_OldGroundBuf_codec);
		num += NewGroundBuf_.CalculateSize(_repeated_NewGroundBuf_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGroundBufConvertRule _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (OldGroundBuf_ == CommonFields.DefaultInts)
		{
			OldGroundBuf_ = CommonFields.TempInts;
			OldGroundBuf_.Add(_1.OldGroundBuf_);
			if (OldGroundBuf_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				OldGroundBuf_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			OldGroundBuf_.Add(_1.OldGroundBuf_);
		}
		if (NewGroundBuf_ == CommonFields.DefaultInts)
		{
			NewGroundBuf_ = CommonFields.TempInts;
			NewGroundBuf_.Add(_1.NewGroundBuf_);
			if (NewGroundBuf_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NewGroundBuf_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NewGroundBuf_.Add(_1.NewGroundBuf_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (OldGroundBuf_ == CommonFields.DefaultInts)
				{
					OldGroundBuf_ = CommonFields.TempInts;
					OldGroundBuf_.AddEntriesFrom(_1, _repeated_OldGroundBuf_codec);
					if (OldGroundBuf_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						OldGroundBuf_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					OldGroundBuf_.AddEntriesFrom(_1, _repeated_OldGroundBuf_codec);
				}
				break;
			case 32u:
			case 34u:
				if (NewGroundBuf_ == CommonFields.DefaultInts)
				{
					NewGroundBuf_ = CommonFields.TempInts;
					NewGroundBuf_.AddEntriesFrom(_1, _repeated_NewGroundBuf_codec);
					if (NewGroundBuf_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NewGroundBuf_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NewGroundBuf_.AddEntriesFrom(_1, _repeated_NewGroundBuf_codec);
				}
				break;
			}
		}
	}
}
