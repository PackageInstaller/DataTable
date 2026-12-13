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

	private static readonly FieldCodec<GridType> _repeated_ConfilcGridType_codec = FieldCodec.ForEnum(34u, (GridType result) => (int)result, (int result) => (GridType)result);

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
	public ConfigDataTerrainBufInfo(ConfigDataTerrainBufInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LifePeriodTurnCount_ = _1.LifePeriodTurnCount_;
		ConfilcGridType_ = _1.ConfilcGridType_.Clone();
		EventHandlerList_ = _1.EventHandlerList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTerrainBufInfo Clone()
	{
		return new ConfigDataTerrainBufInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTerrainBufInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTerrainBufInfo _1)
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
		if (LifePeriodTurnCount != _1.LifePeriodTurnCount)
		{
			return false;
		}
		if (!ConfilcGridType_.Equals(_1.ConfilcGridType_))
		{
			return false;
		}
		if (!EventHandlerList_.Equals(_1.EventHandlerList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LifePeriodTurnCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LifePeriodTurnCount);
		}
		ConfilcGridType_.WriteTo(_1, _repeated_ConfilcGridType_codec);
		EventHandlerList_.WriteTo(_1, _repeated_EventHandlerList_codec);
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
	public void MergeFrom(ConfigDataTerrainBufInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LifePeriodTurnCount != 0)
		{
			LifePeriodTurnCount = _1.LifePeriodTurnCount;
		}
		if (ConfilcGridType_ == CommonFields.DefaultGridTypes)
		{
			ConfilcGridType_ = CommonFields.TempGridTypes;
			ConfilcGridType_.Add(_1.ConfilcGridType_);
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
			ConfilcGridType_.Add(_1.ConfilcGridType_);
		}
		if (EventHandlerList_ == CommonFields.DefaultInts)
		{
			EventHandlerList_ = CommonFields.TempInts;
			EventHandlerList_.Add(_1.EventHandlerList_);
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
			EventHandlerList_.Add(_1.EventHandlerList_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				LifePeriodTurnCount = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (ConfilcGridType_ == CommonFields.DefaultGridTypes)
				{
					ConfilcGridType_ = CommonFields.TempGridTypes;
					ConfilcGridType_.AddEntriesFrom(_1, _repeated_ConfilcGridType_codec);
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
					ConfilcGridType_.AddEntriesFrom(_1, _repeated_ConfilcGridType_codec);
				}
				break;
			case 40u:
			case 42u:
				if (EventHandlerList_ == CommonFields.DefaultInts)
				{
					EventHandlerList_ = CommonFields.TempInts;
					EventHandlerList_.AddEntriesFrom(_1, _repeated_EventHandlerList_codec);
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
					EventHandlerList_.AddEntriesFrom(_1, _repeated_EventHandlerList_codec);
				}
				break;
			}
		}
	}
}
