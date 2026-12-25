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
	public ConfigDataGroundBufConvertRule(ConfigDataGroundBufConvertRule p1)
		: this()
	{
		ID_ = p1.ID_;
		OldGroundBuf_ = p1.OldGroundBuf_.Clone();
		NewGroundBuf_ = p1.NewGroundBuf_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGroundBufConvertRule Clone()
	{
		return new ConfigDataGroundBufConvertRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGroundBufConvertRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGroundBufConvertRule p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!OldGroundBuf_.Equals(p1.OldGroundBuf_))
		{
			return false;
		}
		if (!NewGroundBuf_.Equals(p1.NewGroundBuf_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		OldGroundBuf_.WriteTo(p1, _repeated_OldGroundBuf_codec);
		NewGroundBuf_.WriteTo(p1, _repeated_NewGroundBuf_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataGroundBufConvertRule p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (OldGroundBuf_ == CommonFields.DefaultInts)
		{
			OldGroundBuf_ = CommonFields.TempInts;
			OldGroundBuf_.Add(p1.OldGroundBuf_);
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
			OldGroundBuf_.Add(p1.OldGroundBuf_);
		}
		if (NewGroundBuf_ == CommonFields.DefaultInts)
		{
			NewGroundBuf_ = CommonFields.TempInts;
			NewGroundBuf_.Add(p1.NewGroundBuf_);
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
			NewGroundBuf_.Add(p1.NewGroundBuf_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (OldGroundBuf_ == CommonFields.DefaultInts)
				{
					OldGroundBuf_ = CommonFields.TempInts;
					OldGroundBuf_.AddEntriesFrom(p1, _repeated_OldGroundBuf_codec);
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
					OldGroundBuf_.AddEntriesFrom(p1, _repeated_OldGroundBuf_codec);
				}
				break;
			case 32u:
			case 34u:
				if (NewGroundBuf_ == CommonFields.DefaultInts)
				{
					NewGroundBuf_ = CommonFields.TempInts;
					NewGroundBuf_.AddEntriesFrom(p1, _repeated_NewGroundBuf_codec);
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
					NewGroundBuf_.AddEntriesFrom(p1, _repeated_NewGroundBuf_codec);
				}
				break;
			}
		}
	}
}
