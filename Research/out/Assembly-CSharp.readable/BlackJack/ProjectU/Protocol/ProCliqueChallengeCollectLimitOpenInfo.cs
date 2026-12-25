using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCliqueChallengeCollectLimitOpenInfo : IMessage<ProCliqueChallengeCollectLimitOpenInfo>, IMessage, IEquatable<ProCliqueChallengeCollectLimitOpenInfo>, IDeepCloneable<ProCliqueChallengeCollectLimitOpenInfo>
{
	private static readonly MessageParser<ProCliqueChallengeCollectLimitOpenInfo> _parser = new MessageParser<ProCliqueChallengeCollectLimitOpenInfo>(() => new ProCliqueChallengeCollectLimitOpenInfo());

	private UnknownFieldSet _unknownFields;

	public const int CliqueTypeFieldNumber = 1;

	private int CliqueType_;

	public const int StartDateFieldNumber = 2;

	private long StartDate_;

	public const int EndDateFieldNumber = 3;

	private long EndDate_;

	public const int SourceFieldNumber = 4;

	private int Source_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCliqueChallengeCollectLimitOpenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CliqueType
	{
		get
		{
			return CliqueType_;
		}
		set
		{
			CliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartDate
	{
		get
		{
			return StartDate_;
		}
		set
		{
			StartDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndDate
	{
		get
		{
			return EndDate_;
		}
		set
		{
			EndDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Source
	{
		get
		{
			return Source_;
		}
		set
		{
			Source_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeCollectLimitOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeCollectLimitOpenInfo(ProCliqueChallengeCollectLimitOpenInfo p1)
		: this()
	{
		CliqueType_ = p1.CliqueType_;
		StartDate_ = p1.StartDate_;
		EndDate_ = p1.EndDate_;
		Source_ = p1.Source_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeCollectLimitOpenInfo Clone()
	{
		return new ProCliqueChallengeCollectLimitOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCliqueChallengeCollectLimitOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeCollectLimitOpenInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CliqueType != p1.CliqueType)
		{
			return false;
		}
		if (StartDate != p1.StartDate)
		{
			return false;
		}
		if (EndDate != p1.EndDate)
		{
			return false;
		}
		if (Source != p1.Source)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CliqueType != 0)
		{
			num ^= CliqueType.GetHashCode();
		}
		if (StartDate != 0L)
		{
			num ^= StartDate.GetHashCode();
		}
		if (EndDate != 0L)
		{
			num ^= EndDate.GetHashCode();
		}
		if (Source != 0)
		{
			num ^= Source.GetHashCode();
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
		if (CliqueType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CliqueType);
		}
		if (StartDate != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(StartDate);
		}
		if (EndDate != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(EndDate);
		}
		if (Source != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Source);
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
		if (CliqueType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueType);
		}
		if (StartDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartDate);
		}
		if (EndDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndDate);
		}
		if (Source != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Source);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCliqueChallengeCollectLimitOpenInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CliqueType != 0)
			{
				CliqueType = p1.CliqueType;
			}
			if (p1.StartDate != 0L)
			{
				StartDate = p1.StartDate;
			}
			if (p1.EndDate != 0L)
			{
				EndDate = p1.EndDate;
			}
			if (p1.Source != 0)
			{
				Source = p1.Source;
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
				CliqueType = p1.ReadInt32();
				break;
			case 16u:
				StartDate = p1.ReadInt64();
				break;
			case 24u:
				EndDate = p1.ReadInt64();
				break;
			case 32u:
				Source = p1.ReadInt32();
				break;
			}
		}
	}
}
