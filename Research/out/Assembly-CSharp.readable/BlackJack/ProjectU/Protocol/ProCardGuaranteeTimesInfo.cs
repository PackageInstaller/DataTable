using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCardGuaranteeTimesInfo : IMessage<ProCardGuaranteeTimesInfo>, IMessage, IEquatable<ProCardGuaranteeTimesInfo>, IDeepCloneable<ProCardGuaranteeTimesInfo>
{
	private static readonly MessageParser<ProCardGuaranteeTimesInfo> _parser = new MessageParser<ProCardGuaranteeTimesInfo>(() => new ProCardGuaranteeTimesInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuaranteeTimesIdFieldNumber = 1;

	private int GuaranteeTimesId_;

	public const int GuaranteedTimesFieldNumber = 2;

	private int GuaranteedTimes_;

	public const int CurSelectedTimesFieldNumber = 3;

	private int CurSelectedTimes_;

	public const int LoopTimesFieldNumber = 4;

	private int LoopTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCardGuaranteeTimesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectCardReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GuaranteeTimesId
	{
		get
		{
			return GuaranteeTimesId_;
		}
		set
		{
			GuaranteeTimesId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GuaranteedTimes
	{
		get
		{
			return GuaranteedTimes_;
		}
		set
		{
			GuaranteedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurSelectedTimes
	{
		get
		{
			return CurSelectedTimes_;
		}
		set
		{
			CurSelectedTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoopTimes
	{
		get
		{
			return LoopTimes_;
		}
		set
		{
			LoopTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCardGuaranteeTimesInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCardGuaranteeTimesInfo(ProCardGuaranteeTimesInfo p1)
		: this()
	{
		GuaranteeTimesId_ = p1.GuaranteeTimesId_;
		GuaranteedTimes_ = p1.GuaranteedTimes_;
		CurSelectedTimes_ = p1.CurSelectedTimes_;
		LoopTimes_ = p1.LoopTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCardGuaranteeTimesInfo Clone()
	{
		return new ProCardGuaranteeTimesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCardGuaranteeTimesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCardGuaranteeTimesInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GuaranteeTimesId != p1.GuaranteeTimesId)
		{
			return false;
		}
		if (GuaranteedTimes != p1.GuaranteedTimes)
		{
			return false;
		}
		if (CurSelectedTimes != p1.CurSelectedTimes)
		{
			return false;
		}
		if (LoopTimes != p1.LoopTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuaranteeTimesId != 0)
		{
			num ^= GuaranteeTimesId.GetHashCode();
		}
		if (GuaranteedTimes != 0)
		{
			num ^= GuaranteedTimes.GetHashCode();
		}
		if (CurSelectedTimes != 0)
		{
			num ^= CurSelectedTimes.GetHashCode();
		}
		if (LoopTimes != 0)
		{
			num ^= LoopTimes.GetHashCode();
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
		if (GuaranteeTimesId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GuaranteeTimesId);
		}
		if (GuaranteedTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GuaranteedTimes);
		}
		if (CurSelectedTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CurSelectedTimes);
		}
		if (LoopTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LoopTimes);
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
		if (GuaranteeTimesId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuaranteeTimesId);
		}
		if (GuaranteedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuaranteedTimes);
		}
		if (CurSelectedTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurSelectedTimes);
		}
		if (LoopTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoopTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCardGuaranteeTimesInfo p1)
	{
		if (p1 != null)
		{
			if (p1.GuaranteeTimesId != 0)
			{
				GuaranteeTimesId = p1.GuaranteeTimesId;
			}
			if (p1.GuaranteedTimes != 0)
			{
				GuaranteedTimes = p1.GuaranteedTimes;
			}
			if (p1.CurSelectedTimes != 0)
			{
				CurSelectedTimes = p1.CurSelectedTimes;
			}
			if (p1.LoopTimes != 0)
			{
				LoopTimes = p1.LoopTimes;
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
				GuaranteeTimesId = p1.ReadInt32();
				break;
			case 16u:
				GuaranteedTimes = p1.ReadInt32();
				break;
			case 24u:
				CurSelectedTimes = p1.ReadInt32();
				break;
			case 32u:
				LoopTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
