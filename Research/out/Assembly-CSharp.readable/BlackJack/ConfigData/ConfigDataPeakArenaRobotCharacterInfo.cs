using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaRobotCharacterInfo : IMessage<ConfigDataPeakArenaRobotCharacterInfo>, IMessage, IEquatable<ConfigDataPeakArenaRobotCharacterInfo>, IDeepCloneable<ConfigDataPeakArenaRobotCharacterInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaRobotCharacterInfo> _parser = new MessageParser<ConfigDataPeakArenaRobotCharacterInfo>(() => new ConfigDataPeakArenaRobotCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ForamtionFieldNumber = 3;

	private int Foramtion_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int CharacterIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CharacterIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> CharacterIds_ = CommonFields.DefaultInts;

	public const int GradeFieldNumber = 6;

	private int Grade_;

	public const int StarFieldNumber = 7;

	private int Star_;

	public const int ScoreFieldNumber = 8;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaRobotCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaRobotCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Foramtion
	{
		get
		{
			return Foramtion_;
		}
		set
		{
			Foramtion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharacterIds => CharacterIds_;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRobotCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRobotCharacterInfo(ConfigDataPeakArenaRobotCharacterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Foramtion_ = p1.Foramtion_;
		Level_ = p1.Level_;
		CharacterIds_ = p1.CharacterIds_.Clone();
		Grade_ = p1.Grade_;
		Star_ = p1.Star_;
		Score_ = p1.Score_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRobotCharacterInfo Clone()
	{
		return new ConfigDataPeakArenaRobotCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaRobotCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaRobotCharacterInfo p1)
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
		if (Foramtion != p1.Foramtion)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!CharacterIds_.Equals(p1.CharacterIds_))
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (Score != p1.Score)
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
		if (Foramtion != 0)
		{
			num ^= Foramtion.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= CharacterIds_.GetHashCode();
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (Foramtion != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Foramtion);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		CharacterIds_.WriteTo(p1, _repeated_CharacterIds_codec);
		if (Grade != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Grade);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Star);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Score);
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
		if (Foramtion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Foramtion);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += CharacterIds_.CalculateSize(_repeated_CharacterIds_codec);
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaRobotCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Foramtion != 0)
		{
			Foramtion = p1.Foramtion;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (CharacterIds_ == CommonFields.DefaultInts)
		{
			CharacterIds_ = CommonFields.TempInts;
			CharacterIds_.Add(p1.CharacterIds_);
			if (CharacterIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterIds_.Add(p1.CharacterIds_);
		}
		if (p1.Grade != 0)
		{
			Grade = p1.Grade;
		}
		if (p1.Star != 0)
		{
			Star = p1.Star;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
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
				Foramtion = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (CharacterIds_ == CommonFields.DefaultInts)
				{
					CharacterIds_ = CommonFields.TempInts;
					CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
					if (CharacterIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterIds_.AddEntriesFrom(p1, _repeated_CharacterIds_codec);
				}
				break;
			case 48u:
				Grade = p1.ReadInt32();
				break;
			case 56u:
				Star = p1.ReadInt32();
				break;
			case 64u:
				Score = p1.ReadInt32();
				break;
			}
		}
	}
}
