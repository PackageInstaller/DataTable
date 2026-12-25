using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldCommanderEffectGroupInfo : IMessage<ConfigDataMajorBattleFieldCommanderEffectGroupInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldCommanderEffectGroupInfo>, IDeepCloneable<ConfigDataMajorBattleFieldCommanderEffectGroupInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldCommanderEffectGroupInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldCommanderEffectGroupInfo>(() => new ConfigDataMajorBattleFieldCommanderEffectGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int CareerFieldNumber = 4;

	private CareerType Career_;

	public const int EffectIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EffectIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EffectIds_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldCommanderEffectGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldCommanderEffectGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CareerType Career
	{
		get
		{
			return Career_;
		}
		set
		{
			Career_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectIds => EffectIds_;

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
	public ConfigDataMajorBattleFieldCommanderEffectGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldCommanderEffectGroupInfo(ConfigDataMajorBattleFieldCommanderEffectGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		Career_ = p1.Career_;
		EffectIds_ = p1.EffectIds_.Clone();
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldCommanderEffectGroupInfo Clone()
	{
		return new ConfigDataMajorBattleFieldCommanderEffectGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldCommanderEffectGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldCommanderEffectGroupInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (Career != p1.Career)
		{
			return false;
		}
		if (!EffectIds_.Equals(p1.EffectIds_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			num ^= Career.GetHashCode();
		}
		num ^= EffectIds_.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Career);
		}
		EffectIds_.WriteTo(p1, _repeated_EffectIds_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (Career != CareerType.CareerType_Swordsman)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Career);
		}
		num += EffectIds_.CalculateSize(_repeated_EffectIds_codec);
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
	public void MergeFrom(ConfigDataMajorBattleFieldCommanderEffectGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (p1.Career != CareerType.CareerType_Swordsman)
		{
			Career = p1.Career;
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(p1.EffectIds_);
			if (EffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectIds_.Add(p1.EffectIds_);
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
				GroupId = p1.ReadInt32();
				break;
			case 32u:
				Career_ = (CareerType)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
					if (EffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
				}
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
