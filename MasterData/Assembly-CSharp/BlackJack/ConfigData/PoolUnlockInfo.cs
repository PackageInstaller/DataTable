using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class PoolUnlockInfo : IMessage<PoolUnlockInfo>, IMessage, IEquatable<PoolUnlockInfo>, IDeepCloneable<PoolUnlockInfo>
{
	private static readonly MessageParser<PoolUnlockInfo> _parser = new MessageParser<PoolUnlockInfo>(() => new PoolUnlockInfo());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int TrackNumFieldNumber = 2;

	private int TrackNum_;

	[DebuggerNonUserCode]
	public static MessageParser<PoolUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(165);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int TrackNum
	{
		get
		{
			return TrackNum_;
		}
		set
		{
			TrackNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PoolUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	public PoolUnlockInfo(PoolUnlockInfo _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		TrackNum_ = _1.TrackNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PoolUnlockInfo Clone()
	{
		return new PoolUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PoolUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(PoolUnlockInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (TrackNum != _1.TrackNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		if (TrackNum != 0)
		{
			num ^= TrackNum.GetHashCode();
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
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PoolId);
		}
		if (TrackNum != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TrackNum);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		if (TrackNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PoolUnlockInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			if (_1.TrackNum != 0)
			{
				TrackNum = _1.TrackNum;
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
			case 8u:
				PoolId = _1.ReadInt32();
				break;
			case 16u:
				TrackNum = _1.ReadInt32();
				break;
			}
		}
	}
}
