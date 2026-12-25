using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectChallengeReportAddNtf : IMessage<SBSectChallengeReportAddNtf>, IMessage, IEquatable<SBSectChallengeReportAddNtf>, IDeepCloneable<SBSectChallengeReportAddNtf>
{
	private static readonly MessageParser<SBSectChallengeReportAddNtf> _parser = new MessageParser<SBSectChallengeReportAddNtf>(() => new SBSectChallengeReportAddNtf());

	private UnknownFieldSet _unknownFields;

	public const int ReportFieldNumber = 1;

	private ProSBSectChallengeReportInfo Report_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectChallengeReportAddNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(75);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProSBSectChallengeReportInfo Report
	{
		get
		{
			return Report_;
		}
		set
		{
			Report_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectChallengeReportAddNtf()
	{
	}

	[DebuggerNonUserCode]
	public SBSectChallengeReportAddNtf(SBSectChallengeReportAddNtf p1)
		: this()
	{
		Report_ = ((p1.Report_ != null) ? p1.Report_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectChallengeReportAddNtf Clone()
	{
		return new SBSectChallengeReportAddNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectChallengeReportAddNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectChallengeReportAddNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Report, p1.Report))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Report_ != null)
		{
			num ^= Report.GetHashCode();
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
		if (Report_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Report);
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
		if (Report_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Report);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectChallengeReportAddNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Report_ != null)
		{
			if (Report_ == null)
			{
				Report_ = new ProSBSectChallengeReportInfo();
			}
			Report.MergeFrom(p1.Report);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (Report_ == null)
			{
				Report_ = new ProSBSectChallengeReportInfo();
			}
			p1.ReadMessage(Report_);
		}
	}
}
