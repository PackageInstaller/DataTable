using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeExResultLevelInfo : IMessage<ProBossChallengeExResultLevelInfo>, IMessage, IEquatable<ProBossChallengeExResultLevelInfo>, IDeepCloneable<ProBossChallengeExResultLevelInfo>
{
	private static readonly MessageParser<ProBossChallengeExResultLevelInfo> _parser = new MessageParser<ProBossChallengeExResultLevelInfo>(() => new ProBossChallengeExResultLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int RoundCountFieldNumber = 2;

	private int RoundCount_;

	public const int UsedCharSimpleInfosFieldNumber = 3;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_UsedCharSimpleInfos_codec = FieldCodec.ForMessage(26u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> UsedCharSimpleInfos_ = new RepeatedField<ProCharSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeExResultLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(209);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundCount
	{
		get
		{
			return RoundCount_;
		}
		set
		{
			RoundCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> UsedCharSimpleInfos => UsedCharSimpleInfos_;

	[DebuggerNonUserCode]
	public ProBossChallengeExResultLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultLevelInfo(ProBossChallengeExResultLevelInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		RoundCount_ = p1.RoundCount_;
		UsedCharSimpleInfos_ = p1.UsedCharSimpleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultLevelInfo Clone()
	{
		return new ProBossChallengeExResultLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBossChallengeExResultLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExResultLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (RoundCount != p1.RoundCount)
		{
			return false;
		}
		if (!UsedCharSimpleInfos_.Equals(p1.UsedCharSimpleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (RoundCount != 0)
		{
			num ^= RoundCount.GetHashCode();
		}
		num ^= UsedCharSimpleInfos_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (RoundCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RoundCount);
		}
		UsedCharSimpleInfos_.WriteTo(p1, _repeated_UsedCharSimpleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (RoundCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundCount);
		}
		num += UsedCharSimpleInfos_.CalculateSize(_repeated_UsedCharSimpleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeExResultLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.RoundCount != 0)
			{
				RoundCount = p1.RoundCount;
			}
			UsedCharSimpleInfos_.Add(p1.UsedCharSimpleInfos_);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				RoundCount = p1.ReadInt32();
				break;
			case 26u:
				UsedCharSimpleInfos_.AddEntriesFrom(p1, _repeated_UsedCharSimpleInfos_codec);
				break;
			}
		}
	}
}
