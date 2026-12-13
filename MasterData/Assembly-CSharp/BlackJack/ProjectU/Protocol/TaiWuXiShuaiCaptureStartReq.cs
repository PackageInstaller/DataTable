using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TaiWuXiShuaiCaptureStartReq : IMessage<TaiWuXiShuaiCaptureStartReq>, IMessage, IEquatable<TaiWuXiShuaiCaptureStartReq>, IDeepCloneable<TaiWuXiShuaiCaptureStartReq>
{
	private static readonly MessageParser<TaiWuXiShuaiCaptureStartReq> _parser = new MessageParser<TaiWuXiShuaiCaptureStartReq>(() => new TaiWuXiShuaiCaptureStartReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int MapIdFieldNumber = 2;

	private int MapId_;

	public const int CatchNodeIdFieldNumber = 3;

	private int CatchNodeId_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXiShuaiCaptureStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int CatchNodeId
	{
		get
		{
			return CatchNodeId_;
		}
		set
		{
			CatchNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureStartReq()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureStartReq(TaiWuXiShuaiCaptureStartReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		MapId_ = _1.MapId_;
		CatchNodeId_ = _1.CatchNodeId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCaptureStartReq Clone()
	{
		return new TaiWuXiShuaiCaptureStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXiShuaiCaptureStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXiShuaiCaptureStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (CatchNodeId != _1.CatchNodeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (CatchNodeId != 0)
		{
			num ^= CatchNodeId.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (MapId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MapId);
		}
		if (CatchNodeId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CatchNodeId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (CatchNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CatchNodeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXiShuaiCaptureStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.MapId != 0)
			{
				MapId = _1.MapId;
			}
			if (_1.CatchNodeId != 0)
			{
				CatchNodeId = _1.CatchNodeId;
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				MapId = _1.ReadInt32();
				break;
			case 24u:
				CatchNodeId = _1.ReadInt32();
				break;
			}
		}
	}
}
