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
	public HotSpringGetRoleFeelingRewardReq(HotSpringGetRoleFeelingRewardReq _1)
		: this()
	{
		RoleId_ = _1.RoleId_;
		Index_ = _1.Index_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringGetRoleFeelingRewardReq Clone()
	{
		return new HotSpringGetRoleFeelingRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HotSpringGetRoleFeelingRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringGetRoleFeelingRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RoleId != _1.RoleId)
		{
			return false;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RoleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RoleId);
		}
		if (Index != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Index);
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
	public void MergeFrom(HotSpringGetRoleFeelingRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.RoleId != 0)
			{
				RoleId = _1.RoleId;
			}
			if (_1.Index != 0)
			{
				Index = _1.Index;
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
				RoleId = _1.ReadInt32();
				break;
			case 16u:
				Index = _1.ReadInt32();
				break;
			}
		}
	}
}
