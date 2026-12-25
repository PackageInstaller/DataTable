using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectWishJewelryReq : IMessage<SelectWishJewelryReq>, IMessage, IEquatable<SelectWishJewelryReq>, IDeepCloneable<SelectWishJewelryReq>
{
	private static readonly MessageParser<SelectWishJewelryReq> _parser = new MessageParser<SelectWishJewelryReq>(() => new SelectWishJewelryReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int PoolIdFieldNumber = 3;

	private int PoolId_;

	public const int IsSingleFieldNumber = 4;

	private bool IsSingle_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectWishJewelryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSingle
	{
		get
		{
			return IsSingle_;
		}
		set
		{
			IsSingle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryReq()
	{
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryReq(SelectWishJewelryReq p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		PoolId_ = p1.PoolId_;
		IsSingle_ = p1.IsSingle_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryReq Clone()
	{
		return new SelectWishJewelryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectWishJewelryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (IsSingle != p1.IsSingle)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (IsSingle)
		{
			num ^= IsSingle.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (PoolId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PoolId);
		}
		if (IsSingle)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsSingle);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (IsSingle)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectWishJewelryReq p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			if (p1.IsSingle)
			{
				IsSingle = p1.IsSingle;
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
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				PoolId = p1.ReadInt32();
				break;
			case 32u:
				IsSingle = p1.ReadBool();
				break;
			}
		}
	}
}
