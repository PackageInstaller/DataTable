using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTerrainBufInfo : IMessage<ConfigDataTerrainBufInfo>, IMessage, IEquatable<ConfigDataTerrainBufInfo>, IDeepCloneable<ConfigDataTerrainBufInfo>
{
	private static readonly MessageParser<ConfigDataTerrainBufInfo> _parser = new MessageParser<ConfigDataTerrainBufInfo>(() => new ConfigDataTerrainBufInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LifePeriodTurnCountFieldNumber = 3;

	private int LifePeriodTurnCount_;

	public const int ConfilcGridTypeFieldNumber = 4;

	private static readonly FieldCodec<GridType> _repeated_ConfilcGridType_codec = FieldCodec.ForEnum(34u, (GridType p1) => (int)p1, (int p1) => (GridType)p1);

	private RepeatedField<GridType> ConfilcGridType_ = CommonFields.DefaultGridTypes;

	public const int EventHandlerListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_EventHandlerList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> EventHandlerList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTerrainBufInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTerrainBufInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LifePeriodTurnCount
	{
		get
		{
			return LifePeriodTurnCount_;
		}
		set
		{
			LifePeriodTurnCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GridType> ConfilcGridType => ConfilcGridType_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EventHandlerList => EventHandlerList_;

	[DebuggerNonUserCode]
	public ConfigDataTerrainBufInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTerrainBufInfo(ConfigDataTerrainBufInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LifePeriodTurnCount_ = p1.LifePeriodTurnCount_;
		ConfilcGridType_ = p1.ConfilcGridType_.Clone();
		EventHandlerList_ = p1.EventHandlerList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTerrainBufInfo Clone()
	{
		return new ConfigDataTerrainBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTerrainBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTerrainBufInfo p1)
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
		if (LifePeriodTurnCount != p1.LifePeriodTurnCount)
		{
			return false;
		}
		if (!ConfilcGridType_.Equals(p1.ConfilcGridType_))
		{
			return false;
		}
		if (!EventHandlerList_.Equals(p1.EventHandlerList_))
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
		if (LifePeriodTurnCount != 0)
		{
			num ^= LifePeriodTurnCount.GetHashCode();
		}
		num ^= ConfilcGridType_.GetHashCode();
		num ^= EventHandlerList_.GetHashCode();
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
		if (LifePeriodTurnCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LifePeriodTurnCount);
		}
		ConfilcGridType_.WriteTo(p1, _repeated_ConfilcGridType_codec);
		EventHandlerList_.WriteTo(p1, _repeated_EventHandlerList_codec);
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
		if (LifePeriodTurnCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LifePeriodTurnCount);
		}
		num += ConfilcGridType_.CalculateSize(_repeated_ConfilcGridType_codec);
		num += EventHandlerList_.CalculateSize(_repeated_EventHandlerList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTerrainBufInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LifePeriodTurnCount != 0)
		{
			LifePeriodTurnCount = p1.LifePeriodTurnCount;
		}
		if (ConfilcGridType_ == CommonFields.DefaultGridTypes)
		{
			ConfilcGridType_ = CommonFields.TempGridTypes;
			ConfilcGridType_.Add(p1.ConfilcGridType_);
			if (ConfilcGridType_.Count != 0)
			{
				CommonFields.TempGridTypes = new RepeatedField<GridType>();
			}
			else
			{
				ConfilcGridType_ = CommonFields.DefaultGridTypes;
			}
		}
		else
		{
			ConfilcGridType_.Add(p1.ConfilcGridType_);
		}
		if (EventHandlerList_ == CommonFields.DefaultInts)
		{
			EventHandlerList_ = CommonFields.TempInts;
			EventHandlerList_.Add(p1.EventHandlerList_);
			if (EventHandlerList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventHandlerList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventHandlerList_.Add(p1.EventHandlerList_);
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
				LifePeriodTurnCount = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ConfilcGridType_ == CommonFields.DefaultGridTypes)
				{
					ConfilcGridType_ = CommonFields.TempGridTypes;
					ConfilcGridType_.AddEntriesFrom(p1, _repeated_ConfilcGridType_codec);
					if (ConfilcGridType_.Count != 0)
					{
						CommonFields.TempGridTypes = new RepeatedField<GridType>();
					}
					else
					{
						ConfilcGridType_ = CommonFields.DefaultGridTypes;
					}
				}
				else
				{
					ConfilcGridType_.AddEntriesFrom(p1, _repeated_ConfilcGridType_codec);
				}
				break;
			case 40u:
			case 42u:
				if (EventHandlerList_ == CommonFields.DefaultInts)
				{
					EventHandlerList_ = CommonFields.TempInts;
					EventHandlerList_.AddEntriesFrom(p1, _repeated_EventHandlerList_codec);
					if (EventHandlerList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventHandlerList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventHandlerList_.AddEntriesFrom(p1, _repeated_EventHandlerList_codec);
				}
				break;
			}
		}
	}
}
