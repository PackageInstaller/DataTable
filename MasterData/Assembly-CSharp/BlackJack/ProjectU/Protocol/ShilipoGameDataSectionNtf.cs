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
	public ShilipoGameDataSectionNtf(ShilipoGameDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Level_ = _1.Level_;
		Exp_ = _1.Exp_;
		HighestKillCount_ = _1.HighestKillCount_;
		GameCountToday_ = _1.GameCountToday_;
		GameInfoId_ = _1.GameInfoId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShilipoGameDataSectionNtf Clone()
	{
		return new ShilipoGameDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShilipoGameDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShilipoGameDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (HighestKillCount != _1.HighestKillCount)
		{
			return false;
		}
		if (GameCountToday != _1.GameCountToday)
		{
			return false;
		}
		if (GameInfoId != _1.GameInfoId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Exp);
		}
		if (HighestKillCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HighestKillCount);
		}
		if (GameCountToday != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GameCountToday);
		}
		if (GameInfoId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GameInfoId);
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
	public void MergeFrom(ShilipoGameDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
			}
			if (_1.HighestKillCount != 0)
			{
				HighestKillCount = _1.HighestKillCount;
			}
			if (_1.GameCountToday != 0)
			{
				GameCountToday = _1.GameCountToday;
			}
			if (_1.GameInfoId != 0)
			{
				GameInfoId = _1.GameInfoId;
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				Exp = _1.ReadInt32();
				break;
			case 32u:
				HighestKillCount = _1.ReadInt32();
				break;
			case 40u:
				GameCountToday = _1.ReadInt32();
				break;
			case 48u:
				GameInfoId = _1.ReadInt32();
				break;
			}
		}
	}
}
