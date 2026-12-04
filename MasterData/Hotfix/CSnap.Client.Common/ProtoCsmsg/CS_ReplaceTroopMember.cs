using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_ReplaceTroopMember : IMessage<CS_ReplaceTroopMember>, IMessage, IEquatable<CS_ReplaceTroopMember>, IDeepCloneable<CS_ReplaceTroopMember>
{
	private static readonly MessageParser<CS_ReplaceTroopMember> _parser = new MessageParser<CS_ReplaceTroopMember>(() => new CS_ReplaceTroopMember());

	private UnknownFieldSet _unknownFields;

	public const int TroopIndexFieldNumber = 1;

	private int troopIndex_;

	public const int MemberIndexFieldNumber = 2;

	private int memberIndex_;

	public const int ReplaceRoleCfgIdFieldNumber = 3;

	private int replaceRoleCfgId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_ReplaceTroopMember> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TroopIndex
	{
		get
		{
			return troopIndex_;
		}
		set
		{
			troopIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MemberIndex
	{
		get
		{
			return memberIndex_;
		}
		set
		{
			memberIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReplaceRoleCfgId
	{
		get
		{
			return replaceRoleCfgId_;
		}
		set
		{
			replaceRoleCfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_ReplaceTroopMember()
	{
	}

	[DebuggerNonUserCode]
	public CS_ReplaceTroopMember(CS_ReplaceTroopMember other)
		: this()
	{
		troopIndex_ = other.troopIndex_;
		memberIndex_ = other.memberIndex_;
		replaceRoleCfgId_ = other.replaceRoleCfgId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_ReplaceTroopMember Clone()
	{
		return new CS_ReplaceTroopMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_ReplaceTroopMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_ReplaceTroopMember other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TroopIndex != other.TroopIndex)
		{
			return false;
		}
		if (MemberIndex != other.MemberIndex)
		{
			return false;
		}
		if (ReplaceRoleCfgId != other.ReplaceRoleCfgId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TroopIndex != 0)
		{
			num ^= TroopIndex.GetHashCode();
		}
		if (MemberIndex != 0)
		{
			num ^= MemberIndex.GetHashCode();
		}
		if (ReplaceRoleCfgId != 0)
		{
			num ^= ReplaceRoleCfgId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (TroopIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TroopIndex);
		}
		if (MemberIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(MemberIndex);
		}
		if (ReplaceRoleCfgId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ReplaceRoleCfgId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TroopIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TroopIndex);
		}
		if (MemberIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MemberIndex);
		}
		if (ReplaceRoleCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceRoleCfgId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_ReplaceTroopMember other)
	{
		if (other != null)
		{
			if (other.TroopIndex != 0)
			{
				TroopIndex = other.TroopIndex;
			}
			if (other.MemberIndex != 0)
			{
				MemberIndex = other.MemberIndex;
			}
			if (other.ReplaceRoleCfgId != 0)
			{
				ReplaceRoleCfgId = other.ReplaceRoleCfgId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				TroopIndex = input.ReadInt32();
				break;
			case 16u:
				MemberIndex = input.ReadInt32();
				break;
			case 24u:
				ReplaceRoleCfgId = input.ReadInt32();
				break;
			}
		}
	}
}
