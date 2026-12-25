using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HotSpringGetRoleFeelingRewardReq : IMessage<HotSpringGetRoleFeelingRewardReq>, IMessage, IEquatable<HotSpringGetRoleFeelingRewardReq>, IDeepCloneable<HotSpringGetRoleFeelingRewardReq>
{
	private static readonly MessageParser<HotSpringGetRoleFeelingRewardReq> _parser = new MessageParser<HotSpringGetRoleFeelingRewardReq>(() => new HotSpringGetRoleFeelingRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int RoleId_;

	public const int IndexFieldNumber = 2;

	private int Index_;

	[DebuggerNonUserCode]
	public static MessageParser<HotSpringGetRoleFeelingRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HotSpringReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoleId
	{
		get
		{
			return RoleId_;
		}
		set
		{
			RoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HotSpringGetRoleFeelingRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public HotSpringGetRoleFeelingRewardReq(HotSpringGetRoleFeelingRewardReq p1)
		: this()
	{
		RoleId_ = p1.RoleId_;
		Index_ = p1.Index_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringGetRoleFeelingRewardReq Clone()
	{
		return new HotSpringGetRoleFeelingRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HotSpringGetRoleFeelingRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringGetRoleFeelingRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RoleId != p1.RoleId)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (RoleId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RoleId);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Index);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HotSpringGetRoleFeelingRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoleId != 0)
			{
				RoleId = p1.RoleId;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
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
				RoleId = p1.ReadInt32();
				break;
			case 16u:
				Index = p1.ReadInt32();
				break;
			}
		}
	}
}
