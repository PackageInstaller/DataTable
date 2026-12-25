using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterFettersGroupInfo : IMessage<ConfigDataCharacterFettersGroupInfo>, IMessage, IEquatable<ConfigDataCharacterFettersGroupInfo>, IDeepCloneable<ConfigDataCharacterFettersGroupInfo>
{
	private static readonly MessageParser<ConfigDataCharacterFettersGroupInfo> _parser = new MessageParser<ConfigDataCharacterFettersGroupInfo>(() => new ConfigDataCharacterFettersGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharactersFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Characters_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Characters_ = CommonFields.DefaultInts;

	public const int ConditionInfoFieldNumber = 4;

	private static readonly FieldCodec<FettersConditionInfo> _repeated_ConditionInfo_codec = FieldCodec.ForMessage(34u, FettersConditionInfo.Parser);

	private RepeatedField<FettersConditionInfo> ConditionInfo_ = CommonFields.DefaultFettersConditionInfos;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	public const int GroupPoetryStrKeyFieldNumber = 7;

	private string GroupPoetryStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterFettersGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterFettersGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Characters => Characters_;

	[DebuggerNonUserCode]
	public RepeatedField<FettersConditionInfo> ConditionInfo => ConditionInfo_;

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
	public string GroupPoetryStrKey
	{
		get
		{
			return GroupPoetryStrKey_;
		}
		set
		{
			GroupPoetryStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GroupPoetry => ConfigDataUtils._0024Shb(GroupPoetryStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterFettersGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFettersGroupInfo(ConfigDataCharacterFettersGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Characters_ = p1.Characters_.Clone();
		ConditionInfo_ = p1.ConditionInfo_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		GroupPoetryStrKey_ = p1.GroupPoetryStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterFettersGroupInfo Clone()
	{
		return new ConfigDataCharacterFettersGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterFettersGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterFettersGroupInfo p1)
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
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (!ConditionInfo_.Equals(p1.ConditionInfo_))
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
		if (GroupPoetryStrKey != p1.GroupPoetryStrKey)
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
		num ^= Characters_.GetHashCode();
		num ^= ConditionInfo_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (GroupPoetryStrKey.Length != 0)
		{
			num ^= GroupPoetryStrKey.GetHashCode();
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
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		ConditionInfo_.WriteTo(p1, _repeated_ConditionInfo_codec);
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
		if (GroupPoetryStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(GroupPoetryStrKey);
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
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		num += ConditionInfo_.CalculateSize(_repeated_ConditionInfo_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (GroupPoetryStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GroupPoetryStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterFettersGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Characters_ == CommonFields.DefaultInts)
		{
			Characters_ = CommonFields.TempInts;
			Characters_.Add(p1.Characters_);
			if (Characters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Characters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Characters_.Add(p1.Characters_);
		}
		if (ConditionInfo_ == CommonFields.DefaultFettersConditionInfos)
		{
			ConditionInfo_ = CommonFields.TempFettersConditionInfos;
			ConditionInfo_.Add(p1.ConditionInfo_);
			if (ConditionInfo_.Count != 0)
			{
				CommonFields.TempFettersConditionInfos = new RepeatedField<FettersConditionInfo>();
			}
			else
			{
				ConditionInfo_ = CommonFields.DefaultFettersConditionInfos;
			}
		}
		else
		{
			ConditionInfo_.Add(p1.ConditionInfo_);
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.GroupPoetryStrKey.Length != 0)
		{
			GroupPoetryStrKey = p1.GroupPoetryStrKey;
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
				if (Characters_ == CommonFields.DefaultInts)
				{
					Characters_ = CommonFields.TempInts;
					Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
					if (Characters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Characters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				}
				break;
			case 34u:
				if (ConditionInfo_ == CommonFields.DefaultFettersConditionInfos)
				{
					ConditionInfo_ = CommonFields.TempFettersConditionInfos;
					ConditionInfo_.AddEntriesFrom(p1, _repeated_ConditionInfo_codec);
					if (ConditionInfo_.Count != 0)
					{
						CommonFields.TempFettersConditionInfos = new RepeatedField<FettersConditionInfo>();
					}
					else
					{
						ConditionInfo_ = CommonFields.DefaultFettersConditionInfos;
					}
				}
				else
				{
					ConditionInfo_.AddEntriesFrom(p1, _repeated_ConditionInfo_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				GroupPoetryStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
