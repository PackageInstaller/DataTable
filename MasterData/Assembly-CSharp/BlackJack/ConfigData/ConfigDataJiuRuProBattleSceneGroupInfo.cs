using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProBattleSceneGroupInfo : IMessage<ConfigDataJiuRuProBattleSceneGroupInfo>, IMessage, IEquatable<ConfigDataJiuRuProBattleSceneGroupInfo>, IDeepCloneable<ConfigDataJiuRuProBattleSceneGroupInfo>
{
	private static readonly MessageParser<ConfigDataJiuRuProBattleSceneGroupInfo> _parser = new MessageParser<ConfigDataJiuRuProBattleSceneGroupInfo>(() => new ConfigDataJiuRuProBattleSceneGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int MinLevelFieldNumber = 4;

	private int MinLevel_;

	public const int MaxLevelFieldNumber = 5;

	private int MaxLevel_;

	public const int LevelIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_LevelIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> LevelIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProBattleSceneGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProBattleSceneGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinLevel
	{
		get
		{
			return MinLevel_;
		}
		set
		{
			MinLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxLevel
	{
		get
		{
			return MaxLevel_;
		}
		set
		{
			MaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIds => LevelIds_;

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProBattleSceneGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProBattleSceneGroupInfo(ConfigDataJiuRuProBattleSceneGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		MinLevel_ = p1.MinLevel_;
		MaxLevel_ = p1.MaxLevel_;
		LevelIds_ = p1.LevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProBattleSceneGroupInfo Clone()
	{
		return new ConfigDataJiuRuProBattleSceneGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProBattleSceneGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProBattleSceneGroupInfo p1)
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
		if (MinLevel != p1.MinLevel)
		{
			return false;
		}
		if (MaxLevel != p1.MaxLevel)
		{
			return false;
		}
		if (!LevelIds_.Equals(p1.LevelIds_))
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
		if (MinLevel != 0)
		{
			num ^= MinLevel.GetHashCode();
		}
		if (MaxLevel != 0)
		{
			num ^= MaxLevel.GetHashCode();
		}
		num ^= LevelIds_.GetHashCode();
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
		if (MinLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MinLevel);
		}
		if (MaxLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxLevel);
		}
		LevelIds_.WriteTo(p1, _repeated_LevelIds_codec);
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
		if (MinLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinLevel);
		}
		if (MaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		num += LevelIds_.CalculateSize(_repeated_LevelIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProBattleSceneGroupInfo p1)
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
		if (p1.MinLevel != 0)
		{
			MinLevel = p1.MinLevel;
		}
		if (p1.MaxLevel != 0)
		{
			MaxLevel = p1.MaxLevel;
		}
		if (LevelIds_ == CommonFields.DefaultInts)
		{
			LevelIds_ = CommonFields.TempInts;
			LevelIds_.Add(p1.LevelIds_);
			if (LevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LevelIds_.Add(p1.LevelIds_);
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
				MinLevel = p1.ReadInt32();
				break;
			case 40u:
				MaxLevel = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (LevelIds_ == CommonFields.DefaultInts)
				{
					LevelIds_ = CommonFields.TempInts;
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
					if (LevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LevelIds_.AddEntriesFrom(p1, _repeated_LevelIds_codec);
				}
				break;
			}
		}
	}
}
