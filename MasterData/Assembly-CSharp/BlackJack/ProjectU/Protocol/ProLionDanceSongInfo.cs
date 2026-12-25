using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProLionDanceSongInfo : IMessage<ProLionDanceSongInfo>, IMessage, IEquatable<ProLionDanceSongInfo>, IDeepCloneable<ProLionDanceSongInfo>
{
	private static readonly MessageParser<ProLionDanceSongInfo> _parser = new MessageParser<ProLionDanceSongInfo>(() => new ProLionDanceSongInfo());

	private UnknownFieldSet _unknownFields;

	public const int SongConfIdFieldNumber = 1;

	private int SongConfId_;

	public const int HighestScoreFieldNumber = 2;

	private int HighestScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProLionDanceSongInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(154);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SongConfId
	{
		get
		{
			return SongConfId_;
		}
		set
		{
			SongConfId_ = value;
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
	public ProLionDanceSongInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProLionDanceSongInfo(ProLionDanceSongInfo p1)
		: this()
	{
		SongConfId_ = p1.SongConfId_;
		HighestScore_ = p1.HighestScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLionDanceSongInfo Clone()
	{
		return new ProLionDanceSongInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProLionDanceSongInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLionDanceSongInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SongConfId != p1.SongConfId)
		{
			return false;
		}
		if (HighestScore != p1.HighestScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SongConfId != 0)
		{
			num ^= SongConfId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SongConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SongConfId);
		}
		if (HighestScore != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HighestScore);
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
		if (SongConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SongConfId);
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
	public void MergeFrom(ProLionDanceSongInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SongConfId != 0)
			{
				SongConfId = p1.SongConfId;
			}
			if (p1.HighestScore != 0)
			{
				HighestScore = p1.HighestScore;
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
				SongConfId = p1.ReadInt32();
				break;
			case 16u:
				HighestScore = p1.ReadInt32();
				break;
			}
		}
	}
}
