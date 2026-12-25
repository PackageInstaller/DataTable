using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PullOrderRewardReq : IMessage<PullOrderRewardReq>, IMessage, IEquatable<PullOrderRewardReq>, IDeepCloneable<PullOrderRewardReq>
{
	private static readonly MessageParser<PullOrderRewardReq> _parser = new MessageParser<PullOrderRewardReq>(() => new PullOrderRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private string Id_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<PullOrderRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftStoreReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public PullOrderRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public PullOrderRewardReq(PullOrderRewardReq p1)
		: this()
	{
		Id_ = p1.Id_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PullOrderRewardReq Clone()
	{
		return new PullOrderRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PullOrderRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PullOrderRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id.Length != 0)
		{
			num ^= Id.GetHashCode();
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
		if (Id.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Id);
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
		if (Id.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Id);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PullOrderRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.Id.Length != 0)
			{
				Id = p1.Id;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Id = p1.ReadString();
			}
		}
	}
}
