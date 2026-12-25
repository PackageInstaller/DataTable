using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoSoulSlotInfo : IMessage<ProFaBaoSoulSlotInfo>, IMessage, IEquatable<ProFaBaoSoulSlotInfo>, IDeepCloneable<ProFaBaoSoulSlotInfo>
{
	private static readonly MessageParser<ProFaBaoSoulSlotInfo> _parser = new MessageParser<ProFaBaoSoulSlotInfo>(() => new ProFaBaoSoulSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int UnlockFieldNumber = 2;

	private bool Unlock_;

	public const int LinbaoIdFieldNumber = 3;

	private int LinbaoId_;

	public const int LinbaoHandBookIdFieldNumber = 4;

	private int LinbaoHandBookId_;

	public const int PointLevelFieldNumber = 5;

	private int PointLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoSoulSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(331);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Unlock
	{
		get
		{
			return Unlock_;
		}
		set
		{
			Unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LinbaoId
	{
		get
		{
			return LinbaoId_;
		}
		set
		{
			LinbaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LinbaoHandBookId
	{
		get
		{
			return LinbaoHandBookId_;
		}
		set
		{
			LinbaoHandBookId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PointLevel
	{
		get
		{
			return PointLevel_;
		}
		set
		{
			PointLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFaBaoSoulSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoSoulSlotInfo(ProFaBaoSoulSlotInfo p1)
		: this()
	{
		SlotId_ = p1.SlotId_;
		Unlock_ = p1.Unlock_;
		LinbaoId_ = p1.LinbaoId_;
		LinbaoHandBookId_ = p1.LinbaoHandBookId_;
		PointLevel_ = p1.PointLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoSoulSlotInfo Clone()
	{
		return new ProFaBaoSoulSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoSoulSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoSoulSlotInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (Unlock != p1.Unlock)
		{
			return false;
		}
		if (LinbaoId != p1.LinbaoId)
		{
			return false;
		}
		if (LinbaoHandBookId != p1.LinbaoHandBookId)
		{
			return false;
		}
		if (PointLevel != p1.PointLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		if (LinbaoId != 0)
		{
			num ^= LinbaoId.GetHashCode();
		}
		if (LinbaoHandBookId != 0)
		{
			num ^= LinbaoHandBookId.GetHashCode();
		}
		if (PointLevel != 0)
		{
			num ^= PointLevel.GetHashCode();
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
		if (SlotId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotId);
		}
		if (Unlock)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Unlock);
		}
		if (LinbaoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LinbaoId);
		}
		if (LinbaoHandBookId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LinbaoHandBookId);
		}
		if (PointLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PointLevel);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (Unlock)
		{
			num += 2;
		}
		if (LinbaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinbaoId);
		}
		if (LinbaoHandBookId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinbaoHandBookId);
		}
		if (PointLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PointLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoSoulSlotInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.Unlock)
			{
				Unlock = p1.Unlock;
			}
			if (p1.LinbaoId != 0)
			{
				LinbaoId = p1.LinbaoId;
			}
			if (p1.LinbaoHandBookId != 0)
			{
				LinbaoHandBookId = p1.LinbaoHandBookId;
			}
			if (p1.PointLevel != 0)
			{
				PointLevel = p1.PointLevel;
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
				SlotId = p1.ReadInt32();
				break;
			case 16u:
				Unlock = p1.ReadBool();
				break;
			case 24u:
				LinbaoId = p1.ReadInt32();
				break;
			case 32u:
				LinbaoHandBookId = p1.ReadInt32();
				break;
			case 40u:
				PointLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
