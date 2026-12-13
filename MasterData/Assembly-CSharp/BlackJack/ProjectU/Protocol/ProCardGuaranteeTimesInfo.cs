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
	public ProCardGuaranteeTimesInfo(ProCardGuaranteeTimesInfo _1)
		: this()
	{
		GuaranteeTimesId_ = _1.GuaranteeTimesId_;
		GuaranteedTimes_ = _1.GuaranteedTimes_;
		CurSelectedTimes_ = _1.CurSelectedTimes_;
		LoopTimes_ = _1.LoopTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCardGuaranteeTimesInfo Clone()
	{
		return new ProCardGuaranteeTimesInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCardGuaranteeTimesInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCardGuaranteeTimesInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuaranteeTimesId != _1.GuaranteeTimesId)
		{
			return false;
		}
		if (GuaranteedTimes != _1.GuaranteedTimes)
		{
			return false;
		}
		if (CurSelectedTimes != _1.CurSelectedTimes)
		{
			return false;
		}
		if (LoopTimes != _1.LoopTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GuaranteeTimesId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GuaranteeTimesId);
		}
		if (GuaranteedTimes != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GuaranteedTimes);
		}
		if (CurSelectedTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CurSelectedTimes);
		}
		if (LoopTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LoopTimes);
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
	public void MergeFrom(ProCardGuaranteeTimesInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GuaranteeTimesId != 0)
			{
				GuaranteeTimesId = _1.GuaranteeTimesId;
			}
			if (_1.GuaranteedTimes != 0)
			{
				GuaranteedTimes = _1.GuaranteedTimes;
			}
			if (_1.CurSelectedTimes != 0)
			{
				CurSelectedTimes = _1.CurSelectedTimes;
			}
			if (_1.LoopTimes != 0)
			{
				LoopTimes = _1.LoopTimes;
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
				GuaranteeTimesId = _1.ReadInt32();
				break;
			case 16u:
				GuaranteedTimes = _1.ReadInt32();
				break;
			case 24u:
				CurSelectedTimes = _1.ReadInt32();
				break;
			case 32u:
				LoopTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
