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

	public string Name => ConfigDataUtils._0024Shb(NameLocKey);

	[DebuggerNonUserCode]
	public ConfigDataMusicalSongInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalSongInfo(ConfigDataMusicalSongInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SongType_ = p1.SongType_;
		BPM_ = p1.BPM_;
		Difficulty_ = p1.Difficulty_;
		Speed_ = p1.Speed_;
		MusicRes_ = p1.MusicRes_;
		NotesRes_ = p1.NotesRes_;
		HighestScore_ = p1.HighestScore_;
		DropReward_ = p1.DropReward_;
		IsFree_ = p1.IsFree_;
		SoundEffectID_ = p1.SoundEffectID_;
		NameLocKey_ = p1.NameLocKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMusicalSongInfo Clone()
	{
		return new ConfigDataMusicalSongInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMusicalSongInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMusicalSongInfo p1)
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
		if (SongType != p1.SongType)
		{
			return false;
		}
		if (BPM != p1.BPM)
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (Speed != p1.Speed)
		{
			return false;
		}
		if (MusicRes != p1.MusicRes)
		{
			return false;
		}
		if (NotesRes != p1.NotesRes)
		{
			return false;
		}
		if (HighestScore != p1.HighestScore)
		{
			return false;
		}
		if (DropReward != p1.DropReward)
		{
			return false;
		}
		if (IsFree != p1.IsFree)
		{
			return false;
		}
		if (SoundEffectID != p1.SoundEffectID)
		{
			return false;
		}
		if (NameLocKey != p1.NameLocKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (SongType != MusicalSongType.MusicalSongType_ChengZhenFengQing)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)SongType);
		}
		if (BPM != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BPM);
		}
		if (Difficulty != MusicalDifficultyType.MusicalDifficultyType_Easy)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Difficulty);
		}
		if (Speed != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Speed);
		}
		if (MusicRes.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(MusicRes);
		}
		if (NotesRes.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(NotesRes);
		}
		if (HighestScore != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(HighestScore);
		}
		if (DropReward != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DropReward);
		}
		if (IsFree)
		{
			p1.WriteRawTag(88);
			p1.WriteBool(IsFree);
		}
		if (SoundEffectID != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SoundEffectID);
		}
		if (NameLocKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameLocKey);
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
	public void MergeFrom(ConfigDataMusicalSongInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SongType != MusicalSongType.MusicalSongType_ChengZhenFengQing)
			{
				SongType = p1.SongType;
			}
			if (p1.BPM != 0)
			{
				BPM = p1.BPM;
			}
			if (p1.Difficulty != MusicalDifficultyType.MusicalDifficultyType_Easy)
			{
				Difficulty = p1.Difficulty;
			}
			if (p1.Speed != 0)
			{
				Speed = p1.Speed;
			}
			if (p1.MusicRes.Length != 0)
			{
				MusicRes = p1.MusicRes;
			}
			if (p1.NotesRes.Length != 0)
			{
				NotesRes = p1.NotesRes;
			}
			if (p1.HighestScore != 0)
			{
				HighestScore = p1.HighestScore;
			}
			if (p1.DropReward != 0)
			{
				DropReward = p1.DropReward;
			}
			if (p1.IsFree)
			{
				IsFree = p1.IsFree;
			}
			if (p1.SoundEffectID != 0)
			{
				SoundEffectID = p1.SoundEffectID;
			}
			if (p1.NameLocKey.Length != 0)
			{
				NameLocKey = p1.NameLocKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				SongType_ = (MusicalSongType)p1.ReadEnum();
				break;
			case 32u:
				BPM = p1.ReadInt32();
				break;
			case 40u:
				Difficulty_ = (MusicalDifficultyType)p1.ReadEnum();
				break;
			case 48u:
				Speed = p1.ReadInt32();
				break;
			case 58u:
				MusicRes = string.Intern(p1.ReadString());
				break;
			case 66u:
				NotesRes = string.Intern(p1.ReadString());
				break;
			case 72u:
				HighestScore = p1.ReadInt32();
				break;
			case 80u:
				DropReward = p1.ReadInt32();
				break;
			case 88u:
				IsFree = p1.ReadBool();
				break;
			case 96u:
				SoundEffectID = p1.ReadInt32();
				break;
			case 106u:
				NameLocKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
