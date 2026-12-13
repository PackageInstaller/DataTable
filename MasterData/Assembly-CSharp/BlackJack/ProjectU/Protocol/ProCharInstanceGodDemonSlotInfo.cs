using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharInstanceGodDemonSlotInfo : IMessage<ProCharInstanceGodDemonSlotInfo>, IMessage, IEquatable<ProCharInstanceGodDemonSlotInfo>, IDeepCloneable<ProCharInstanceGodDemonSlotInfo>
{
	private static readonly MessageParser<ProCharInstanceGodDemonSlotInfo> _parser = new MessageParser<ProCharInstanceGodDemonSlotInfo>(() => new ProCharInstanceGodDemonSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int JoinCharIdFieldNumber = 2;

	private int JoinCharId_;

	public const int SlotRatioIdFieldNumber = 3;

	private int SlotRatioId_;

	public const int DisplayOrderFieldNumber = 4;

	private int DisplayOrder_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharInstanceGodDemonSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(36);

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
	public int JoinCharId
	{
		get
		{
			return JoinCharId_;
		}
		set
		{
			JoinCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SlotRatioId
	{
		get
		{
			return SlotRatioId_;
		}
		set
		{
			SlotRatioId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DisplayOrder
	{
		get
		{
			return DisplayOrder_;
		}
		set
		{
			DisplayOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharInstanceGodDemonSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharInstanceGodDemonSlotInfo(ProCharInstanceGodDemonSlotInfo _1)
		: this()
	{
		SlotId_ = _1.SlotId_;
		JoinCharId_ = _1.JoinCharId_;
		SlotRatioId_ = _1.SlotRatioId_;
		DisplayOrder_ = _1.DisplayOrder_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharInstanceGodDemonSlotInfo Clone()
	{
		return new ProCharInstanceGodDemonSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharInstanceGodDemonSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharInstanceGodDemonSlotInfo _1)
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
		if (JoinCharId != _1.JoinCharId)
		{
			return false;
		}
		if (SlotRatioId != _1.SlotRatioId)
		{
			return false;
		}
		if (DisplayOrder != _1.DisplayOrder)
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
		if (JoinCharId != 0)
		{
			num ^= JoinCharId.GetHashCode();
		}
		if (SlotRatioId != 0)
		{
			num ^= SlotRatioId.GetHashCode();
		}
		if (DisplayOrder != 0)
		{
			num ^= DisplayOrder.GetHashCode();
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
		if (JoinCharId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(JoinCharId);
		}
		if (SlotRatioId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SlotRatioId);
		}
		if (DisplayOrder != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DisplayOrder);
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
		if (JoinCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinCharId);
		}
		if (SlotRatioId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotRatioId);
		}
		if (DisplayOrder != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DisplayOrder);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharInstanceGodDemonSlotInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SlotId != 0)
			{
				SlotId = _1.SlotId;
			}
			if (_1.JoinCharId != 0)
			{
				JoinCharId = _1.JoinCharId;
			}
			if (_1.SlotRatioId != 0)
			{
				SlotRatioId = _1.SlotRatioId;
			}
			if (_1.DisplayOrder != 0)
			{
				DisplayOrder = _1.DisplayOrder;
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
				JoinCharId = _1.ReadInt32();
				break;
			case 24u:
				SlotRatioId = _1.ReadInt32();
				break;
			case 32u:
				DisplayOrder = _1.ReadInt32();
				break;
			}
		}
	}
}
