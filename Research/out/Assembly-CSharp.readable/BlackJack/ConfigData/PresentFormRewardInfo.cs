using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class PresentFormRewardInfo : IMessage<PresentFormRewardInfo>, IMessage, IEquatable<PresentFormRewardInfo>, IDeepCloneable<PresentFormRewardInfo>
{
	private static readonly MessageParser<PresentFormRewardInfo> _parser = new MessageParser<PresentFormRewardInfo>(() => new PresentFormRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int SelectCountFieldNumber = 1;

	private int SelectCount_;

	public const int RewardDropIdFieldNumber = 2;

	private int RewardDropId_;

	[DebuggerNonUserCode]
	public static MessageParser<PresentFormRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(170);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SelectCount
	{
		get
		{
			return SelectCount_;
		}
		set
		{
			SelectCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PresentFormRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public PresentFormRewardInfo(PresentFormRewardInfo p1)
		: this()
	{
		SelectCount_ = p1.SelectCount_;
		RewardDropId_ = p1.RewardDropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PresentFormRewardInfo Clone()
	{
		return new PresentFormRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PresentFormRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(PresentFormRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SelectCount != p1.SelectCount)
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectCount != 0)
		{
			num ^= SelectCount.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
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
		if (SelectCount != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SelectCount);
		}
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardDropId);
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
		if (SelectCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCount);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PresentFormRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SelectCount != 0)
			{
				SelectCount = p1.SelectCount;
			}
			if (p1.RewardDropId != 0)
			{
				RewardDropId = p1.RewardDropId;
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
				SelectCount = p1.ReadInt32();
				break;
			case 16u:
				RewardDropId = p1.ReadInt32();
				break;
			}
		}
	}
}
