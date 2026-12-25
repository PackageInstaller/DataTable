using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftBattleSectionRaidReq : IMessage<RiftBattleSectionRaidReq>, IMessage, IEquatable<RiftBattleSectionRaidReq>, IDeepCloneable<RiftBattleSectionRaidReq>
{
	private static readonly MessageParser<RiftBattleSectionRaidReq> _parser = new MessageParser<RiftBattleSectionRaidReq>(() => new RiftBattleSectionRaidReq());

	private UnknownFieldSet _unknownFields;

	public const int SectionIdFieldNumber = 1;

	private int SectionId_;

	public const int NumsFieldNumber = 2;

	private int Nums_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftBattleSectionRaidReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Nums
	{
		get
		{
			return Nums_;
		}
		set
		{
			Nums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionRaidReq()
	{
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionRaidReq(RiftBattleSectionRaidReq p1)
		: this()
	{
		SectionId_ = p1.SectionId_;
		Nums_ = p1.Nums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionRaidReq Clone()
	{
		return new RiftBattleSectionRaidReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftBattleSectionRaidReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftBattleSectionRaidReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (Nums != p1.Nums)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (Nums != 0)
		{
			num ^= Nums.GetHashCode();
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
		if (SectionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SectionId);
		}
		if (Nums != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Nums);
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
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (Nums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Nums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftBattleSectionRaidReq p1)
	{
		if (p1 != null)
		{
			if (p1.SectionId != 0)
			{
				SectionId = p1.SectionId;
			}
			if (p1.Nums != 0)
			{
				Nums = p1.Nums;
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
				SectionId = p1.ReadInt32();
				break;
			case 16u:
				Nums = p1.ReadInt32();
				break;
			}
		}
	}
}
