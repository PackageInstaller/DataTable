using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameOperateAck : IMessage<SimulationGameOperateAck>, IMessage, IEquatable<SimulationGameOperateAck>, IDeepCloneable<SimulationGameOperateAck>
{
	private static readonly MessageParser<SimulationGameOperateAck> _parser = new MessageParser<SimulationGameOperateAck>(() => new SimulationGameOperateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int ResultInfoFieldNumber = 3;

	private ProSimulationGameOperateInfo ResultInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameOperateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSimulationGameOperateInfo ResultInfo
	{
		get
		{
			return ResultInfo_;
		}
		set
		{
			ResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SimulationGameOperateAck()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameOperateAck(SimulationGameOperateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		ResultInfo_ = ((_1.ResultInfo_ != null) ? _1.ResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameOperateAck Clone()
	{
		return new SimulationGameOperateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SimulationGameOperateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameOperateAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!object.Equals(ResultInfo, _1.ResultInfo))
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ResultInfo_ != null)
		{
			num ^= ResultInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (ResultInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(ResultInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ResultInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameOperateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.ResultInfo_ != null)
		{
			if (ResultInfo_ == null)
			{
				ResultInfo_ = new ProSimulationGameOperateInfo();
			}
			ResultInfo.MergeFrom(_1.ResultInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 26u:
				if (ResultInfo_ == null)
				{
					ResultInfo_ = new ProSimulationGameOperateInfo();
				}
				_1.ReadMessage(ResultInfo_);
				break;
			}
		}
	}
}
