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
	public ConfigDataPeakArenaRobotCharacterInfo(ConfigDataPeakArenaRobotCharacterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Foramtion_ = _1.Foramtion_;
		Level_ = _1.Level_;
		CharacterIds_ = _1.CharacterIds_.Clone();
		Grade_ = _1.Grade_;
		Star_ = _1.Star_;
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRobotCharacterInfo Clone()
	{
		return new ConfigDataPeakArenaRobotCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaRobotCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaRobotCharacterInfo _1)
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
		if (Foramtion != _1.Foramtion)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!CharacterIds_.Equals(_1.CharacterIds_))
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		if (Score != _1.Score)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Foramtion != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Foramtion);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Level);
		}
		CharacterIds_.WriteTo(_1, _repeated_CharacterIds_codec);
		if (Grade != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Grade);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Star);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Score);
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
	public void MergeFrom(ConfigDataPeakArenaRobotCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Foramtion != 0)
		{
			Foramtion = _1.Foramtion;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (CharacterIds_ == CommonFields.DefaultInts)
		{
			CharacterIds_ = CommonFields.TempInts;
			CharacterIds_.Add(_1.CharacterIds_);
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
			CharacterIds_.Add(_1.CharacterIds_);
		}
		if (_1.Grade != 0)
		{
			Grade = _1.Grade;
		}
		if (_1.Star != 0)
		{
			Star = _1.Star;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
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
				Foramtion = _1.ReadInt32();
				break;
			case 32u:
				Level = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (CharacterIds_ == CommonFields.DefaultInts)
				{
					CharacterIds_ = CommonFields.TempInts;
					CharacterIds_.AddEntriesFrom(_1, _repeated_CharacterIds_codec);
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
					CharacterIds_.AddEntriesFrom(_1, _repeated_CharacterIds_codec);
				}
				break;
			case 48u:
				Grade = _1.ReadInt32();
				break;
			case 56u:
				Star = _1.ReadInt32();
				break;
			case 64u:
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
