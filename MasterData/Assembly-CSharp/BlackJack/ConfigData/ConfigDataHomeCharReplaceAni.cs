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
	public ConfigDataHomeCharReplaceAni(ConfigDataHomeCharReplaceAni _1)
		: this()
	{
		ID_ = _1.ID_;
		OriginAction_ = _1.OriginAction_.Clone();
		ReplaceAction_ = _1.ReplaceAction_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharReplaceAni Clone()
	{
		return new ConfigDataHomeCharReplaceAni(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeCharReplaceAni);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeCharReplaceAni _1)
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
		if (!OriginAction_.Equals(_1.OriginAction_))
		{
			return false;
		}
		if (!ReplaceAction_.Equals(_1.ReplaceAction_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		OriginAction_.WriteTo(_1, _repeated_OriginAction_codec);
		ReplaceAction_.WriteTo(_1, _repeated_ReplaceAction_codec);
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
		num += OriginAction_.CalculateSize(_repeated_OriginAction_codec);
		num += ReplaceAction_.CalculateSize(_repeated_ReplaceAction_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeCharReplaceAni _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (OriginAction_ == CommonFields.DefaultStrings)
		{
			OriginAction_ = CommonFields.TempStrings;
			OriginAction_.Add(_1.OriginAction_);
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
			OriginAction_.Add(_1.OriginAction_);
		}
		if (ReplaceAction_ == CommonFields.DefaultStrings)
		{
			ReplaceAction_ = CommonFields.TempStrings;
			ReplaceAction_.Add(_1.ReplaceAction_);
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
			ReplaceAction_.Add(_1.ReplaceAction_);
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
			case 26u:
				if (OriginAction_ == CommonFields.DefaultStrings)
				{
					OriginAction_ = CommonFields.TempStrings;
					OriginAction_.AddEntriesFrom(_1, _repeated_OriginAction_codec);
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
					OriginAction_.AddEntriesFrom(_1, _repeated_OriginAction_codec);
				}
				break;
			case 34u:
				if (ReplaceAction_ == CommonFields.DefaultStrings)
				{
					ReplaceAction_ = CommonFields.TempStrings;
					ReplaceAction_.AddEntriesFrom(_1, _repeated_ReplaceAction_codec);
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
					ReplaceAction_.AddEntriesFrom(_1, _repeated_ReplaceAction_codec);
				}
				break;
			}
		}
	}
}
