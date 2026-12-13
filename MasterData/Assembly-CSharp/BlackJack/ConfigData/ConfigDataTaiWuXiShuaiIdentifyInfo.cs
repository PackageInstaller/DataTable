using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiIdentifyInfo : IMessage<ConfigDataTaiWuXiShuaiIdentifyInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiIdentifyInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiIdentifyInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiIdentifyInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiIdentifyInfo>(() => new ConfigDataTaiWuXiShuaiIdentifyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SourceGradeFieldNumber = 3;

	private int SourceGrade_;

	public const int TargetGradeFieldNumber = 4;

	private int TargetGrade_;

	public const int TargetCricketTypeFieldNumber = 5;

	private TaiWuXiShuaiCricketType TargetCricketType_;

	public const int CostItemCountFieldNumber = 6;

	private int CostItemCount_;

	public const int SuccessRateFieldNumber = 7;

	private int SuccessRate_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiIdentifyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiIdentifyInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SourceGrade
	{
		get
		{
			return SourceGrade_;
		}
		set
		{
			SourceGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetGrade
	{
		get
		{
			return TargetGrade_;
		}
		set
		{
			TargetGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TaiWuXiShuaiCricketType TargetCricketType
	{
		get
		{
			return TargetCricketType_;
		}
		set
		{
			TargetCricketType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CostItemCount
	{
		get
		{
			return CostItemCount_;
		}
		set
		{
			CostItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SuccessRate
	{
		get
		{
			return SuccessRate_;
		}
		set
		{
			SuccessRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIdentifyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIdentifyInfo(ConfigDataTaiWuXiShuaiIdentifyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SourceGrade_ = _1.SourceGrade_;
		TargetGrade_ = _1.TargetGrade_;
		TargetCricketType_ = _1.TargetCricketType_;
		CostItemCount_ = _1.CostItemCount_;
		SuccessRate_ = _1.SuccessRate_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiIdentifyInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiIdentifyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiIdentifyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiIdentifyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (SourceGrade != _1.SourceGrade)
		{
			return false;
		}
		if (TargetGrade != _1.TargetGrade)
		{
			return false;
		}
		if (TargetCricketType != _1.TargetCricketType)
		{
			return false;
		}
		if (CostItemCount != _1.CostItemCount)
		{
			return false;
		}
		if (SuccessRate != _1.SuccessRate)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (SourceGrade != 0)
		{
			num ^= SourceGrade.GetHashCode();
		}
		if (TargetGrade != 0)
		{
			num ^= TargetGrade.GetHashCode();
		}
		if (TargetCricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Unknow)
		{
			num ^= TargetCricketType.GetHashCode();
		}
		if (CostItemCount != 0)
		{
			num ^= CostItemCount.GetHashCode();
		}
		if (SuccessRate != 0)
		{
			num ^= SuccessRate.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (SourceGrade != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SourceGrade);
		}
		if (TargetGrade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TargetGrade);
		}
		if (TargetCricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)TargetCricketType);
		}
		if (CostItemCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CostItemCount);
		}
		if (SuccessRate != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(SuccessRate);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (SourceGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceGrade);
		}
		if (TargetGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetGrade);
		}
		if (TargetCricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TargetCricketType);
		}
		if (CostItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostItemCount);
		}
		if (SuccessRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SuccessRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiIdentifyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SourceGrade != 0)
			{
				SourceGrade = _1.SourceGrade;
			}
			if (_1.TargetGrade != 0)
			{
				TargetGrade = _1.TargetGrade;
			}
			if (_1.TargetCricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Unknow)
			{
				TargetCricketType = _1.TargetCricketType;
			}
			if (_1.CostItemCount != 0)
			{
				CostItemCount = _1.CostItemCount;
			}
			if (_1.SuccessRate != 0)
			{
				SuccessRate = _1.SuccessRate;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				SourceGrade = _1.ReadInt32();
				break;
			case 32u:
				TargetGrade = _1.ReadInt32();
				break;
			case 40u:
				TargetCricketType_ = (TaiWuXiShuaiCricketType)_1.ReadEnum();
				break;
			case 48u:
				CostItemCount = _1.ReadInt32();
				break;
			case 56u:
				SuccessRate = _1.ReadInt32();
				break;
			}
		}
	}
}
