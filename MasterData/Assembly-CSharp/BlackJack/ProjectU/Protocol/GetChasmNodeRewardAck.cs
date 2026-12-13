using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetChasmNodeRewardAck : IMessage<GetChasmNodeRewardAck>, IMessage, IEquatable<GetChasmNodeRewardAck>, IDeepCloneable<GetChasmNodeRewardAck>
{
	private static readonly MessageParser<GetChasmNodeRewardAck> _parser = new MessageParser<GetChasmNodeRewardAck>(() => new GetChasmNodeRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChasmIdFieldNumber = 2;

	private int ChasmId_;

	public const int NodeIdFieldNumber = 3;

	private int NodeId_;

	public const int OutputItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_OutputItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> OutputItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetChasmNodeRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(7);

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
	public int ChasmId
	{
		get
		{
			return ChasmId_;
		}
		set
		{
			ChasmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NodeId
	{
		get
		{
			return NodeId_;
		}
		set
		{
			NodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> OutputItems => OutputItems_;

	[DebuggerNonUserCode]
	public GetChasmNodeRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public GetChasmNodeRewardAck(GetChasmNodeRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChasmId_ = _1.ChasmId_;
		NodeId_ = _1.NodeId_;
		OutputItems_ = _1.OutputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetChasmNodeRewardAck Clone()
	{
		return new GetChasmNodeRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetChasmNodeRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetChasmNodeRewardAck _1)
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
		if (ChasmId != _1.ChasmId)
		{
			return false;
		}
		if (NodeId != _1.NodeId)
		{
			return false;
		}
		if (!OutputItems_.Equals(_1.OutputItems_))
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
		if (ChasmId != 0)
		{
			num ^= ChasmId.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		num ^= OutputItems_.GetHashCode();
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
		if (ChasmId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ChasmId);
		}
		if (NodeId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NodeId);
		}
		OutputItems_.WriteTo(_1, _repeated_OutputItems_codec);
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
		if (ChasmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChasmId);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		num += OutputItems_.CalculateSize(_repeated_OutputItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetChasmNodeRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ChasmId != 0)
			{
				ChasmId = _1.ChasmId;
			}
			if (_1.NodeId != 0)
			{
				NodeId = _1.NodeId;
			}
			OutputItems_.Add(_1.OutputItems_);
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
			case 16u:
				ChasmId = _1.ReadInt32();
				break;
			case 24u:
				NodeId = _1.ReadInt32();
				break;
			case 34u:
				OutputItems_.AddEntriesFrom(_1, _repeated_OutputItems_codec);
				break;
			}
		}
	}
}
