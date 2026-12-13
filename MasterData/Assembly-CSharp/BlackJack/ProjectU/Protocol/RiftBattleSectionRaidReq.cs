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
	public RiftBattleSectionRaidReq(RiftBattleSectionRaidReq _1)
		: this()
	{
		SectionId_ = _1.SectionId_;
		Nums_ = _1.Nums_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionRaidReq Clone()
	{
		return new RiftBattleSectionRaidReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftBattleSectionRaidReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftBattleSectionRaidReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (Nums != _1.Nums)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SectionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SectionId);
		}
		if (Nums != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Nums);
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
	public void MergeFrom(RiftBattleSectionRaidReq _1)
	{
		if (_1 != null)
		{
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
			}
			if (_1.Nums != 0)
			{
				Nums = _1.Nums;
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
				SectionId = _1.ReadInt32();
				break;
			case 16u:
				Nums = _1.ReadInt32();
				break;
			}
		}
	}
}
