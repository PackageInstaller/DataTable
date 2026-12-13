using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class YunShanAreaProgressRewardGetReq : IMessage<YunShanAreaProgressRewardGetReq>, IMessage, IEquatable<YunShanAreaProgressRewardGetReq>, IDeepCloneable<YunShanAreaProgressRewardGetReq>
{
	private static readonly MessageParser<YunShanAreaProgressRewardGetReq> _parser = new MessageParser<YunShanAreaProgressRewardGetReq>(() => new YunShanAreaProgressRewardGetReq());

	private UnknownFieldSet _unknownFields;

	public const int AreaIdFieldNumber = 1;

	private int AreaId_;

	[DebuggerNonUserCode]
	public static MessageParser<YunShanAreaProgressRewardGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AreaId
	{
		get
		{
			return AreaId_;
		}
		set
		{
			AreaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public YunShanAreaProgressRewardGetReq()
	{
	}

	[DebuggerNonUserCode]
	public YunShanAreaProgressRewardGetReq(YunShanAreaProgressRewardGetReq _1)
		: this()
	{
		AreaId_ = _1.AreaId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanAreaProgressRewardGetReq Clone()
	{
		return new YunShanAreaProgressRewardGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as YunShanAreaProgressRewardGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanAreaProgressRewardGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AreaId != _1.AreaId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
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
		if (AreaId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AreaId);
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
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(YunShanAreaProgressRewardGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.AreaId != 0)
			{
				AreaId = _1.AreaId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AreaId = _1.ReadInt32();
			}
		}
	}
}
