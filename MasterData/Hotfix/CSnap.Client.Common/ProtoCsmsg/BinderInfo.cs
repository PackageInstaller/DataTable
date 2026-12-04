using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class BinderInfo : IMessage<BinderInfo>, IMessage, IEquatable<BinderInfo>, IDeepCloneable<BinderInfo>
{
	private static readonly MessageParser<BinderInfo> _parser = new MessageParser<BinderInfo>(() => new BinderInfo());

	private UnknownFieldSet _unknownFields;

	public const int UidFieldNumber = 1;

	private uint uid_;

	public const int SingleBattleCountFieldNumber = 2;

	private int singleBattleCount_;

	public const int TogetherBattleCountFieldNumber = 3;

	private int togetherBattleCount_;

	public const int HasRewardedFieldNumber = 5;

	private bool hasRewarded_;

	[DebuggerNonUserCode]
	public static MessageParser<BinderInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivitySocialFissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Uid
	{
		get
		{
			return uid_;
		}
		set
		{
			uid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SingleBattleCount
	{
		get
		{
			return singleBattleCount_;
		}
		set
		{
			singleBattleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TogetherBattleCount
	{
		get
		{
			return togetherBattleCount_;
		}
		set
		{
			togetherBattleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HasRewarded
	{
		get
		{
			return hasRewarded_;
		}
		set
		{
			hasRewarded_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BinderInfo()
	{
	}

	[DebuggerNonUserCode]
	public BinderInfo(BinderInfo other)
		: this()
	{
		uid_ = other.uid_;
		singleBattleCount_ = other.singleBattleCount_;
		togetherBattleCount_ = other.togetherBattleCount_;
		hasRewarded_ = other.hasRewarded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public BinderInfo Clone()
	{
		return new BinderInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as BinderInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BinderInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Uid != other.Uid)
		{
			return false;
		}
		if (SingleBattleCount != other.SingleBattleCount)
		{
			return false;
		}
		if (TogetherBattleCount != other.TogetherBattleCount)
		{
			return false;
		}
		if (HasRewarded != other.HasRewarded)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Uid != 0)
		{
			num ^= Uid.GetHashCode();
		}
		if (SingleBattleCount != 0)
		{
			num ^= SingleBattleCount.GetHashCode();
		}
		if (TogetherBattleCount != 0)
		{
			num ^= TogetherBattleCount.GetHashCode();
		}
		if (HasRewarded)
		{
			num ^= HasRewarded.GetHashCode();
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
		if (Uid != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Uid);
		}
		if (SingleBattleCount != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(SingleBattleCount);
		}
		if (TogetherBattleCount != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(TogetherBattleCount);
		}
		if (HasRewarded)
		{
			output.WriteRawTag(40);
			output.WriteBool(HasRewarded);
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
		if (Uid != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Uid);
		}
		if (SingleBattleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SingleBattleCount);
		}
		if (TogetherBattleCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TogetherBattleCount);
		}
		if (HasRewarded)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BinderInfo other)
	{
		if (other != null)
		{
			if (other.Uid != 0)
			{
				Uid = other.Uid;
			}
			if (other.SingleBattleCount != 0)
			{
				SingleBattleCount = other.SingleBattleCount;
			}
			if (other.TogetherBattleCount != 0)
			{
				TogetherBattleCount = other.TogetherBattleCount;
			}
			if (other.HasRewarded)
			{
				HasRewarded = other.HasRewarded;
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
				Uid = input.ReadUInt32();
				break;
			case 16u:
				SingleBattleCount = input.ReadInt32();
				break;
			case 24u:
				TogetherBattleCount = input.ReadInt32();
				break;
			case 40u:
				HasRewarded = input.ReadBool();
				break;
			}
		}
	}
}
