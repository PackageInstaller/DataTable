using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class StorySummaryCataLogRewardGetReq : IMessage<StorySummaryCataLogRewardGetReq>, IMessage, IEquatable<StorySummaryCataLogRewardGetReq>, IDeepCloneable<StorySummaryCataLogRewardGetReq>
{
	private static readonly MessageParser<StorySummaryCataLogRewardGetReq> _parser = new MessageParser<StorySummaryCataLogRewardGetReq>(() => new StorySummaryCataLogRewardGetReq());

	private UnknownFieldSet _unknownFields;

	public const int CataLogIdFieldNumber = 2;

	private int CataLogId_;

	public const int PercentFieldNumber = 3;

	private int Percent_;

	[DebuggerNonUserCode]
	public static MessageParser<StorySummaryCataLogRewardGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => StorySummaryReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CataLogId
	{
		get
		{
			return CataLogId_;
		}
		set
		{
			CataLogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Percent
	{
		get
		{
			return Percent_;
		}
		set
		{
			Percent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StorySummaryCataLogRewardGetReq()
	{
	}

	[DebuggerNonUserCode]
	public StorySummaryCataLogRewardGetReq(StorySummaryCataLogRewardGetReq p1)
		: this()
	{
		CataLogId_ = p1.CataLogId_;
		Percent_ = p1.Percent_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StorySummaryCataLogRewardGetReq Clone()
	{
		return new StorySummaryCataLogRewardGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StorySummaryCataLogRewardGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(StorySummaryCataLogRewardGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CataLogId != p1.CataLogId)
		{
			return false;
		}
		if (Percent != p1.Percent)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CataLogId != 0)
		{
			num ^= CataLogId.GetHashCode();
		}
		if (Percent != 0)
		{
			num ^= Percent.GetHashCode();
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
		if (CataLogId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CataLogId);
		}
		if (Percent != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Percent);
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
		if (CataLogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CataLogId);
		}
		if (Percent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Percent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StorySummaryCataLogRewardGetReq p1)
	{
		if (p1 != null)
		{
			if (p1.CataLogId != 0)
			{
				CataLogId = p1.CataLogId;
			}
			if (p1.Percent != 0)
			{
				Percent = p1.Percent;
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
			case 16u:
				CataLogId = p1.ReadInt32();
				break;
			case 24u:
				Percent = p1.ReadInt32();
				break;
			}
		}
	}
}
