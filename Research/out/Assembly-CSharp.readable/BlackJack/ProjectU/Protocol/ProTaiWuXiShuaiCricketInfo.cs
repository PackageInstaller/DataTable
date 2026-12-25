using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiCricketInfo : IMessage<ProTaiWuXiShuaiCricketInfo>, IMessage, IEquatable<ProTaiWuXiShuaiCricketInfo>, IDeepCloneable<ProTaiWuXiShuaiCricketInfo>
{
	private static readonly MessageParser<ProTaiWuXiShuaiCricketInfo> _parser = new MessageParser<ProTaiWuXiShuaiCricketInfo>(() => new ProTaiWuXiShuaiCricketInfo());

	private UnknownFieldSet _unknownFields;

	public const int CricketUidFieldNumber = 1;

	private long CricketUid_;

	public const int CricketTypeFieldNumber = 2;

	private int CricketType_;

	public const int ColorIdFieldNumber = 3;

	private int ColorId_;

	public const int PartIdFieldNumber = 4;

	private int PartId_;

	public const int SpecialIdFieldNumber = 5;

	private int SpecialId_;

	public const int GradeFieldNumber = 6;

	private int Grade_;

	public const int IdentifiedFieldNumber = 7;

	private bool Identified_;

	public const int GotTimeFieldNumber = 8;

	private int GotTime_;

	public const int FromCatchNodeIdFieldNumber = 9;

	private int FromCatchNodeId_;

	public const int FromCatchPointIdFieldNumber = 10;

	private int FromCatchPointId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiCricketInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long CricketUid
	{
		get
		{
			return CricketUid_;
		}
		set
		{
			CricketUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CricketType
	{
		get
		{
			return CricketType_;
		}
		set
		{
			CricketType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ColorId
	{
		get
		{
			return ColorId_;
		}
		set
		{
			ColorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PartId
	{
		get
		{
			return PartId_;
		}
		set
		{
			PartId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpecialId
	{
		get
		{
			return SpecialId_;
		}
		set
		{
			SpecialId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Identified
	{
		get
		{
			return Identified_;
		}
		set
		{
			Identified_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotTime
	{
		get
		{
			return GotTime_;
		}
		set
		{
			GotTime_ = value;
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
	public ProTaiWuXiShuaiCricketInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCricketInfo(ProTaiWuXiShuaiCricketInfo p1)
		: this()
	{
		CricketUid_ = p1.CricketUid_;
		CricketType_ = p1.CricketType_;
		ColorId_ = p1.ColorId_;
		PartId_ = p1.PartId_;
		SpecialId_ = p1.SpecialId_;
		Grade_ = p1.Grade_;
		Identified_ = p1.Identified_;
		GotTime_ = p1.GotTime_;
		FromCatchNodeId_ = p1.FromCatchNodeId_;
		FromCatchPointId_ = p1.FromCatchPointId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCricketInfo Clone()
	{
		return new ProTaiWuXiShuaiCricketInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiCricketInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CricketUid != p1.CricketUid)
		{
			return false;
		}
		if (CricketType != p1.CricketType)
		{
			return false;
		}
		if (ColorId != p1.ColorId)
		{
			return false;
		}
		if (PartId != p1.PartId)
		{
			return false;
		}
		if (SpecialId != p1.SpecialId)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (Identified != p1.Identified)
		{
			return false;
		}
		if (GotTime != p1.GotTime)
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
		if (CricketUid != 0L)
		{
			num ^= CricketUid.GetHashCode();
		}
		if (CricketType != 0)
		{
			num ^= CricketType.GetHashCode();
		}
		if (ColorId != 0)
		{
			num ^= ColorId.GetHashCode();
		}
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
		}
		if (SpecialId != 0)
		{
			num ^= SpecialId.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (Identified)
		{
			num ^= Identified.GetHashCode();
		}
		if (GotTime != 0)
		{
			num ^= GotTime.GetHashCode();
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
		if (CricketUid != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(CricketUid);
		}
		if (CricketType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CricketType);
		}
		if (ColorId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ColorId);
		}
		if (PartId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PartId);
		}
		if (SpecialId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SpecialId);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Grade);
		}
		if (Identified)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(Identified);
		}
		if (GotTime != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(GotTime);
		}
		if (FromCatchNodeId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(FromCatchNodeId);
		}
		if (FromCatchPointId != 0)
		{
			p1.WriteRawTag(80);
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
		if (CricketUid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CricketUid);
		}
		if (CricketType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CricketType);
		}
		if (ColorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ColorId);
		}
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (SpecialId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecialId);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (Identified)
		{
			num += 2;
		}
		if (GotTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotTime);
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
	public void MergeFrom(ProTaiWuXiShuaiCricketInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CricketUid != 0L)
			{
				CricketUid = p1.CricketUid;
			}
			if (p1.CricketType != 0)
			{
				CricketType = p1.CricketType;
			}
			if (p1.ColorId != 0)
			{
				ColorId = p1.ColorId;
			}
			if (p1.PartId != 0)
			{
				PartId = p1.PartId;
			}
			if (p1.SpecialId != 0)
			{
				SpecialId = p1.SpecialId;
			}
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.Identified)
			{
				Identified = p1.Identified;
			}
			if (p1.GotTime != 0)
			{
				GotTime = p1.GotTime;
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
				CricketUid = p1.ReadInt64();
				break;
			case 16u:
				CricketType = p1.ReadInt32();
				break;
			case 24u:
				ColorId = p1.ReadInt32();
				break;
			case 32u:
				PartId = p1.ReadInt32();
				break;
			case 40u:
				SpecialId = p1.ReadInt32();
				break;
			case 48u:
				Grade = p1.ReadInt32();
				break;
			case 56u:
				Identified = p1.ReadBool();
				break;
			case 64u:
				GotTime = p1.ReadInt32();
				break;
			case 72u:
				FromCatchNodeId = p1.ReadInt32();
				break;
			case 80u:
				FromCatchPointId = p1.ReadInt32();
				break;
			}
		}
	}
}
