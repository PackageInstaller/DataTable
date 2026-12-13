using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeEventCompleteInfo : IMessage<ConfigDataCliqueChallengeEventCompleteInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeEventCompleteInfo>, IDeepCloneable<ConfigDataCliqueChallengeEventCompleteInfo>
{
	private static readonly MessageParser<ConfigDataCliqueChallengeEventCompleteInfo> _parser = new MessageParser<ConfigDataCliqueChallengeEventCompleteInfo>(() => new ConfigDataCliqueChallengeEventCompleteInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CompleteTypeFieldNumber = 3;

	private CliqueChallengeEventCompleteType CompleteType_;

	public const int ParamListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ParamList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ParamList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeEventCompleteInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeEventCompleteInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public CliqueChallengeEventCompleteType CompleteType
	{
		get
		{
			return CompleteType_;
		}
		set
		{
			CompleteType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ParamList => ParamList_;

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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventCompleteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventCompleteInfo(ConfigDataCliqueChallengeEventCompleteInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CompleteType_ = _1.CompleteType_;
		ParamList_ = _1.ParamList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventCompleteInfo Clone()
	{
		return new ConfigDataCliqueChallengeEventCompleteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueChallengeEventCompleteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeEventCompleteInfo _1)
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
		if (CompleteType != _1.CompleteType)
		{
			return false;
		}
		if (!ParamList_.Equals(_1.ParamList_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (CompleteType != CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_None)
		{
			num ^= CompleteType.GetHashCode();
		}
		num ^= ParamList_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (CompleteType != CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CompleteType);
		}
		ParamList_.WriteTo(_1, _repeated_ParamList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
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
		if (CompleteType != CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CompleteType);
		}
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CompleteType != CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_None)
		{
			CompleteType = _1.CompleteType;
		}
		if (ParamList_ == CommonFields.DefaultInts)
		{
			ParamList_ = CommonFields.TempInts;
			ParamList_.Add(_1.ParamList_);
			if (ParamList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ParamList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ParamList_.Add(_1.ParamList_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				CompleteType_ = (CliqueChallengeEventCompleteType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ParamList_ == CommonFields.DefaultInts)
				{
					ParamList_ = CommonFields.TempInts;
					ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
					if (ParamList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ParamList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
