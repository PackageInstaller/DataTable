using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFishGameInfo : IMessage<ConfigDataFishGameInfo>, IMessage, IEquatable<ConfigDataFishGameInfo>, IDeepCloneable<ConfigDataFishGameInfo>
{
	private static readonly MessageParser<ConfigDataFishGameInfo> _parser = new MessageParser<ConfigDataFishGameInfo>(() => new ConfigDataFishGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitGroupInfoIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InitGroupInfoId_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> InitGroupInfoId_ = CommonFields.DefaultInts;

	public const int MoveHeightFieldNumber = 4;

	private int MoveHeight_;

	public const int OriginValFieldNumber = 5;

	private int OriginVal_;

	public const int ClickSpeedFieldNumber = 6;

	private int ClickSpeed_;

	public const int AddSpeedFieldNumber = 7;

	private int AddSpeed_;

	public const int MinusSpeedFieldNumber = 8;

	private int MinusSpeed_;

	public const int MaxSpeedFieldNumber = 9;

	private int MaxSpeed_;

	public const int TaskListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_TaskList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> TaskList_ = CommonFields.DefaultInts;

	public const int ReboundCheckSpeedFieldNumber = 11;

	private int ReboundCheckSpeed_;

	public const int ReboundRateFieldNumber = 12;

	private int ReboundRate_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFishGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFishGameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InitGroupInfoId => InitGroupInfoId_;

	[DebuggerNonUserCode]
	public int MoveHeight
	{
		get
		{
			return MoveHeight_;
		}
		set
		{
			MoveHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OriginVal
	{
		get
		{
			return OriginVal_;
		}
		set
		{
			OriginVal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClickSpeed
	{
		get
		{
			return ClickSpeed_;
		}
		set
		{
			ClickSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddSpeed
	{
		get
		{
			return AddSpeed_;
		}
		set
		{
			AddSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinusSpeed
	{
		get
		{
			return MinusSpeed_;
		}
		set
		{
			MinusSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxSpeed
	{
		get
		{
			return MaxSpeed_;
		}
		set
		{
			MaxSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TaskList => TaskList_;

	[DebuggerNonUserCode]
	public int ReboundCheckSpeed
	{
		get
		{
			return ReboundCheckSpeed_;
		}
		set
		{
			ReboundCheckSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReboundRate
	{
		get
		{
			return ReboundRate_;
		}
		set
		{
			ReboundRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFishGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishGameInfo(ConfigDataFishGameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitGroupInfoId_ = p1.InitGroupInfoId_.Clone();
		MoveHeight_ = p1.MoveHeight_;
		OriginVal_ = p1.OriginVal_;
		ClickSpeed_ = p1.ClickSpeed_;
		AddSpeed_ = p1.AddSpeed_;
		MinusSpeed_ = p1.MinusSpeed_;
		MaxSpeed_ = p1.MaxSpeed_;
		TaskList_ = p1.TaskList_.Clone();
		ReboundCheckSpeed_ = p1.ReboundCheckSpeed_;
		ReboundRate_ = p1.ReboundRate_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishGameInfo Clone()
	{
		return new ConfigDataFishGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFishGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishGameInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!InitGroupInfoId_.Equals(p1.InitGroupInfoId_))
		{
			return false;
		}
		if (MoveHeight != p1.MoveHeight)
		{
			return false;
		}
		if (OriginVal != p1.OriginVal)
		{
			return false;
		}
		if (ClickSpeed != p1.ClickSpeed)
		{
			return false;
		}
		if (AddSpeed != p1.AddSpeed)
		{
			return false;
		}
		if (MinusSpeed != p1.MinusSpeed)
		{
			return false;
		}
		if (MaxSpeed != p1.MaxSpeed)
		{
			return false;
		}
		if (!TaskList_.Equals(p1.TaskList_))
		{
			return false;
		}
		if (ReboundCheckSpeed != p1.ReboundCheckSpeed)
		{
			return false;
		}
		if (ReboundRate != p1.ReboundRate)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= InitGroupInfoId_.GetHashCode();
		if (MoveHeight != 0)
		{
			num ^= MoveHeight.GetHashCode();
		}
		if (OriginVal != 0)
		{
			num ^= OriginVal.GetHashCode();
		}
		if (ClickSpeed != 0)
		{
			num ^= ClickSpeed.GetHashCode();
		}
		if (AddSpeed != 0)
		{
			num ^= AddSpeed.GetHashCode();
		}
		if (MinusSpeed != 0)
		{
			num ^= MinusSpeed.GetHashCode();
		}
		if (MaxSpeed != 0)
		{
			num ^= MaxSpeed.GetHashCode();
		}
		num ^= TaskList_.GetHashCode();
		if (ReboundCheckSpeed != 0)
		{
			num ^= ReboundCheckSpeed.GetHashCode();
		}
		if (ReboundRate != 0)
		{
			num ^= ReboundRate.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		InitGroupInfoId_.WriteTo(p1, _repeated_InitGroupInfoId_codec);
		if (MoveHeight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MoveHeight);
		}
		if (OriginVal != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OriginVal);
		}
		if (ClickSpeed != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ClickSpeed);
		}
		if (AddSpeed != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(AddSpeed);
		}
		if (MinusSpeed != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MinusSpeed);
		}
		if (MaxSpeed != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(MaxSpeed);
		}
		TaskList_.WriteTo(p1, _repeated_TaskList_codec);
		if (ReboundCheckSpeed != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ReboundCheckSpeed);
		}
		if (ReboundRate != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(ReboundRate);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += InitGroupInfoId_.CalculateSize(_repeated_InitGroupInfoId_codec);
		if (MoveHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveHeight);
		}
		if (OriginVal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginVal);
		}
		if (ClickSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClickSpeed);
		}
		if (AddSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddSpeed);
		}
		if (MinusSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinusSpeed);
		}
		if (MaxSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxSpeed);
		}
		num += TaskList_.CalculateSize(_repeated_TaskList_codec);
		if (ReboundCheckSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReboundCheckSpeed);
		}
		if (ReboundRate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReboundRate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFishGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (InitGroupInfoId_ == CommonFields.DefaultInts)
		{
			InitGroupInfoId_ = CommonFields.TempInts;
			InitGroupInfoId_.Add(p1.InitGroupInfoId_);
			if (InitGroupInfoId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitGroupInfoId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitGroupInfoId_.Add(p1.InitGroupInfoId_);
		}
		if (p1.MoveHeight != 0)
		{
			MoveHeight = p1.MoveHeight;
		}
		if (p1.OriginVal != 0)
		{
			OriginVal = p1.OriginVal;
		}
		if (p1.ClickSpeed != 0)
		{
			ClickSpeed = p1.ClickSpeed;
		}
		if (p1.AddSpeed != 0)
		{
			AddSpeed = p1.AddSpeed;
		}
		if (p1.MinusSpeed != 0)
		{
			MinusSpeed = p1.MinusSpeed;
		}
		if (p1.MaxSpeed != 0)
		{
			MaxSpeed = p1.MaxSpeed;
		}
		if (TaskList_ == CommonFields.DefaultInts)
		{
			TaskList_ = CommonFields.TempInts;
			TaskList_.Add(p1.TaskList_);
			if (TaskList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TaskList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TaskList_.Add(p1.TaskList_);
		}
		if (p1.ReboundCheckSpeed != 0)
		{
			ReboundCheckSpeed = p1.ReboundCheckSpeed;
		}
		if (p1.ReboundRate != 0)
		{
			ReboundRate = p1.ReboundRate;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (InitGroupInfoId_ == CommonFields.DefaultInts)
				{
					InitGroupInfoId_ = CommonFields.TempInts;
					InitGroupInfoId_.AddEntriesFrom(p1, _repeated_InitGroupInfoId_codec);
					if (InitGroupInfoId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitGroupInfoId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitGroupInfoId_.AddEntriesFrom(p1, _repeated_InitGroupInfoId_codec);
				}
				break;
			case 32u:
				MoveHeight = p1.ReadInt32();
				break;
			case 40u:
				OriginVal = p1.ReadInt32();
				break;
			case 48u:
				ClickSpeed = p1.ReadInt32();
				break;
			case 56u:
				AddSpeed = p1.ReadInt32();
				break;
			case 64u:
				MinusSpeed = p1.ReadInt32();
				break;
			case 72u:
				MaxSpeed = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (TaskList_ == CommonFields.DefaultInts)
				{
					TaskList_ = CommonFields.TempInts;
					TaskList_.AddEntriesFrom(p1, _repeated_TaskList_codec);
					if (TaskList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TaskList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TaskList_.AddEntriesFrom(p1, _repeated_TaskList_codec);
				}
				break;
			case 88u:
				ReboundCheckSpeed = p1.ReadInt32();
				break;
			case 96u:
				ReboundRate = p1.ReadInt32();
				break;
			}
		}
	}
}
