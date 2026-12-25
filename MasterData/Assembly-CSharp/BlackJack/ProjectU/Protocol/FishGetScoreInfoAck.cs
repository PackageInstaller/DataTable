using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FishGetScoreInfoAck : IMessage<FishGetScoreInfoAck>, IMessage, IEquatable<FishGetScoreInfoAck>, IDeepCloneable<FishGetScoreInfoAck>
{
	private static readonly MessageParser<FishGetScoreInfoAck> _parser = new MessageParser<FishGetScoreInfoAck>(() => new FishGetScoreInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ScoreInfoListFieldNumber = 2;

	private static readonly FieldCodec<ProFishScoreInfo> _repeated_ScoreInfoList_codec = FieldCodec.ForMessage(18u, ProFishScoreInfo.Parser);

	private readonly RepeatedField<ProFishScoreInfo> ScoreInfoList_ = new RepeatedField<ProFishScoreInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FishGetScoreInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FishReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFishScoreInfo> ScoreInfoList => ScoreInfoList_;

	[DebuggerNonUserCode]
	public FishGetScoreInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public FishGetScoreInfoAck(FishGetScoreInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ScoreInfoList_ = p1.ScoreInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FishGetScoreInfoAck Clone()
	{
		return new FishGetScoreInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FishGetScoreInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FishGetScoreInfoAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!ScoreInfoList_.Equals(p1.ScoreInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= ScoreInfoList_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		ScoreInfoList_.WriteTo(p1, _repeated_ScoreInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += ScoreInfoList_.CalculateSize(_repeated_ScoreInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FishGetScoreInfoAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			ScoreInfoList_.Add(p1.ScoreInfoList_);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				ScoreInfoList_.AddEntriesFrom(p1, _repeated_ScoreInfoList_codec);
				break;
			}
		}
	}
}
