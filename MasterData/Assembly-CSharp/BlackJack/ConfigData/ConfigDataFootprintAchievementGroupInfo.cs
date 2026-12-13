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
	public ConfigDataFootprintAchievementGroupInfo(ConfigDataFootprintAchievementGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		Achievements_ = _1.Achievements_.Clone();
		CharacterLevel_ = _1.CharacterLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFootprintAchievementGroupInfo Clone()
	{
		return new ConfigDataFootprintAchievementGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFootprintAchievementGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFootprintAchievementGroupInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (!Achievements_.Equals(_1.Achievements_))
		{
			return false;
		}
		if (CharacterLevel != _1.CharacterLevel)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		Achievements_.WriteTo(_1, _repeated_Achievements_codec);
		if (CharacterLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharacterLevel);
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
	public void MergeFrom(ConfigDataFootprintAchievementGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Name.Length != 0)
		{
			Name = _1.Name;
		}
		if (Achievements_ == CommonFields.DefaultInts)
		{
			Achievements_ = CommonFields.TempInts;
			Achievements_.Add(_1.Achievements_);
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
			Achievements_.Add(_1.Achievements_);
		}
		if (_1.CharacterLevel != 0)
		{
			CharacterLevel = _1.CharacterLevel;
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
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
			case 34u:
				if (Achievements_ == CommonFields.DefaultInts)
				{
					Achievements_ = CommonFields.TempInts;
					Achievements_.AddEntriesFrom(_1, _repeated_Achievements_codec);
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
					Achievements_.AddEntriesFrom(_1, _repeated_Achievements_codec);
				}
				break;
			case 40u:
				CharacterLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
