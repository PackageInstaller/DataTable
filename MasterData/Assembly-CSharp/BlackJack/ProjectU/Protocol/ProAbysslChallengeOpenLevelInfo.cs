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
	public ProAbysslChallengeOpenLevelInfo(ProAbysslChallengeOpenLevelInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		AffixIds_ = p1.AffixIds_.Clone();
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbysslChallengeOpenLevelInfo Clone()
	{
		return new ProAbysslChallengeOpenLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAbysslChallengeOpenLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbysslChallengeOpenLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!AffixIds_.Equals(p1.AffixIds_))
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		AffixIds_.WriteTo(p1, _repeated_AffixIds_codec);
		if (StartTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(EndTime);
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
	public void MergeFrom(ProAbysslChallengeOpenLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			AffixIds_.Add(p1.AffixIds_);
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				AffixIds_.AddEntriesFrom(p1, _repeated_AffixIds_codec);
				break;
			case 24u:
				StartTime = p1.ReadInt64();
				break;
			case 32u:
				EndTime = p1.ReadInt64();
				break;
			}
		}
	}
}
