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
	public ProFaBaoSoulSlotInfo(ProFaBaoSoulSlotInfo _1)
		: this()
	{
		SlotId_ = _1.SlotId_;
		Unlock_ = _1.Unlock_;
		LinbaoId_ = _1.LinbaoId_;
		LinbaoHandBookId_ = _1.LinbaoHandBookId_;
		PointLevel_ = _1.PointLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoSoulSlotInfo Clone()
	{
		return new ProFaBaoSoulSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFaBaoSoulSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoSoulSlotInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SlotId != _1.SlotId)
		{
			return false;
		}
		if (Unlock != _1.Unlock)
		{
			return false;
		}
		if (LinbaoId != _1.LinbaoId)
		{
			return false;
		}
		if (LinbaoHandBookId != _1.LinbaoHandBookId)
		{
			return false;
		}
		if (PointLevel != _1.PointLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SlotId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SlotId);
		}
		if (Unlock)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Unlock);
		}
		if (LinbaoId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LinbaoId);
		}
		if (LinbaoHandBookId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LinbaoHandBookId);
		}
		if (PointLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PointLevel);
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
	public void MergeFrom(ProFaBaoSoulSlotInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.Unlock)
			{
				Unlock = _1.Unlock;
			}
			if (_1.LinbaoId != 0)
			{
				LinbaoId = _1.LinbaoId;
			}
			if (_1.LinbaoHandBookId != 0)
			{
				LinbaoHandBookId = _1.LinbaoHandBookId;
			}
			if (_1.PointLevel != 0)
			{
				PointLevel = _1.PointLevel;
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
				SlotId = _1.ReadInt32();
				break;
			case 16u:
				Unlock = _1.ReadBool();
				break;
			case 24u:
				LinbaoId = _1.ReadInt32();
				break;
			case 32u:
				LinbaoHandBookId = _1.ReadInt32();
				break;
			case 40u:
				PointLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
