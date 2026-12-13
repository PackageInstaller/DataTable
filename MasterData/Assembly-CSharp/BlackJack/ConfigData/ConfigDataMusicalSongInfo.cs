using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMusicalSongInfo : IMessage<ConfigDataMusicalSongInfo>, IMessage, IEquatable<ConfigDataMusicalSongInfo>, IDeepCloneable<ConfigDataMusicalSongInfo>
{
	private static readonly MessageParser<ConfigDataMusicalSongInfo> _parser = new MessageParser<ConfigDataMusicalSongInfo>(() => new ConfigDataMusicalSongInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SongTypeFieldNumber = 3;

	private MusicalSongType SongType_;

	public const int BPMFieldNumber = 4;

	private int BPM_;

	public const int DifficultyFieldNumber = 5;

	private MusicalDifficultyType Difficulty_;

	public const int SpeedFieldNumber = 6;

	private int Speed_;

	public const int MusicResFieldNumber = 7;

	private string MusicRes_ = "";

	public const int NotesResFieldNumber = 8;

	private string NotesRes_ = "";

	public const int HighestScoreFieldNumber = 9;

	private int HighestScore_;

	public const int DropRewardFieldNumber = 10;

	private int DropReward_;

	public const int IsFreeFieldNumber = 11;

	private bool IsFree_;

	public const int SoundEffectIDFieldNumber = 12;

	private int SoundEffectID_;

	public const int NameLocKeyFieldNumber = 13;

	private string NameLocKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMusicalSongInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMusicalSongInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MusicalSongType SongType
	{
		get
		{
			return SongType_;
		}
		set
		{
			SongType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BPM
	{
		get
		{
			return BPM_;
		}
		set
		{
			BPM_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MusicalDifficultyType Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Speed
	{
		get
		{
			return Speed_;
		}
		set
		{
			Speed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MusicRes
	{
		get
		{
			return MusicRes_;
		}
		set
		{
			MusicRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NotesRes
	{
		get
		{
			return NotesRes_;
		}
		set
		{
			NotesRes_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int HighestScore
	{
		get
		{
			return HighestScore_;
		}
		set
		{
			HighestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropReward
	{
		get
		{
			return DropReward_;
		}
		set
		{
			DropReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsFree
	{
		get
		{
			return IsFree_;
		}
		set
		{
			IsFree_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SoundEffectID
	{
		get
		{
			return SoundEffectID_;
		}
		set
		{
			SoundEffectID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameLocKey
	{
		get
		{
			return NameLocKey_;
		}
		set
		{
			NameLocKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameLocKey);

	[DebuggerNonUserCode]
	public ConfigDataMusicalSongInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalSongInfo(ConfigDataMusicalSongInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SongType_ = _1.SongType_;
		BPM_ = _1.BPM_;
		Difficulty_ = _1.Difficulty_;
		Speed_ = _1.Speed_;
		MusicRes_ = _1.MusicRes_;
		NotesRes_ = _1.NotesRes_;
		HighestScore_ = _1.HighestScore_;
		DropReward_ = _1.DropReward_;
		IsFree_ = _1.IsFree_;
		SoundEffectID_ = _1.SoundEffectID_;
		NameLocKey_ = _1.NameLocKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalSongInfo Clone()
	{
		return new ConfigDataMusicalSongInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMusicalSongInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalSongInfo _1)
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
		if (SongType != _1.SongType)
		{
			return false;
		}
		if (BPM != _1.BPM)
		{
			return false;
		}
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (Speed != _1.Speed)
		{
			return false;
		}
		if (MusicRes != _1.MusicRes)
		{
			return false;
		}
		if (NotesRes != _1.NotesRes)
		{
			return false;
		}
		if (HighestScore != _1.HighestScore)
		{
			return false;
		}
		if (DropReward != _1.DropReward)
		{
			return false;
		}
		if (IsFree != _1.IsFree)
		{
			return false;
		}
		if (SoundEffectID != _1.SoundEffectID)
		{
			return false;
		}
		if (NameLocKey != _1.NameLocKey)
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
		if (SongType != MusicalSongType.MusicalSongType_ChengZhenFengQing)
		{
			num ^= SongType.GetHashCode();
		}
		if (BPM != 0)
		{
			num ^= BPM.GetHashCode();
		}
		if (Difficulty != MusicalDifficultyType.MusicalDifficultyType_Easy)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (Speed != 0)
		{
			num ^= Speed.GetHashCode();
		}
		if (MusicRes.Length != 0)
		{
			num ^= MusicRes.GetHashCode();
		}
		if (NotesRes.Length != 0)
		{
			num ^= NotesRes.GetHashCode();
		}
		if (HighestScore != 0)
		{
			num ^= HighestScore.GetHashCode();
		}
		if (DropReward != 0)
		{
			num ^= DropReward.GetHashCode();
		}
		if (IsFree)
		{
			num ^= IsFree.GetHashCode();
		}
		if (SoundEffectID != 0)
		{
			num ^= SoundEffectID.GetHashCode();
		}
		if (NameLocKey.Length != 0)
		{
			num ^= NameLocKey.GetHashCode();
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
		if (SongType != MusicalSongType.MusicalSongType_ChengZhenFengQing)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SongType);
		}
		if (BPM != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BPM);
		}
		if (Difficulty != MusicalDifficultyType.MusicalDifficultyType_Easy)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Difficulty);
		}
		if (Speed != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Speed);
		}
		if (MusicRes.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(MusicRes);
		}
		if (NotesRes.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(NotesRes);
		}
		if (HighestScore != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(HighestScore);
		}
		if (DropReward != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DropReward);
		}
		if (IsFree)
		{
			_1.WriteRawTag(88);
			_1.WriteBool(IsFree);
		}
		if (SoundEffectID != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SoundEffectID);
		}
		if (NameLocKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameLocKey);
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
		if (SongType != MusicalSongType.MusicalSongType_ChengZhenFengQing)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SongType);
		}
		if (BPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BPM);
		}
		if (Difficulty != MusicalDifficultyType.MusicalDifficultyType_Easy)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Difficulty);
		}
		if (Speed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Speed);
		}
		if (MusicRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MusicRes);
		}
		if (NotesRes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NotesRes);
		}
		if (HighestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestScore);
		}
		if (DropReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward);
		}
		if (IsFree)
		{
			num += 2;
		}
		if (SoundEffectID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoundEffectID);
		}
		if (NameLocKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameLocKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMusicalSongInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SongType != MusicalSongType.MusicalSongType_ChengZhenFengQing)
			{
				SongType = _1.SongType;
			}
			if (_1.BPM != 0)
			{
				BPM = _1.BPM;
			}
			if (_1.Difficulty != MusicalDifficultyType.MusicalDifficultyType_Easy)
			{
				Difficulty = _1.Difficulty;
			}
			if (_1.Speed != 0)
			{
				Speed = _1.Speed;
			}
			if (_1.MusicRes.Length != 0)
			{
				MusicRes = _1.MusicRes;
			}
			if (_1.NotesRes.Length != 0)
			{
				NotesRes = _1.NotesRes;
			}
			if (_1.HighestScore != 0)
			{
				HighestScore = _1.HighestScore;
			}
			if (_1.DropReward != 0)
			{
				DropReward = _1.DropReward;
			}
			if (_1.IsFree)
			{
				IsFree = _1.IsFree;
			}
			if (_1.SoundEffectID != 0)
			{
				SoundEffectID = _1.SoundEffectID;
			}
			if (_1.NameLocKey.Length != 0)
			{
				NameLocKey = _1.NameLocKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				SongType_ = (MusicalSongType)_1.ReadEnum();
				break;
			case 32u:
				BPM = _1.ReadInt32();
				break;
			case 40u:
				Difficulty_ = (MusicalDifficultyType)_1.ReadEnum();
				break;
			case 48u:
				Speed = _1.ReadInt32();
				break;
			case 58u:
				MusicRes = string.Intern(_1.ReadString());
				break;
			case 66u:
				NotesRes = string.Intern(_1.ReadString());
				break;
			case 72u:
				HighestScore = _1.ReadInt32();
				break;
			case 80u:
				DropReward = _1.ReadInt32();
				break;
			case 88u:
				IsFree = _1.ReadBool();
				break;
			case 96u:
				SoundEffectID = _1.ReadInt32();
				break;
			case 106u:
				NameLocKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
