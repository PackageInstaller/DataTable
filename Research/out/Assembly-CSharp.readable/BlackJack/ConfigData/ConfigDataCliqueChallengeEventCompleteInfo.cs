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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventCompleteInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventCompleteInfo(ConfigDataCliqueChallengeEventCompleteInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CompleteType_ = p1.CompleteType_;
		ParamList_ = p1.ParamList_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeEventCompleteInfo Clone()
	{
		return new ConfigDataCliqueChallengeEventCompleteInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueChallengeEventCompleteInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeEventCompleteInfo p1)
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
		if (CompleteType != p1.CompleteType)
		{
			return false;
		}
		if (!ParamList_.Equals(p1.ParamList_))
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CompleteType != CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CompleteType);
		}
		ParamList_.WriteTo(p1, _repeated_ParamList_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
		}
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
	public void MergeFrom(ConfigDataCliqueChallengeEventCompleteInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CompleteType != CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_None)
		{
			CompleteType = p1.CompleteType;
		}
		if (ParamList_ == CommonFields.DefaultInts)
		{
			ParamList_ = CommonFields.TempInts;
			ParamList_.Add(p1.ParamList_);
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
			ParamList_.Add(p1.ParamList_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				CompleteType_ = (CliqueChallengeEventCompleteType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (ParamList_ == CommonFields.DefaultInts)
				{
					ParamList_ = CommonFields.TempInts;
					ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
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
					ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
