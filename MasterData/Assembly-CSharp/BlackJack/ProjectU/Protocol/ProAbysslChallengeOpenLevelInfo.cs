using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbysslChallengeOpenLevelInfo : IMessage<ProAbysslChallengeOpenLevelInfo>, IMessage, IEquatable<ProAbysslChallengeOpenLevelInfo>, IDeepCloneable<ProAbysslChallengeOpenLevelInfo>
{
	private static readonly MessageParser<ProAbysslChallengeOpenLevelInfo> _parser = new MessageParser<ProAbysslChallengeOpenLevelInfo>(() => new ProAbysslChallengeOpenLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int AffixIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_AffixIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> AffixIds_ = new RepeatedField<int>();

	public const int StartTimeFieldNumber = 3;

	private long StartTime_;

	public const int EndTimeFieldNumber = 4;

	private long EndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAbysslChallengeOpenLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(311);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AffixIds => AffixIds_;

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeOpenLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeOpenLevelInfo(ProAbysslChallengeOpenLevelInfo _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		AffixIds_ = _1.AffixIds_.Clone();
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeOpenLevelInfo Clone()
	{
		return new ProAbysslChallengeOpenLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbysslChallengeOpenLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeOpenLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (!AffixIds_.Equals(_1.AffixIds_))
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= AffixIds_.GetHashCode();
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		AffixIds_.WriteTo(_1, _repeated_AffixIds_codec);
		if (StartTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(EndTime);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += AffixIds_.CalculateSize(_repeated_AffixIds_codec);
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbysslChallengeOpenLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			AffixIds_.Add(_1.AffixIds_);
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				AffixIds_.AddEntriesFrom(_1, _repeated_AffixIds_codec);
				break;
			case 24u:
				StartTime = _1.ReadInt64();
				break;
			case 32u:
				EndTime = _1.ReadInt64();
				break;
			}
		}
	}
}
