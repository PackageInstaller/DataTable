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
	public ProTaiWuXiShuaiHandbookInfo(ProTaiWuXiShuaiHandbookInfo _1)
		: this()
	{
		CricketType_ = _1.CricketType_;
		ColorId_ = _1.ColorId_;
		PartId_ = _1.PartId_;
		SpecialId_ = _1.SpecialId_;
		Count_ = _1.Count_;
		Grade_ = _1.Grade_;
		FirstGotTime_ = _1.FirstGotTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiHandbookInfo Clone()
	{
		return new ProTaiWuXiShuaiHandbookInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiHandbookInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiHandbookInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (Count != _1.Count)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (FirstGotTime != _1.FirstGotTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CricketType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CricketType);
		}
		if (ColorId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ColorId);
		}
		if (PartId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PartId);
		}
		if (SpecialId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SpecialId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Count);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Grade);
		}
		if (FirstGotTime != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(FirstGotTime);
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
	public void MergeFrom(ProTaiWuXiShuaiHandbookInfo _1)
	{
		if (_1 != null)
		{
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
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.FirstGotTime != 0)
			{
				FirstGotTime = _1.FirstGotTime;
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
				CricketType = _1.ReadInt32();
				break;
			case 16u:
				ColorId = _1.ReadInt32();
				break;
			case 24u:
				PartId = _1.ReadInt32();
				break;
			case 32u:
				SpecialId = _1.ReadInt32();
				break;
			case 40u:
				Count = _1.ReadInt32();
				break;
			case 48u:
				Grade = _1.ReadInt32();
				break;
			case 56u:
				FirstGotTime = _1.ReadInt32();
				break;
			}
		}
	}
}
