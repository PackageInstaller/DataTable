using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectWishJewelryAck : IMessage<SelectWishJewelryAck>, IMessage, IEquatable<SelectWishJewelryAck>, IDeepCloneable<SelectWishJewelryAck>
{
	private static readonly MessageParser<SelectWishJewelryAck> _parser = new MessageParser<SelectWishJewelryAck>(() => new SelectWishJewelryAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int PoolIdFieldNumber = 3;

	private int PoolId_;

	public const int IsSingleFieldNumber = 4;

	private bool IsSingle_;

	public const int ResultInfoFieldNumber = 5;

	private ProWishJewelrySelectResultInfo ResultInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SelectWishJewelryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelectWishJewelryReflection.Descriptor.MessageTypes.get_Item(4);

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
	public ProWishJewelrySelectResultInfo ResultInfo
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
	public SelectWishJewelryAck()
	{
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryAck(SelectWishJewelryAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ActivityId_ = p1.ActivityId_;
		PoolId_ = p1.PoolId_;
		IsSingle_ = p1.IsSingle_;
		ResultInfo_ = ((p1.ResultInfo_ != null) ? p1.ResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryAck Clone()
	{
		return new SelectWishJewelryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectWishJewelryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryAck p1)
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
		if (!object.Equals(ResultInfo, p1.ResultInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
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
		if (ResultInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(ResultInfo);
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
	public void MergeFrom(SelectWishJewelryAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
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
		if (p1.ResultInfo_ != null)
		{
			if (ResultInfo_ == null)
			{
				ResultInfo_ = new ProWishJewelrySelectResultInfo();
			}
			ResultInfo.MergeFrom(p1.ResultInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				PoolId = p1.ReadInt32();
				break;
			case 32u:
				IsSingle = p1.ReadBool();
				break;
			case 42u:
				if (ResultInfo_ == null)
				{
					ResultInfo_ = new ProWishJewelrySelectResultInfo();
				}
				p1.ReadMessage(ResultInfo_);
				break;
			}
		}
	}
}
