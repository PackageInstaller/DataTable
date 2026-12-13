using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TaiWuXSInitCricketInfo : IMessage<TaiWuXSInitCricketInfo>, IMessage, IEquatable<TaiWuXSInitCricketInfo>, IDeepCloneable<TaiWuXSInitCricketInfo>
{
	private static readonly MessageParser<TaiWuXSInitCricketInfo> _parser = new MessageParser<TaiWuXSInitCricketInfo>(() => new TaiWuXSInitCricketInfo());

	private UnknownFieldSet _unknownFields;

	public const int RareCricketIdFieldNumber = 1;

	private int RareCricketId_;

	public const int TrueColorIdFieldNumber = 2;

	private int TrueColorId_;

	public const int NormalColorIdFieldNumber = 3;

	private int NormalColorId_;

	public const int NormalPartIdFieldNumber = 4;

	private int NormalPartId_;

	public const int FromCatchNodeIdFieldNumber = 5;

	private int FromCatchNodeId_;

	public const int FromCatchPointIdFieldNumber = 6;

	private int FromCatchPointId_;

	[DebuggerNonUserCode]
	public static MessageParser<TaiWuXSInitCricketInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(214);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RareCricketId
	{
		get
		{
			return RareCricketId_;
		}
		set
		{
			RareCricketId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrueColorId
	{
		get
		{
			return TrueColorId_;
		}
		set
		{
			TrueColorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalColorId
	{
		get
		{
			return NormalColorId_;
		}
		set
		{
			NormalColorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalPartId
	{
		get
		{
			return NormalPartId_;
		}
		set
		{
			NormalPartId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FromCatchNodeId
	{
		get
		{
			return FromCatchNodeId_;
		}
		set
		{
			FromCatchNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FromCatchPointId
	{
		get
		{
			return FromCatchPointId_;
		}
		set
		{
			FromCatchPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXSInitCricketInfo()
	{
	}

	[DebuggerNonUserCode]
	public TaiWuXSInitCricketInfo(TaiWuXSInitCricketInfo _1)
		: this()
	{
		RareCricketId_ = _1.RareCricketId_;
		TrueColorId_ = _1.TrueColorId_;
		NormalColorId_ = _1.NormalColorId_;
		NormalPartId_ = _1.NormalPartId_;
		FromCatchNodeId_ = _1.FromCatchNodeId_;
		FromCatchPointId_ = _1.FromCatchPointId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXSInitCricketInfo Clone()
	{
		return new TaiWuXSInitCricketInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TaiWuXSInitCricketInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXSInitCricketInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RareCricketId != _1.RareCricketId)
		{
			return false;
		}
		if (TrueColorId != _1.TrueColorId)
		{
			return false;
		}
		if (NormalColorId != _1.NormalColorId)
		{
			return false;
		}
		if (NormalPartId != _1.NormalPartId)
		{
			return false;
		}
		if (FromCatchNodeId != _1.FromCatchNodeId)
		{
			return false;
		}
		if (FromCatchPointId != _1.FromCatchPointId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RareCricketId != 0)
		{
			num ^= RareCricketId.GetHashCode();
		}
		if (TrueColorId != 0)
		{
			num ^= TrueColorId.GetHashCode();
		}
		if (NormalColorId != 0)
		{
			num ^= NormalColorId.GetHashCode();
		}
		if (NormalPartId != 0)
		{
			num ^= NormalPartId.GetHashCode();
		}
		if (FromCatchNodeId != 0)
		{
			num ^= FromCatchNodeId.GetHashCode();
		}
		if (FromCatchPointId != 0)
		{
			num ^= FromCatchPointId.GetHashCode();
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
		if (RareCricketId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RareCricketId);
		}
		if (TrueColorId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TrueColorId);
		}
		if (NormalColorId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NormalColorId);
		}
		if (NormalPartId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NormalPartId);
		}
		if (FromCatchNodeId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FromCatchNodeId);
		}
		if (FromCatchPointId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(FromCatchPointId);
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
		if (RareCricketId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RareCricketId);
		}
		if (TrueColorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrueColorId);
		}
		if (NormalColorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalColorId);
		}
		if (NormalPartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalPartId);
		}
		if (FromCatchNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromCatchNodeId);
		}
		if (FromCatchPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromCatchPointId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaiWuXSInitCricketInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RareCricketId != 0)
			{
				RareCricketId = _1.RareCricketId;
			}
			if (_1.TrueColorId != 0)
			{
				TrueColorId = _1.TrueColorId;
			}
			if (_1.NormalColorId != 0)
			{
				NormalColorId = _1.NormalColorId;
			}
			if (_1.NormalPartId != 0)
			{
				NormalPartId = _1.NormalPartId;
			}
			if (_1.FromCatchNodeId != 0)
			{
				FromCatchNodeId = _1.FromCatchNodeId;
			}
			if (_1.FromCatchPointId != 0)
			{
				FromCatchPointId = _1.FromCatchPointId;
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
				RareCricketId = _1.ReadInt32();
				break;
			case 16u:
				TrueColorId = _1.ReadInt32();
				break;
			case 24u:
				NormalColorId = _1.ReadInt32();
				break;
			case 32u:
				NormalPartId = _1.ReadInt32();
				break;
			case 40u:
				FromCatchNodeId = _1.ReadInt32();
				break;
			case 48u:
				FromCatchPointId = _1.ReadInt32();
				break;
			}
		}
	}
}
