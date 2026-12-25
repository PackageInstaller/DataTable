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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(168);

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
	public PoolUnlockInfo(PoolUnlockInfo p1)
		: this()
	{
		PoolId_ = p1.PoolId_;
		TrackNum_ = p1.TrackNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PoolUnlockInfo Clone()
	{
		return new PoolUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PoolUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(PoolUnlockInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (TrackNum != p1.TrackNum)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (PoolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PoolId);
		}
		if (TrackNum != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TrackNum);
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
	public void MergeFrom(PoolUnlockInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			if (p1.TrackNum != 0)
			{
				TrackNum = p1.TrackNum;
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
				PoolId = p1.ReadInt32();
				break;
			case 16u:
				TrackNum = p1.ReadInt32();
				break;
			}
		}
	}
}
