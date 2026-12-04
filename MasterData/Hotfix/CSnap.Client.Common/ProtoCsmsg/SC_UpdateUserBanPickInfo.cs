using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UpdateUserBanPickInfo : IMessage<SC_UpdateUserBanPickInfo>, IMessage, IEquatable<SC_UpdateUserBanPickInfo>, IDeepCloneable<SC_UpdateUserBanPickInfo>
{
	private static readonly MessageParser<SC_UpdateUserBanPickInfo> _parser = new MessageParser<SC_UpdateUserBanPickInfo>(() => new SC_UpdateUserBanPickInfo());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int PickRoleIdFieldNumber = 2;

	private int pickRoleId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateUserBanPickInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleBanPickReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PickRoleId
	{
		get
		{
			return pickRoleId_;
		}
		set
		{
			pickRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserBanPickInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserBanPickInfo(SC_UpdateUserBanPickInfo other)
		: this()
	{
		index_ = other.index_;
		pickRoleId_ = other.pickRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserBanPickInfo Clone()
	{
		return new SC_UpdateUserBanPickInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateUserBanPickInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateUserBanPickInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (PickRoleId != other.PickRoleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (PickRoleId != 0)
		{
			num ^= PickRoleId.GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Index);
		}
		if (PickRoleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(PickRoleId);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (PickRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PickRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateUserBanPickInfo other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.PickRoleId != 0)
			{
				PickRoleId = other.PickRoleId;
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
				Index = input.ReadInt32();
				break;
			case 16u:
				PickRoleId = input.ReadInt32();
				break;
			}
		}
	}
}
