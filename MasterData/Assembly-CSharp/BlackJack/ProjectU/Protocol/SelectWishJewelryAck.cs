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
	public SelectWishJewelryAck(SelectWishJewelryAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ActivityId_ = _1.ActivityId_;
		PoolId_ = _1.PoolId_;
		IsSingle_ = _1.IsSingle_;
		ResultInfo_ = ((_1.ResultInfo_ != null) ? _1.ResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryAck Clone()
	{
		return new SelectWishJewelryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectWishJewelryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryAck _1)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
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
		if (ResultInfo_ != null)
		{
			_1.WriteRawTag(42);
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
	public void MergeFrom(SelectWishJewelryAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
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
		if (_1.ResultInfo_ != null)
		{
			if (ResultInfo_ == null)
			{
				ResultInfo_ = new ProWishJewelrySelectResultInfo();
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
				ActivityId = _1.ReadInt32();
				break;
			case 24u:
				PoolId = _1.ReadInt32();
				break;
			case 32u:
				IsSingle = _1.ReadBool();
				break;
			case 42u:
				if (ResultInfo_ == null)
				{
					ResultInfo_ = new ProWishJewelrySelectResultInfo();
				}
				_1.ReadMessage(ResultInfo_);
				break;
			}
		}
	}
}
