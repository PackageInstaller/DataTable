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
	public LimitTreasureInfo(LimitTreasureInfo _1)
		: this()
	{
		TId_ = _1.TId_;
		StartWeeks_ = _1.StartWeeks_;
		EndWeeks_ = _1.EndWeeks_;
		PassRecordNum_ = _1.PassRecordNum_;
		DropID_ = _1.DropID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LimitTreasureInfo Clone()
	{
		return new LimitTreasureInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LimitTreasureInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LimitTreasureInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TId != _1.TId)
		{
			return false;
		}
		if (StartWeeks != _1.StartWeeks)
		{
			return false;
		}
		if (EndWeeks != _1.EndWeeks)
		{
			return false;
		}
		if (PassRecordNum != _1.PassRecordNum)
		{
			return false;
		}
		if (DropID != _1.DropID)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TId);
		}
		if (StartWeeks != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StartWeeks);
		}
		if (EndWeeks != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EndWeeks);
		}
		if (PassRecordNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PassRecordNum);
		}
		if (DropID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DropID);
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
	public void MergeFrom(LimitTreasureInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TId != 0)
			{
				TId = _1.TId;
			}
			if (_1.StartWeeks != 0)
			{
				StartWeeks = _1.StartWeeks;
			}
			if (_1.EndWeeks != 0)
			{
				EndWeeks = _1.EndWeeks;
			}
			if (_1.PassRecordNum != 0)
			{
				PassRecordNum = _1.PassRecordNum;
			}
			if (_1.DropID != 0)
			{
				DropID = _1.DropID;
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
				TId = _1.ReadInt32();
				break;
			case 16u:
				StartWeeks = _1.ReadInt32();
				break;
			case 24u:
				EndWeeks = _1.ReadInt32();
				break;
			case 32u:
				PassRecordNum = _1.ReadInt32();
				break;
			case 40u:
				DropID = _1.ReadInt32();
				break;
			}
		}
	}
}
