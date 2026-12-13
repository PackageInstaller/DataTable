using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMusicGameSongInfo : IMessage<ProMusicGameSongInfo>, IMessage, IEquatable<ProMusicGameSongInfo>, IDeepCloneable<ProMusicGameSongInfo>
{
	private static readonly MessageParser<ProMusicGameSongInfo> _parser = new MessageParser<ProMusicGameSongInfo>(() => new ProMusicGameSongInfo());

	private UnknownFieldSet _unknownFields;

	public const int SongIdFieldNumber = 1;

	private int SongId_;

	public const int CurrScoreFieldNumber = 2;

	private int CurrScore_;

	public const int HighestScoreFieldNumber = 3;

	private int HighestScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMusicGameSongInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(283);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SongId
	{
		get
		{
			return SongId_;
		}
		set
		{
			SongId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrScore
	{
		get
		{
			return CurrScore_;
		}
		set
		{
			CurrScore_ = value;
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
	public ProMusicGameSongInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMusicGameSongInfo(ProMusicGameSongInfo _1)
		: this()
	{
		SongId_ = _1.SongId_;
		CurrScore_ = _1.CurrScore_;
		HighestScore_ = _1.HighestScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMusicGameSongInfo Clone()
	{
		return new ProMusicGameSongInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMusicGameSongInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMusicGameSongInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SongId != _1.SongId)
		{
			return false;
		}
		if (CurrScore != _1.CurrScore)
		{
			return false;
		}
		if (HighestScore != _1.HighestScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SongId != 0)
		{
			num ^= SongId.GetHashCode();
		}
		if (CurrScore != 0)
		{
			num ^= CurrScore.GetHashCode();
		}
		if (HighestScore != 0)
		{
			num ^= HighestScore.GetHashCode();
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
		if (SongId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SongId);
		}
		if (CurrScore != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CurrScore);
		}
		if (HighestScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HighestScore);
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
		if (SongId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SongId);
		}
		if (CurrScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrScore);
		}
		if (HighestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMusicGameSongInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SongId != 0)
			{
				SongId = _1.SongId;
			}
			if (_1.CurrScore != 0)
			{
				CurrScore = _1.CurrScore;
			}
			if (_1.HighestScore != 0)
			{
				HighestScore = _1.HighestScore;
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
				SongId = _1.ReadInt32();
				break;
			case 16u:
				CurrScore = _1.ReadInt32();
				break;
			case 24u:
				HighestScore = _1.ReadInt32();
				break;
			}
		}
	}
}
