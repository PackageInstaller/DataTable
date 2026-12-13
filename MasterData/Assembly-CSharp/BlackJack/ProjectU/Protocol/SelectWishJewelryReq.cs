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
	public SelectWishJewelryReq(SelectWishJewelryReq _1)
		: this()
	{
		ActivityId_ = _1.ActivityId_;
		PoolId_ = _1.PoolId_;
		IsSingle_ = _1.IsSingle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryReq Clone()
	{
		return new SelectWishJewelryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectWishJewelryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (IsSingle != _1.IsSingle)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		if (PoolId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PoolId);
		}
		if (IsSingle)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSingle);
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
	public void MergeFrom(SelectWishJewelryReq _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.IsSingle)
			{
				IsSingle = _1.IsSingle;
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
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				PoolId = _1.ReadInt32();
				break;
			case 32u:
				IsSingle = _1.ReadBool();
				break;
			}
		}
	}
}
