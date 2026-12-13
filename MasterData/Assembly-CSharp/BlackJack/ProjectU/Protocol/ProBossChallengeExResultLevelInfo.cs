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
	public ProBossChallengeExResultLevelInfo(ProBossChallengeExResultLevelInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		RoundCount_ = _1.RoundCount_;
		UsedCharSimpleInfos_ = _1.UsedCharSimpleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExResultLevelInfo Clone()
	{
		return new ProBossChallengeExResultLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBossChallengeExResultLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExResultLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (RoundCount != _1.RoundCount)
		{
			return false;
		}
		if (!UsedCharSimpleInfos_.Equals(_1.UsedCharSimpleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (RoundCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RoundCount);
		}
		UsedCharSimpleInfos_.WriteTo(_1, _repeated_UsedCharSimpleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProBossChallengeExResultLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.RoundCount != 0)
			{
				RoundCount = _1.RoundCount;
			}
			UsedCharSimpleInfos_.Add(_1.UsedCharSimpleInfos_);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				RoundCount = _1.ReadInt32();
				break;
			case 26u:
				UsedCharSimpleInfos_.AddEntriesFrom(_1, _repeated_UsedCharSimpleInfos_codec);
				break;
			}
		}
	}
}
