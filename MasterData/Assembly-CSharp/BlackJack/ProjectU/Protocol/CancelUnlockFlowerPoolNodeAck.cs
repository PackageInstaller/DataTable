using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CancelUnlockFlowerPoolNodeAck : IMessage<CancelUnlockFlowerPoolNodeAck>, IMessage, IEquatable<CancelUnlockFlowerPoolNodeAck>, IDeepCloneable<CancelUnlockFlowerPoolNodeAck>
{
	private static readonly MessageParser<CancelUnlockFlowerPoolNodeAck> _parser = new MessageParser<CancelUnlockFlowerPoolNodeAck>(() => new CancelUnlockFlowerPoolNodeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int NodeIdFieldNumber = 2;

	private int NodeId_;

	public const int MaterialsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Materials_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Materials_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CancelUnlockFlowerPoolNodeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(10);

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
	public RepeatedField<ProBagItemInfo> Materials => Materials_;

	[DebuggerNonUserCode]
	public CancelUnlockFlowerPoolNodeAck()
	{
	}

	[DebuggerNonUserCode]
	public CancelUnlockFlowerPoolNodeAck(CancelUnlockFlowerPoolNodeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		NodeId_ = _1.NodeId_;
		Materials_ = _1.Materials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CancelUnlockFlowerPoolNodeAck Clone()
	{
		return new CancelUnlockFlowerPoolNodeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CancelUnlockFlowerPoolNodeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CancelUnlockFlowerPoolNodeAck _1)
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
		if (NodeId != _1.NodeId)
		{
			return false;
		}
		if (!Materials_.Equals(_1.Materials_))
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
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		num ^= Materials_.GetHashCode();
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
		if (NodeId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(NodeId);
		}
		Materials_.WriteTo(_1, _repeated_Materials_codec);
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
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CancelUnlockFlowerPoolNodeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.NodeId != 0)
			{
				NodeId = _1.NodeId;
			}
			Materials_.Add(_1.Materials_);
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
				NodeId = _1.ReadInt32();
				break;
			case 26u:
				Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
				break;
			}
		}
	}
}
