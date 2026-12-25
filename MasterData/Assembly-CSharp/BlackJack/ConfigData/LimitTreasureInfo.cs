using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LimitTreasureInfo : IMessage<LimitTreasureInfo>, IMessage, IEquatable<LimitTreasureInfo>, IDeepCloneable<LimitTreasureInfo>
{
	private static readonly MessageParser<LimitTreasureInfo> _parser = new MessageParser<LimitTreasureInfo>(() => new LimitTreasureInfo());

	private UnknownFieldSet _unknownFields;

	public const int TIdFieldNumber = 1;

	private int TId_;

	public const int StartWeeksFieldNumber = 2;

	private int StartWeeks_;

	public const int EndWeeksFieldNumber = 3;

	private int EndWeeks_;

	public const int PassRecordNumFieldNumber = 4;

	private int PassRecordNum_;

	public const int DropIDFieldNumber = 5;

	private int DropID_;

	[DebuggerNonUserCode]
	public static MessageParser<LimitTreasureInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(139);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TId
	{
		get
		{
			return TId_;
		}
		set
		{
			TId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartWeeks
	{
		get
		{
			return StartWeeks_;
		}
		set
		{
			StartWeeks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndWeeks
	{
		get
		{
			return EndWeeks_;
		}
		set
		{
			EndWeeks_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PassRecordNum
	{
		get
		{
			return PassRecordNum_;
		}
		set
		{
			PassRecordNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropID
	{
		get
		{
			return DropID_;
		}
		set
		{
			DropID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LimitTreasureInfo()
	{
	}

	[DebuggerNonUserCode]
	public LimitTreasureInfo(LimitTreasureInfo p1)
		: this()
	{
		TId_ = p1.TId_;
		StartWeeks_ = p1.StartWeeks_;
		EndWeeks_ = p1.EndWeeks_;
		PassRecordNum_ = p1.PassRecordNum_;
		DropID_ = p1.DropID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LimitTreasureInfo Clone()
	{
		return new LimitTreasureInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LimitTreasureInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LimitTreasureInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TId != p1.TId)
		{
			return false;
		}
		if (StartWeeks != p1.StartWeeks)
		{
			return false;
		}
		if (EndWeeks != p1.EndWeeks)
		{
			return false;
		}
		if (PassRecordNum != p1.PassRecordNum)
		{
			return false;
		}
		if (DropID != p1.DropID)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TId != 0)
		{
			num ^= TId.GetHashCode();
		}
		if (StartWeeks != 0)
		{
			num ^= StartWeeks.GetHashCode();
		}
		if (EndWeeks != 0)
		{
			num ^= EndWeeks.GetHashCode();
		}
		if (PassRecordNum != 0)
		{
			num ^= PassRecordNum.GetHashCode();
		}
		if (DropID != 0)
		{
			num ^= DropID.GetHashCode();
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
		if (TId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TId);
		}
		if (StartWeeks != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(StartWeeks);
		}
		if (EndWeeks != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EndWeeks);
		}
		if (PassRecordNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PassRecordNum);
		}
		if (DropID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DropID);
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
		if (TId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TId);
		}
		if (StartWeeks != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartWeeks);
		}
		if (EndWeeks != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndWeeks);
		}
		if (PassRecordNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassRecordNum);
		}
		if (DropID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LimitTreasureInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TId != 0)
			{
				TId = p1.TId;
			}
			if (p1.StartWeeks != 0)
			{
				StartWeeks = p1.StartWeeks;
			}
			if (p1.EndWeeks != 0)
			{
				EndWeeks = p1.EndWeeks;
			}
			if (p1.PassRecordNum != 0)
			{
				PassRecordNum = p1.PassRecordNum;
			}
			if (p1.DropID != 0)
			{
				DropID = p1.DropID;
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
				TId = p1.ReadInt32();
				break;
			case 16u:
				StartWeeks = p1.ReadInt32();
				break;
			case 24u:
				EndWeeks = p1.ReadInt32();
				break;
			case 32u:
				PassRecordNum = p1.ReadInt32();
				break;
			case 40u:
				DropID = p1.ReadInt32();
				break;
			}
		}
	}
}
