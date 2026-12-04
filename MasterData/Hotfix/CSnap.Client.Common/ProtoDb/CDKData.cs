using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class CDKData : IMessage<CDKData>, IMessage, IEquatable<CDKData>, IDeepCloneable<CDKData>
{
	private static readonly MessageParser<CDKData> _parser = new MessageParser<CDKData>(() => new CDKData());

	private UnknownFieldSet _unknownFields;

	public const int KeyFieldNumber = 1;

	private string key_ = "";

	public const int UsedUserFieldNumber = 2;

	private uint usedUser_;

	public const int UsedCountFieldNumber = 3;

	private int usedCount_;

	[DebuggerNonUserCode]
	public static MessageParser<CDKData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CdkReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Key
	{
		get
		{
			return key_;
		}
		set
		{
			key_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint UsedUser
	{
		get
		{
			return usedUser_;
		}
		set
		{
			usedUser_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UsedCount
	{
		get
		{
			return usedCount_;
		}
		set
		{
			usedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CDKData()
	{
	}

	[DebuggerNonUserCode]
	public CDKData(CDKData other)
		: this()
	{
		key_ = other.key_;
		usedUser_ = other.usedUser_;
		usedCount_ = other.usedCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CDKData Clone()
	{
		return new CDKData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CDKData);
	}

	[DebuggerNonUserCode]
	public bool Equals(CDKData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Key != other.Key)
		{
			return false;
		}
		if (UsedUser != other.UsedUser)
		{
			return false;
		}
		if (UsedCount != other.UsedCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Key.Length != 0)
		{
			num ^= Key.GetHashCode();
		}
		if (UsedUser != 0)
		{
			num ^= UsedUser.GetHashCode();
		}
		if (UsedCount != 0)
		{
			num ^= UsedCount.GetHashCode();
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
		if (Key.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Key);
		}
		if (UsedUser != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(UsedUser);
		}
		if (UsedCount != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(UsedCount);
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
		if (Key.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Key);
		}
		if (UsedUser != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UsedUser);
		}
		if (UsedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CDKData other)
	{
		if (other != null)
		{
			if (other.Key.Length != 0)
			{
				Key = other.Key;
			}
			if (other.UsedUser != 0)
			{
				UsedUser = other.UsedUser;
			}
			if (other.UsedCount != 0)
			{
				UsedCount = other.UsedCount;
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
			case 10u:
				Key = input.ReadString();
				break;
			case 16u:
				UsedUser = input.ReadUInt32();
				break;
			case 24u:
				UsedCount = input.ReadInt32();
				break;
			}
		}
	}
}
