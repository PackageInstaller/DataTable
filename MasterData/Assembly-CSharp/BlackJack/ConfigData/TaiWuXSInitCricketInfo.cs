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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(219);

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
	public TaiWuXSInitCricketInfo(TaiWuXSInitCricketInfo p1)
		: this()
	{
		RareCricketId_ = p1.RareCricketId_;
		TrueColorId_ = p1.TrueColorId_;
		NormalColorId_ = p1.NormalColorId_;
		NormalPartId_ = p1.NormalPartId_;
		FromCatchNodeId_ = p1.FromCatchNodeId_;
		FromCatchPointId_ = p1.FromCatchPointId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaiWuXSInitCricketInfo Clone()
	{
		return new TaiWuXSInitCricketInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TaiWuXSInitCricketInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaiWuXSInitCricketInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RareCricketId != p1.RareCricketId)
		{
			return false;
		}
		if (TrueColorId != p1.TrueColorId)
		{
			return false;
		}
		if (NormalColorId != p1.NormalColorId)
		{
			return false;
		}
		if (NormalPartId != p1.NormalPartId)
		{
			return false;
		}
		if (FromCatchNodeId != p1.FromCatchNodeId)
		{
			return false;
		}
		if (FromCatchPointId != p1.FromCatchPointId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RareCricketId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RareCricketId);
		}
		if (TrueColorId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TrueColorId);
		}
		if (NormalColorId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NormalColorId);
		}
		if (NormalPartId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NormalPartId);
		}
		if (FromCatchNodeId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FromCatchNodeId);
		}
		if (FromCatchPointId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FromCatchPointId);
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
	public void MergeFrom(TaiWuXSInitCricketInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RareCricketId != 0)
			{
				RareCricketId = p1.RareCricketId;
			}
			if (p1.TrueColorId != 0)
			{
				TrueColorId = p1.TrueColorId;
			}
			if (p1.NormalColorId != 0)
			{
				NormalColorId = p1.NormalColorId;
			}
			if (p1.NormalPartId != 0)
			{
				NormalPartId = p1.NormalPartId;
			}
			if (p1.FromCatchNodeId != 0)
			{
				FromCatchNodeId = p1.FromCatchNodeId;
			}
			if (p1.FromCatchPointId != 0)
			{
				FromCatchPointId = p1.FromCatchPointId;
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
				RareCricketId = p1.ReadInt32();
				break;
			case 16u:
				TrueColorId = p1.ReadInt32();
				break;
			case 24u:
				NormalColorId = p1.ReadInt32();
				break;
			case 32u:
				NormalPartId = p1.ReadInt32();
				break;
			case 40u:
				FromCatchNodeId = p1.ReadInt32();
				break;
			case 48u:
				FromCatchPointId = p1.ReadInt32();
				break;
			}
		}
	}
}
