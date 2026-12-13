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
	public ProTaiWuXiShuaiCricketInfo(ProTaiWuXiShuaiCricketInfo _1)
		: this()
	{
		CricketUid_ = _1.CricketUid_;
		CricketType_ = _1.CricketType_;
		ColorId_ = _1.ColorId_;
		PartId_ = _1.PartId_;
		SpecialId_ = _1.SpecialId_;
		Grade_ = _1.Grade_;
		Identified_ = _1.Identified_;
		GotTime_ = _1.GotTime_;
		FromCatchNodeId_ = _1.FromCatchNodeId_;
		FromCatchPointId_ = _1.FromCatchPointId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiCricketInfo Clone()
	{
		return new ProTaiWuXiShuaiCricketInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiCricketInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CricketUid != _1.CricketUid)
		{
			return false;
		}
		if (CricketType != _1.CricketType)
		{
			return false;
		}
		if (ColorId != _1.ColorId)
		{
			return false;
		}
		if (PartId != _1.PartId)
		{
			return false;
		}
		if (SpecialId != _1.SpecialId)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (Identified != _1.Identified)
		{
			return false;
		}
		if (GotTime != _1.GotTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CricketUid != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(CricketUid);
		}
		if (CricketType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CricketType);
		}
		if (ColorId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ColorId);
		}
		if (PartId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PartId);
		}
		if (SpecialId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SpecialId);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Grade);
		}
		if (Identified)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(Identified);
		}
		if (GotTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(GotTime);
		}
		if (FromCatchNodeId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(FromCatchNodeId);
		}
		if (FromCatchPointId != 0)
		{
			_1.WriteRawTag(80);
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
	public void MergeFrom(ProTaiWuXiShuaiCricketInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CricketUid != 0L)
			{
				CricketUid = _1.CricketUid;
			}
			if (_1.CricketType != 0)
			{
				CricketType = _1.CricketType;
			}
			if (_1.ColorId != 0)
			{
				ColorId = _1.ColorId;
			}
			if (_1.PartId != 0)
			{
				PartId = _1.PartId;
			}
			if (_1.SpecialId != 0)
			{
				SpecialId = _1.SpecialId;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.Identified)
			{
				Identified = _1.Identified;
			}
			if (_1.GotTime != 0)
			{
				GotTime = _1.GotTime;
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
				CricketUid = _1.ReadInt64();
				break;
			case 16u:
				CricketType = _1.ReadInt32();
				break;
			case 24u:
				ColorId = _1.ReadInt32();
				break;
			case 32u:
				PartId = _1.ReadInt32();
				break;
			case 40u:
				SpecialId = _1.ReadInt32();
				break;
			case 48u:
				Grade = _1.ReadInt32();
				break;
			case 56u:
				Identified = _1.ReadBool();
				break;
			case 64u:
				GotTime = _1.ReadInt32();
				break;
			case 72u:
				FromCatchNodeId = _1.ReadInt32();
				break;
			case 80u:
				FromCatchPointId = _1.ReadInt32();
				break;
			}
		}
	}
}
