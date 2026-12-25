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
	public CancelUnlockFlowerPoolNodeAck(CancelUnlockFlowerPoolNodeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		NodeId_ = p1.NodeId_;
		Materials_ = p1.Materials_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CancelUnlockFlowerPoolNodeAck Clone()
	{
		return new CancelUnlockFlowerPoolNodeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CancelUnlockFlowerPoolNodeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CancelUnlockFlowerPoolNodeAck p1)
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
		if (NodeId != p1.NodeId)
		{
			return false;
		}
		if (!Materials_.Equals(p1.Materials_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (NodeId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(NodeId);
		}
		Materials_.WriteTo(p1, _repeated_Materials_codec);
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
	public void MergeFrom(CancelUnlockFlowerPoolNodeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.NodeId != 0)
			{
				NodeId = p1.NodeId;
			}
			Materials_.Add(p1.Materials_);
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
			case 16u:
				NodeId = p1.ReadInt32();
				break;
			case 26u:
				Materials_.AddEntriesFrom(p1, _repeated_Materials_codec);
				break;
			}
		}
	}
}
