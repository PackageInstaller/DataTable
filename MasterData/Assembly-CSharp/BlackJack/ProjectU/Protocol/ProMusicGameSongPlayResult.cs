using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMusicGameSongPlayResult : IMessage<ProMusicGameSongPlayResult>, IMessage, IEquatable<ProMusicGameSongPlayResult>, IDeepCloneable<ProMusicGameSongPlayResult>
{
	private static readonly MessageParser<ProMusicGameSongPlayResult> _parser = new MessageParser<ProMusicGameSongPlayResult>(() => new ProMusicGameSongPlayResult());

	private UnknownFieldSet _unknownFields;

	public const int SongConfIdFieldNumber = 1;

	private int SongConfId_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int BatterCountFieldNumber = 3;

	private int BatterCount_;

	public const int BlowCountFieldNumber = 4;

	private int BlowCount_;

	public const int EvaluationFieldNumber = 5;

	private int Evaluation_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMusicGameSongPlayResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(35);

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
	public int BatterCount
	{
		get
		{
			return BatterCount_;
		}
		set
		{
			BatterCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BlowCount
	{
		get
		{
			return BlowCount_;
		}
		set
		{
			BlowCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Evaluation
	{
		get
		{
			return Evaluation_;
		}
		set
		{
			Evaluation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProMusicGameSongPlayResult()
	{
	}

	[DebuggerNonUserCode]
	public ProMusicGameSongPlayResult(ProMusicGameSongPlayResult p1)
		: this()
	{
		SongConfId_ = p1.SongConfId_;
		Score_ = p1.Score_;
		BatterCount_ = p1.BatterCount_;
		BlowCount_ = p1.BlowCount_;
		Evaluation_ = p1.Evaluation_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMusicGameSongPlayResult Clone()
	{
		return new ProMusicGameSongPlayResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMusicGameSongPlayResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMusicGameSongPlayResult p1)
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
		if (Score != p1.Score)
		{
			return false;
		}
		if (BatterCount != p1.BatterCount)
		{
			return false;
		}
		if (BlowCount != p1.BlowCount)
		{
			return false;
		}
		if (Evaluation != p1.Evaluation)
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (BatterCount != 0)
		{
			num ^= BatterCount.GetHashCode();
		}
		if (BlowCount != 0)
		{
			num ^= BlowCount.GetHashCode();
		}
		if (Evaluation != 0)
		{
			num ^= Evaluation.GetHashCode();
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
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
		}
		if (BatterCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BatterCount);
		}
		if (BlowCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BlowCount);
		}
		if (Evaluation != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Evaluation);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (BatterCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BatterCount);
		}
		if (BlowCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlowCount);
		}
		if (Evaluation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Evaluation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMusicGameSongPlayResult p1)
	{
		if (p1 != null)
		{
			if (p1.SongConfId != 0)
			{
				SongConfId = p1.SongConfId;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.BatterCount != 0)
			{
				BatterCount = p1.BatterCount;
			}
			if (p1.BlowCount != 0)
			{
				BlowCount = p1.BlowCount;
			}
			if (p1.Evaluation != 0)
			{
				Evaluation = p1.Evaluation;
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
				Score = p1.ReadInt32();
				break;
			case 24u:
				BatterCount = p1.ReadInt32();
				break;
			case 32u:
				BlowCount = p1.ReadInt32();
				break;
			case 40u:
				Evaluation = p1.ReadInt32();
				break;
			}
		}
	}
}
