using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaDataUpdateNtf : IMessage<PeakArenaDataUpdateNtf>, IMessage, IEquatable<PeakArenaDataUpdateNtf>, IDeepCloneable<PeakArenaDataUpdateNtf>
{
	private static readonly MessageParser<PeakArenaDataUpdateNtf> _parser = new MessageParser<PeakArenaDataUpdateNtf>(() => new PeakArenaDataUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int SeasonId_;

	public const int PeakArenaPlayerDataFieldNumber = 2;

	private ProPeakArenaPlayerInfo PeakArenaPlayerData_;

	public const int PeakArenaSeaonDataFieldNumber = 3;

	private ProPeakArenaSeasonInfo PeakArenaSeaonData_;

	public const int HotChangeFieldNumber = 4;

	private int HotChange_;

	public const int StarChangeFieldNumber = 5;

	private int StarChange_;

	public const int StarChangeByHotFieldNumber = 6;

	private int StarChangeByHot_;

	public const int UseProtectItemTypeFieldNumber = 7;

	private int UseProtectItemType_;

	public const int SeasonStateFieldNumber = 8;

	private int SeasonState_;

	public const int ExtraScoreFieldNumber = 9;

	private int ExtraScore_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaDataUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayerInfo PeakArenaPlayerData
	{
		get
		{
			return PeakArenaPlayerData_;
		}
		set
		{
			PeakArenaPlayerData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaSeasonInfo PeakArenaSeaonData
	{
		get
		{
			return PeakArenaSeaonData_;
		}
		set
		{
			PeakArenaSeaonData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HotChange
	{
		get
		{
			return HotChange_;
		}
		set
		{
			HotChange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarChange
	{
		get
		{
			return StarChange_;
		}
		set
		{
			StarChange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StarChangeByHot
	{
		get
		{
			return StarChangeByHot_;
		}
		set
		{
			StarChangeByHot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseProtectItemType
	{
		get
		{
			return UseProtectItemType_;
		}
		set
		{
			UseProtectItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonState
	{
		get
		{
			return SeasonState_;
		}
		set
		{
			SeasonState_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExtraScore
	{
		get
		{
			return ExtraScore_;
		}
		set
		{
			ExtraScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaDataUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaDataUpdateNtf(PeakArenaDataUpdateNtf _1)
		: this()
	{
		SeasonId_ = _1.SeasonId_;
		PeakArenaPlayerData_ = ((_1.PeakArenaPlayerData_ != null) ? _1.PeakArenaPlayerData_.Clone() : null);
		PeakArenaSeaonData_ = ((_1.PeakArenaSeaonData_ != null) ? _1.PeakArenaSeaonData_.Clone() : null);
		HotChange_ = _1.HotChange_;
		StarChange_ = _1.StarChange_;
		StarChangeByHot_ = _1.StarChangeByHot_;
		UseProtectItemType_ = _1.UseProtectItemType_;
		SeasonState_ = _1.SeasonState_;
		ExtraScore_ = _1.ExtraScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaDataUpdateNtf Clone()
	{
		return new PeakArenaDataUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaDataUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaDataUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeasonId != _1.SeasonId)
		{
			return false;
		}
		if (!object.Equals(PeakArenaPlayerData, _1.PeakArenaPlayerData))
		{
			return false;
		}
		if (!object.Equals(PeakArenaSeaonData, _1.PeakArenaSeaonData))
		{
			return false;
		}
		if (HotChange != _1.HotChange)
		{
			return false;
		}
		if (StarChange != _1.StarChange)
		{
			return false;
		}
		if (StarChangeByHot != _1.StarChangeByHot)
		{
			return false;
		}
		if (UseProtectItemType != _1.UseProtectItemType)
		{
			return false;
		}
		if (SeasonState != _1.SeasonState)
		{
			return false;
		}
		if (ExtraScore != _1.ExtraScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (PeakArenaPlayerData_ != null)
		{
			num ^= PeakArenaPlayerData.GetHashCode();
		}
		if (PeakArenaSeaonData_ != null)
		{
			num ^= PeakArenaSeaonData.GetHashCode();
		}
		if (HotChange != 0)
		{
			num ^= HotChange.GetHashCode();
		}
		if (StarChange != 0)
		{
			num ^= StarChange.GetHashCode();
		}
		if (StarChangeByHot != 0)
		{
			num ^= StarChangeByHot.GetHashCode();
		}
		if (UseProtectItemType != 0)
		{
			num ^= UseProtectItemType.GetHashCode();
		}
		if (SeasonState != 0)
		{
			num ^= SeasonState.GetHashCode();
		}
		if (ExtraScore != 0)
		{
			num ^= ExtraScore.GetHashCode();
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
		if (SeasonId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeasonId);
		}
		if (PeakArenaPlayerData_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(PeakArenaPlayerData);
		}
		if (PeakArenaSeaonData_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(PeakArenaSeaonData);
		}
		if (HotChange != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HotChange);
		}
		if (StarChange != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StarChange);
		}
		if (StarChangeByHot != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(StarChangeByHot);
		}
		if (UseProtectItemType != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(UseProtectItemType);
		}
		if (SeasonState != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SeasonState);
		}
		if (ExtraScore != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(ExtraScore);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (PeakArenaPlayerData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PeakArenaPlayerData);
		}
		if (PeakArenaSeaonData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PeakArenaSeaonData);
		}
		if (HotChange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HotChange);
		}
		if (StarChange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarChange);
		}
		if (StarChangeByHot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarChangeByHot);
		}
		if (UseProtectItemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseProtectItemType);
		}
		if (SeasonState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonState);
		}
		if (ExtraScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaDataUpdateNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SeasonId != 0)
		{
			SeasonId = _1.SeasonId;
		}
		if (_1.PeakArenaPlayerData_ != null)
		{
			if (PeakArenaPlayerData_ == null)
			{
				PeakArenaPlayerData_ = new ProPeakArenaPlayerInfo();
			}
			PeakArenaPlayerData.MergeFrom(_1.PeakArenaPlayerData);
		}
		if (_1.PeakArenaSeaonData_ != null)
		{
			if (PeakArenaSeaonData_ == null)
			{
				PeakArenaSeaonData_ = new ProPeakArenaSeasonInfo();
			}
			PeakArenaSeaonData.MergeFrom(_1.PeakArenaSeaonData);
		}
		if (_1.HotChange != 0)
		{
			HotChange = _1.HotChange;
		}
		if (_1.StarChange != 0)
		{
			StarChange = _1.StarChange;
		}
		if (_1.StarChangeByHot != 0)
		{
			StarChangeByHot = _1.StarChangeByHot;
		}
		if (_1.UseProtectItemType != 0)
		{
			UseProtectItemType = _1.UseProtectItemType;
		}
		if (_1.SeasonState != 0)
		{
			SeasonState = _1.SeasonState;
		}
		if (_1.ExtraScore != 0)
		{
			ExtraScore = _1.ExtraScore;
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
			case 8u:
				SeasonId = _1.ReadInt32();
				break;
			case 18u:
				if (PeakArenaPlayerData_ == null)
				{
					PeakArenaPlayerData_ = new ProPeakArenaPlayerInfo();
				}
				_1.ReadMessage(PeakArenaPlayerData_);
				break;
			case 26u:
				if (PeakArenaSeaonData_ == null)
				{
					PeakArenaSeaonData_ = new ProPeakArenaSeasonInfo();
				}
				_1.ReadMessage(PeakArenaSeaonData_);
				break;
			case 32u:
				HotChange = _1.ReadInt32();
				break;
			case 40u:
				StarChange = _1.ReadInt32();
				break;
			case 48u:
				StarChangeByHot = _1.ReadInt32();
				break;
			case 56u:
				UseProtectItemType = _1.ReadInt32();
				break;
			case 64u:
				SeasonState = _1.ReadInt32();
				break;
			case 72u:
				ExtraScore = _1.ReadInt32();
				break;
			}
		}
	}
}
