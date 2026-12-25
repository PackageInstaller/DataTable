using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShilipoGameDataSectionNtf : IMessage<ShilipoGameDataSectionNtf>, IMessage, IEquatable<ShilipoGameDataSectionNtf>, IDeepCloneable<ShilipoGameDataSectionNtf>
{
	private static readonly MessageParser<ShilipoGameDataSectionNtf> _parser = new MessageParser<ShilipoGameDataSectionNtf>(() => new ShilipoGameDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int HighestKillCountFieldNumber = 4;

	private int HighestKillCount_;

	public const int GameCountTodayFieldNumber = 5;

	private int GameCountToday_;

	public const int GameInfoIdFieldNumber = 6;

	private int GameInfoId_;

	[DebuggerNonUserCode]
	public static MessageParser<ShilipoGameDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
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
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighestKillCount
	{
		get
		{
			return HighestKillCount_;
		}
		set
		{
			HighestKillCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameCountToday
	{
		get
		{
			return GameCountToday_;
		}
		set
		{
			GameCountToday_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameInfoId
	{
		get
		{
			return GameInfoId_;
		}
		set
		{
			GameInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ShilipoGameDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ShilipoGameDataSectionNtf(ShilipoGameDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		HighestKillCount_ = p1.HighestKillCount_;
		GameCountToday_ = p1.GameCountToday_;
		GameInfoId_ = p1.GameInfoId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShilipoGameDataSectionNtf Clone()
	{
		return new ShilipoGameDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ShilipoGameDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShilipoGameDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (HighestKillCount != p1.HighestKillCount)
		{
			return false;
		}
		if (GameCountToday != p1.GameCountToday)
		{
			return false;
		}
		if (GameInfoId != p1.GameInfoId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (HighestKillCount != 0)
		{
			num ^= HighestKillCount.GetHashCode();
		}
		if (GameCountToday != 0)
		{
			num ^= GameCountToday.GetHashCode();
		}
		if (GameInfoId != 0)
		{
			num ^= GameInfoId.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Exp);
		}
		if (HighestKillCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HighestKillCount);
		}
		if (GameCountToday != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GameCountToday);
		}
		if (GameInfoId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GameInfoId);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (HighestKillCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestKillCount);
		}
		if (GameCountToday != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameCountToday);
		}
		if (GameInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameInfoId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShilipoGameDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
			}
			if (p1.HighestKillCount != 0)
			{
				HighestKillCount = p1.HighestKillCount;
			}
			if (p1.GameCountToday != 0)
			{
				GameCountToday = p1.GameCountToday;
			}
			if (p1.GameInfoId != 0)
			{
				GameInfoId = p1.GameInfoId;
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				Exp = p1.ReadInt32();
				break;
			case 32u:
				HighestKillCount = p1.ReadInt32();
				break;
			case 40u:
				GameCountToday = p1.ReadInt32();
				break;
			case 48u:
				GameInfoId = p1.ReadInt32();
				break;
			}
		}
	}
}
