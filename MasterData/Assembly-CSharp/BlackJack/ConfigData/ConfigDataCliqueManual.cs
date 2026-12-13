using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueManual : IMessage<ConfigDataCliqueManual>, IMessage, IEquatable<ConfigDataCliqueManual>, IDeepCloneable<ConfigDataCliqueManual>
{
	private static readonly MessageParser<ConfigDataCliqueManual> _parser = new MessageParser<ConfigDataCliqueManual>(() => new ConfigDataCliqueManual());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int BackGroundImgFieldNumber = 4;

	private string BackGroundImg_ = "";

	public const int PortraitFieldNumber = 5;

	private string Portrait_ = "";

	public const int MemberIDsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_MemberIDs_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> MemberIDs_ = CommonFields.DefaultInts;

	public const int EventIDsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_EventIDs_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> EventIDs_ = CommonFields.DefaultInts;

	public const int SecretIDsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_SecretIDs_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> SecretIDs_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int Poetry1StrKeyFieldNumber = 10;

	private string Poetry1StrKey_ = "";

	public const int Poetry2StrKeyFieldNumber = 11;

	private string Poetry2StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueManual> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueManualReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BackGroundImg
	{
		get
		{
			return BackGroundImg_;
		}
		set
		{
			BackGroundImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Portrait
	{
		get
		{
			return Portrait_;
		}
		set
		{
			Portrait_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MemberIDs => MemberIDs_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EventIDs => EventIDs_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SecretIDs => SecretIDs_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string Poetry1StrKey
	{
		get
		{
			return Poetry1StrKey_;
		}
		set
		{
			Poetry1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Poetry1 => ConfigDataUtils._0024MGb(Poetry1StrKey);

	[DebuggerNonUserCode]
	public string Poetry2StrKey
	{
		get
		{
			return Poetry2StrKey_;
		}
		set
		{
			Poetry2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Poetry2 => ConfigDataUtils._0024MGb(Poetry2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataCliqueManual()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueManual(ConfigDataCliqueManual _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		BackGroundImg_ = _1.BackGroundImg_;
		Portrait_ = _1.Portrait_;
		MemberIDs_ = _1.MemberIDs_.Clone();
		EventIDs_ = _1.EventIDs_.Clone();
		SecretIDs_ = _1.SecretIDs_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		Poetry1StrKey_ = _1.Poetry1StrKey_;
		Poetry2StrKey_ = _1.Poetry2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueManual Clone()
	{
		return new ConfigDataCliqueManual(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueManual);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueManual _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (BackGroundImg != _1.BackGroundImg)
		{
			return false;
		}
		if (Portrait != _1.Portrait)
		{
			return false;
		}
		if (!MemberIDs_.Equals(_1.MemberIDs_))
		{
			return false;
		}
		if (!EventIDs_.Equals(_1.EventIDs_))
		{
			return false;
		}
		if (!SecretIDs_.Equals(_1.SecretIDs_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (Poetry1StrKey != _1.Poetry1StrKey)
		{
			return false;
		}
		if (Poetry2StrKey != _1.Poetry2StrKey)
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (BackGroundImg.Length != 0)
		{
			num ^= BackGroundImg.GetHashCode();
		}
		if (Portrait.Length != 0)
		{
			num ^= Portrait.GetHashCode();
		}
		num ^= MemberIDs_.GetHashCode();
		num ^= EventIDs_.GetHashCode();
		num ^= SecretIDs_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (Poetry1StrKey.Length != 0)
		{
			num ^= Poetry1StrKey.GetHashCode();
		}
		if (Poetry2StrKey.Length != 0)
		{
			num ^= Poetry2StrKey.GetHashCode();
		}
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
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		if (BackGroundImg.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(BackGroundImg);
		}
		if (Portrait.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Portrait);
		}
		MemberIDs_.WriteTo(_1, _repeated_MemberIDs_codec);
		EventIDs_.WriteTo(_1, _repeated_EventIDs_codec);
		SecretIDs_.WriteTo(_1, _repeated_SecretIDs_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (Poetry1StrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(Poetry1StrKey);
		}
		if (Poetry2StrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Poetry2StrKey);
		}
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (BackGroundImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BackGroundImg);
		}
		if (Portrait.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Portrait);
		}
		num += MemberIDs_.CalculateSize(_repeated_MemberIDs_codec);
		num += EventIDs_.CalculateSize(_repeated_EventIDs_codec);
		num += SecretIDs_.CalculateSize(_repeated_SecretIDs_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (Poetry1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Poetry1StrKey);
		}
		if (Poetry2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Poetry2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueManual _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.BackGroundImg.Length != 0)
		{
			BackGroundImg = _1.BackGroundImg;
		}
		if (_1.Portrait.Length != 0)
		{
			Portrait = _1.Portrait;
		}
		if (MemberIDs_ == CommonFields.DefaultInts)
		{
			MemberIDs_ = CommonFields.TempInts;
			MemberIDs_.Add(_1.MemberIDs_);
			if (MemberIDs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MemberIDs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MemberIDs_.Add(_1.MemberIDs_);
		}
		if (EventIDs_ == CommonFields.DefaultInts)
		{
			EventIDs_ = CommonFields.TempInts;
			EventIDs_.Add(_1.EventIDs_);
			if (EventIDs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventIDs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventIDs_.Add(_1.EventIDs_);
		}
		if (SecretIDs_ == CommonFields.DefaultInts)
		{
			SecretIDs_ = CommonFields.TempInts;
			SecretIDs_.Add(_1.SecretIDs_);
			if (SecretIDs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SecretIDs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SecretIDs_.Add(_1.SecretIDs_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.Poetry1StrKey.Length != 0)
		{
			Poetry1StrKey = _1.Poetry1StrKey;
		}
		if (_1.Poetry2StrKey.Length != 0)
		{
			Poetry2StrKey = _1.Poetry2StrKey;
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
				Icon = string.Intern(_1.ReadString());
				break;
			case 34u:
				BackGroundImg = string.Intern(_1.ReadString());
				break;
			case 42u:
				Portrait = string.Intern(_1.ReadString());
				break;
			case 48u:
			case 50u:
				if (MemberIDs_ == CommonFields.DefaultInts)
				{
					MemberIDs_ = CommonFields.TempInts;
					MemberIDs_.AddEntriesFrom(_1, _repeated_MemberIDs_codec);
					if (MemberIDs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MemberIDs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MemberIDs_.AddEntriesFrom(_1, _repeated_MemberIDs_codec);
				}
				break;
			case 56u:
			case 58u:
				if (EventIDs_ == CommonFields.DefaultInts)
				{
					EventIDs_ = CommonFields.TempInts;
					EventIDs_.AddEntriesFrom(_1, _repeated_EventIDs_codec);
					if (EventIDs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventIDs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventIDs_.AddEntriesFrom(_1, _repeated_EventIDs_codec);
				}
				break;
			case 64u:
			case 66u:
				if (SecretIDs_ == CommonFields.DefaultInts)
				{
					SecretIDs_ = CommonFields.TempInts;
					SecretIDs_.AddEntriesFrom(_1, _repeated_SecretIDs_codec);
					if (SecretIDs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SecretIDs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SecretIDs_.AddEntriesFrom(_1, _repeated_SecretIDs_codec);
				}
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				Poetry1StrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				Poetry2StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
