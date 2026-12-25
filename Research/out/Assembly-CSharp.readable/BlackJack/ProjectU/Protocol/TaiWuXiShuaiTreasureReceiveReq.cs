using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiTreasureReceiveReq : IMessage<TaiWuXiShuaiTreasureReceiveReq>, IMessage, IEquatable<TaiWuXiShuaiTreasureReceiveReq>, IDeepCloneable<TaiWuXiShuaiTreasureReceiveReq>
{
	private static readonly MessageParser<TaiWuXiShuaiTreasureReceiveReq> _parser = new MessageParser<TaiWuXiShuaiTreasureReceiveReq>(() => new TaiWuXiShuaiTreasureReceiveReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int MapIdFieldNumber = 2;

	private int MapId_;

	public const int TreasureNodeIdFieldNumber = 3;

	private int TreasureNodeId_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiTreasureReceiveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TreasureNodeId
	{
		get
		{
			return TreasureNodeId_;
		}
		set
		{
			TreasureNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiTreasureReceiveReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiTreasureReceiveReq(TaiWuXiShuaiTreasureReceiveReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		MapId_ = p1.MapId_;
		TreasureNodeId_ = p1.TreasureNodeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiTreasureReceiveReq Clone()
	{
		return new TaiWuXiShuaiTreasureReceiveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXiShuaiTreasureReceiveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiTreasureReceiveReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (MapId != p1.MapId)
		{
			return false;
		}
		if (TreasureNodeId != p1.TreasureNodeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (TreasureNodeId != 0)
		{
			num ^= TreasureNodeId.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MapId);
		}
		if (TreasureNodeId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TreasureNodeId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (TreasureNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureNodeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiTreasureReceiveReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.MapId != 0)
			{
				MapId = p1.MapId;
			}
			if (p1.TreasureNodeId != 0)
			{
				TreasureNodeId = p1.TreasureNodeId;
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				MapId = p1.ReadInt32();
				break;
			case 24u:
				TreasureNodeId = p1.ReadInt32();
				break;
			}
		}
	}
}
