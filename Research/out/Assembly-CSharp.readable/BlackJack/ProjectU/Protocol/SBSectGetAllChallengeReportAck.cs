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
	public SBSectGetAllChallengeReportAck(SBSectGetAllChallengeReportAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Reports_ = p1.Reports_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectGetAllChallengeReportAck Clone()
	{
		return new SBSectGetAllChallengeReportAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectGetAllChallengeReportAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectGetAllChallengeReportAck p1)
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
		if (!Reports_.Equals(p1.Reports_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		Reports_.WriteTo(p1, _repeated_Reports_codec);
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
		num += Reports_.CalculateSize(_repeated_Reports_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectGetAllChallengeReportAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			Reports_.Add(p1.Reports_);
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
				Reports_.AddEntriesFrom(p1, _repeated_Reports_codec);
				break;
			}
		}
	}
}
