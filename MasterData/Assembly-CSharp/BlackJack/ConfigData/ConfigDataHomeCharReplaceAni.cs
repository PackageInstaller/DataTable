using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeCharReplaceAni : IMessage<ConfigDataHomeCharReplaceAni>, IMessage, IEquatable<ConfigDataHomeCharReplaceAni>, IDeepCloneable<ConfigDataHomeCharReplaceAni>
{
	private static readonly MessageParser<ConfigDataHomeCharReplaceAni> _parser = new MessageParser<ConfigDataHomeCharReplaceAni>(() => new ConfigDataHomeCharReplaceAni());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OriginActionFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_OriginAction_codec = FieldCodec.ForString(26u);

	private RepeatedField<string> OriginAction_ = CommonFields.DefaultStrings;

	public const int ReplaceActionFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_ReplaceAction_codec = FieldCodec.ForString(34u);

	private RepeatedField<string> ReplaceAction_ = CommonFields.DefaultStrings;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeCharReplaceAni> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeCharReplaceAniReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> OriginAction => OriginAction_;

	[DebuggerNonUserCode]
	public RepeatedField<string> ReplaceAction => ReplaceAction_;

	[DebuggerNonUserCode]
	public ConfigDataHomeCharReplaceAni()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharReplaceAni(ConfigDataHomeCharReplaceAni p1)
		: this()
	{
		ID_ = p1.ID_;
		OriginAction_ = p1.OriginAction_.Clone();
		ReplaceAction_ = p1.ReplaceAction_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharReplaceAni Clone()
	{
		return new ConfigDataHomeCharReplaceAni(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeCharReplaceAni);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeCharReplaceAni p1)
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
		if (!OriginAction_.Equals(p1.OriginAction_))
		{
			return false;
		}
		if (!ReplaceAction_.Equals(p1.ReplaceAction_))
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
		num ^= OriginAction_.GetHashCode();
		num ^= ReplaceAction_.GetHashCode();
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
		OriginAction_.WriteTo(p1, _repeated_OriginAction_codec);
		ReplaceAction_.WriteTo(p1, _repeated_ReplaceAction_codec);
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
		num += OriginAction_.CalculateSize(_repeated_OriginAction_codec);
		num += ReplaceAction_.CalculateSize(_repeated_ReplaceAction_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeCharReplaceAni p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (OriginAction_ == CommonFields.DefaultStrings)
		{
			OriginAction_ = CommonFields.TempStrings;
			OriginAction_.Add(p1.OriginAction_);
			if (OriginAction_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				OriginAction_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			OriginAction_.Add(p1.OriginAction_);
		}
		if (ReplaceAction_ == CommonFields.DefaultStrings)
		{
			ReplaceAction_ = CommonFields.TempStrings;
			ReplaceAction_.Add(p1.ReplaceAction_);
			if (ReplaceAction_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				ReplaceAction_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			ReplaceAction_.Add(p1.ReplaceAction_);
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
			case 26u:
				if (OriginAction_ == CommonFields.DefaultStrings)
				{
					OriginAction_ = CommonFields.TempStrings;
					OriginAction_.AddEntriesFrom(p1, _repeated_OriginAction_codec);
					if (OriginAction_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						OriginAction_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					OriginAction_.AddEntriesFrom(p1, _repeated_OriginAction_codec);
				}
				break;
			case 34u:
				if (ReplaceAction_ == CommonFields.DefaultStrings)
				{
					ReplaceAction_ = CommonFields.TempStrings;
					ReplaceAction_.AddEntriesFrom(p1, _repeated_ReplaceAction_codec);
					if (ReplaceAction_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						ReplaceAction_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					ReplaceAction_.AddEntriesFrom(p1, _repeated_ReplaceAction_codec);
				}
				break;
			}
		}
	}
}
