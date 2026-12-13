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
	public ProMusicGameSongPlayResult(ProMusicGameSongPlayResult _1)
		: this()
	{
		SongConfId_ = _1.SongConfId_;
		Score_ = _1.Score_;
		BatterCount_ = _1.BatterCount_;
		BlowCount_ = _1.BlowCount_;
		Evaluation_ = _1.Evaluation_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMusicGameSongPlayResult Clone()
	{
		return new ProMusicGameSongPlayResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMusicGameSongPlayResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMusicGameSongPlayResult _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SongConfId != _1.SongConfId)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (BatterCount != _1.BatterCount)
		{
			return false;
		}
		if (BlowCount != _1.BlowCount)
		{
			return false;
		}
		if (Evaluation != _1.Evaluation)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SongConfId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SongConfId);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		if (BatterCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BatterCount);
		}
		if (BlowCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BlowCount);
		}
		if (Evaluation != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Evaluation);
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
	public void MergeFrom(ProMusicGameSongPlayResult _1)
	{
		if (_1 != null)
		{
			if (_1.SongConfId != 0)
			{
				SongConfId = _1.SongConfId;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.BatterCount != 0)
			{
				BatterCount = _1.BatterCount;
			}
			if (_1.BlowCount != 0)
			{
				BlowCount = _1.BlowCount;
			}
			if (_1.Evaluation != 0)
			{
				Evaluation = _1.Evaluation;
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
				SongConfId = _1.ReadInt32();
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			case 24u:
				BatterCount = _1.ReadInt32();
				break;
			case 32u:
				BlowCount = _1.ReadInt32();
				break;
			case 40u:
				Evaluation = _1.ReadInt32();
				break;
			}
		}
	}
}
