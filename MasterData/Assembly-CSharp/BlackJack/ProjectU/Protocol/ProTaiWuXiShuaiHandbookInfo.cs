using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiHandbookInfo : IMessage<ProTaiWuXiShuaiHandbookInfo>, IMessage, IEquatable<ProTaiWuXiShuaiHandbookInfo>, IDeepCloneable<ProTaiWuXiShuaiHandbookInfo>
{
	private static readonly MessageParser<ProTaiWuXiShuaiHandbookInfo> _parser = new MessageParser<ProTaiWuXiShuaiHandbookInfo>(() => new ProTaiWuXiShuaiHandbookInfo());

	private UnknownFieldSet _unknownFields;

	public const int CricketTypeFieldNumber = 1;

	private int CricketType_;

	public const int ColorIdFieldNumber = 2;

	private int ColorId_;

	public const int PartIdFieldNumber = 3;

	private int PartId_;

	public const int SpecialIdFieldNumber = 4;

	private int SpecialId_;

	public const int CountFieldNumber = 5;

	private int Count_;

	public const int GradeFieldNumber = 6;

	private int Grade_;

	public const int FirstGotTimeFieldNumber = 7;

	private int FirstGotTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiHandbookInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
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
	public int FirstGotTime
	{
		get
		{
			return FirstGotTime_;
		}
		set
		{
			FirstGotTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiHandbookInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiHandbookInfo(ProTaiWuXiShuaiHandbookInfo p1)
		: this()
	{
		CricketType_ = p1.CricketType_;
		ColorId_ = p1.ColorId_;
		PartId_ = p1.PartId_;
		SpecialId_ = p1.SpecialId_;
		Count_ = p1.Count_;
		Grade_ = p1.Grade_;
		FirstGotTime_ = p1.FirstGotTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiHandbookInfo Clone()
	{
		return new ProTaiWuXiShuaiHandbookInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiHandbookInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiHandbookInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (Count != p1.Count)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (FirstGotTime != p1.FirstGotTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (FirstGotTime != 0)
		{
			num ^= FirstGotTime.GetHashCode();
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
		if (CricketType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CricketType);
		}
		if (ColorId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ColorId);
		}
		if (PartId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PartId);
		}
		if (SpecialId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SpecialId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Count);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Grade);
		}
		if (FirstGotTime != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(FirstGotTime);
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
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (FirstGotTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstGotTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiHandbookInfo p1)
	{
		if (p1 != null)
		{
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
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.FirstGotTime != 0)
			{
				FirstGotTime = p1.FirstGotTime;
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
				CricketType = p1.ReadInt32();
				break;
			case 16u:
				ColorId = p1.ReadInt32();
				break;
			case 24u:
				PartId = p1.ReadInt32();
				break;
			case 32u:
				SpecialId = p1.ReadInt32();
				break;
			case 40u:
				Count = p1.ReadInt32();
				break;
			case 48u:
				Grade = p1.ReadInt32();
				break;
			case 56u:
				FirstGotTime = p1.ReadInt32();
				break;
			}
		}
	}
}
