using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFootprintAchievementGroupInfo : IMessage<ConfigDataFootprintAchievementGroupInfo>, IMessage, IEquatable<ConfigDataFootprintAchievementGroupInfo>, IDeepCloneable<ConfigDataFootprintAchievementGroupInfo>
{
	private static readonly MessageParser<ConfigDataFootprintAchievementGroupInfo> _parser = new MessageParser<ConfigDataFootprintAchievementGroupInfo>(() => new ConfigDataFootprintAchievementGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int AchievementsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Achievements_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Achievements_ = CommonFields.DefaultInts;

	public const int CharacterLevelFieldNumber = 5;

	private int CharacterLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFootprintAchievementGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFootprintAchievementGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Achievements => Achievements_;

	[DebuggerNonUserCode]
	public int CharacterLevel
	{
		get
		{
			return CharacterLevel_;
		}
		set
		{
			CharacterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFootprintAchievementGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFootprintAchievementGroupInfo(ConfigDataFootprintAchievementGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		Achievements_ = p1.Achievements_.Clone();
		CharacterLevel_ = p1.CharacterLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFootprintAchievementGroupInfo Clone()
	{
		return new ConfigDataFootprintAchievementGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFootprintAchievementGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFootprintAchievementGroupInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (!Achievements_.Equals(p1.Achievements_))
		{
			return false;
		}
		if (CharacterLevel != p1.CharacterLevel)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= Achievements_.GetHashCode();
		if (CharacterLevel != 0)
		{
			num ^= CharacterLevel.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		Achievements_.WriteTo(p1, _repeated_Achievements_codec);
		if (CharacterLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CharacterLevel);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += Achievements_.CalculateSize(_repeated_Achievements_codec);
		if (CharacterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFootprintAchievementGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (Achievements_ == CommonFields.DefaultInts)
		{
			Achievements_ = CommonFields.TempInts;
			Achievements_.Add(p1.Achievements_);
			if (Achievements_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Achievements_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Achievements_.Add(p1.Achievements_);
		}
		if (p1.CharacterLevel != 0)
		{
			CharacterLevel = p1.CharacterLevel;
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
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
			case 34u:
				if (Achievements_ == CommonFields.DefaultInts)
				{
					Achievements_ = CommonFields.TempInts;
					Achievements_.AddEntriesFrom(p1, _repeated_Achievements_codec);
					if (Achievements_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Achievements_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Achievements_.AddEntriesFrom(p1, _repeated_Achievements_codec);
				}
				break;
			case 40u:
				CharacterLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
