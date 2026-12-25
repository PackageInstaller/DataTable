using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftStoreItemBuyAck : IMessage<GiftStoreItemBuyAck>, IMessage, IEquatable<GiftStoreItemBuyAck>, IDeepCloneable<GiftStoreItemBuyAck>
{
	private static readonly MessageParser<GiftStoreItemBuyAck> _parser = new MessageParser<GiftStoreItemBuyAck>(() => new GiftStoreItemBuyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int CustomParamsFieldNumber = 3;

	private string CustomParams_ = "";

	public const int InstanceIdFieldNumber = 4;

	private long InstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<GiftStoreItemBuyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftStoreReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CustomParams
	{
		get
		{
			return CustomParams_;
		}
		set
		{
			CustomParams_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GiftStoreItemBuyAck()
	{
	}

	[DebuggerNonUserCode]
	public GiftStoreItemBuyAck(GiftStoreItemBuyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Id_ = p1.Id_;
		CustomParams_ = p1.CustomParams_;
		InstanceId_ = p1.InstanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftStoreItemBuyAck Clone()
	{
		return new GiftStoreItemBuyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GiftStoreItemBuyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftStoreItemBuyAck p1)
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
		if (Id != p1.Id)
		{
			return false;
		}
		if (CustomParams != p1.CustomParams)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (CustomParams.Length != 0)
		{
			num ^= CustomParams.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (CustomParams.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(CustomParams);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(InstanceId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (CustomParams.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CustomParams);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftStoreItemBuyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.CustomParams.Length != 0)
			{
				CustomParams = p1.CustomParams;
			}
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 26u:
				CustomParams = p1.ReadString();
				break;
			case 32u:
				InstanceId = p1.ReadInt64();
				break;
			}
		}
	}
}
