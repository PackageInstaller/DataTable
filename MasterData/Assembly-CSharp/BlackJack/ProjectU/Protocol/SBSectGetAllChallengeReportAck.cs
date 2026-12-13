using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectGetAllChallengeReportAck : IMessage<SBSectGetAllChallengeReportAck>, IMessage, IEquatable<SBSectGetAllChallengeReportAck>, IDeepCloneable<SBSectGetAllChallengeReportAck>
{
	private static readonly MessageParser<SBSectGetAllChallengeReportAck> _parser = new MessageParser<SBSectGetAllChallengeReportAck>(() => new SBSectGetAllChallengeReportAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ReportsFieldNumber = 2;

	private static readonly FieldCodec<ProSBSectChallengeReportInfo> _repeated_Reports_codec = FieldCodec.ForMessage(18u, ProSBSectChallengeReportInfo.Parser);

	private readonly RepeatedField<ProSBSectChallengeReportInfo> Reports_ = new RepeatedField<ProSBSectChallengeReportInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SBSectGetAllChallengeReportAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(79);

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
	public RepeatedField<ProSBSectChallengeReportInfo> Reports => Reports_;

	[DebuggerNonUserCode]
	public SBSectGetAllChallengeReportAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectGetAllChallengeReportAck(SBSectGetAllChallengeReportAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Reports_ = _1.Reports_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectGetAllChallengeReportAck Clone()
	{
		return new SBSectGetAllChallengeReportAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectGetAllChallengeReportAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectGetAllChallengeReportAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!Reports_.Equals(_1.Reports_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= Reports_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		Reports_.WriteTo(_1, _repeated_Reports_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		num += Reports_.CalculateSize(_repeated_Reports_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectGetAllChallengeReportAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Reports_.Add(_1.Reports_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				Reports_.AddEntriesFrom(_1, _repeated_Reports_codec);
				break;
			}
		}
	}
}
