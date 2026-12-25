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
	public YunShanAreaProgressRewardGetReq(YunShanAreaProgressRewardGetReq p1)
		: this()
	{
		AreaId_ = p1.AreaId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public YunShanAreaProgressRewardGetReq Clone()
	{
		return new YunShanAreaProgressRewardGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as YunShanAreaProgressRewardGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(YunShanAreaProgressRewardGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AreaId != p1.AreaId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (AreaId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AreaId);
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
	public void MergeFrom(YunShanAreaProgressRewardGetReq p1)
	{
		if (p1 != null)
		{
			if (p1.AreaId != 0)
			{
				AreaId = p1.AreaId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				AreaId = p1.ReadInt32();
			}
		}
	}
}
