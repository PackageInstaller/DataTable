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
	public ProCliqueChallengeCollectLimitOpenInfo(ProCliqueChallengeCollectLimitOpenInfo _1)
		: this()
	{
		CliqueType_ = _1.CliqueType_;
		StartDate_ = _1.StartDate_;
		EndDate_ = _1.EndDate_;
		Source_ = _1.Source_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeCollectLimitOpenInfo Clone()
	{
		return new ProCliqueChallengeCollectLimitOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCliqueChallengeCollectLimitOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeCollectLimitOpenInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CliqueType != _1.CliqueType)
		{
			return false;
		}
		if (StartDate != _1.StartDate)
		{
			return false;
		}
		if (EndDate != _1.EndDate)
		{
			return false;
		}
		if (Source != _1.Source)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CliqueType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CliqueType);
		}
		if (StartDate != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartDate);
		}
		if (EndDate != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(EndDate);
		}
		if (Source != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Source);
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
	public void MergeFrom(ProCliqueChallengeCollectLimitOpenInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CliqueType != 0)
			{
				CliqueType = _1.CliqueType;
			}
			if (_1.StartDate != 0L)
			{
				StartDate = _1.StartDate;
			}
			if (_1.EndDate != 0L)
			{
				EndDate = _1.EndDate;
			}
			if (_1.Source != 0)
			{
				Source = _1.Source;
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
				CliqueType = _1.ReadInt32();
				break;
			case 16u:
				StartDate = _1.ReadInt64();
				break;
			case 24u:
				EndDate = _1.ReadInt64();
				break;
			case 32u:
				Source = _1.ReadInt32();
				break;
			}
		}
	}
}
