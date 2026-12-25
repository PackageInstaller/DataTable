using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharGodDemonLinkSlotInfo : IMessage<ConfigDataCharGodDemonLinkSlotInfo>, IMessage, IEquatable<ConfigDataCharGodDemonLinkSlotInfo>, IDeepCloneable<ConfigDataCharGodDemonLinkSlotInfo>
{
	private Dictionary<Rarity, List<ConfigDataGodDemonLinkSlotRatioInfo>> m_ratioInfos = new Dictionary<Rarity, List<ConfigDataGodDemonLinkSlotRatioInfo>>();

	private static readonly MessageParser<ConfigDataCharGodDemonLinkSlotInfo> _parser = new MessageParser<ConfigDataCharGodDemonLinkSlotInfo>(() => new ConfigDataCharGodDemonLinkSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnLockStarFieldNumber = 3;

	private int UnLockStar_;

	public const int RatioInfosFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RatioInfos_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RatioInfos_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharGodDemonLinkSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharGodDemonLinkSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnLockStar
	{
		get
		{
			return UnLockStar_;
		}
		set
		{
			UnLockStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RatioInfos => RatioInfos_;

	public ConfigDataGodDemonLinkSlotRatioInfo GetRatioByParam(Rarity p1, int p2)
	{
		if (!m_ratioInfos.TryGetValue(p1, out var value))
		{
			return null;
		}
		foreach (ConfigDataGodDemonLinkSlotRatioInfo item in value)
		{
			if (item.Star == p2)
			{
				return item;
			}
		}
		return null;
	}

	public void SetRatioInfo(ConfigDataGodDemonLinkSlotRatioInfo p1)
	{
		if (p1 != null)
		{
			if (!m_ratioInfos.TryGetValue(p1.Rarity, out var value))
			{
				value = new List<ConfigDataGodDemonLinkSlotRatioInfo>();
				m_ratioInfos.set_Item(p1.Rarity, value);
			}
			if (!value.Contains(p1))
			{
				value.Add(p1);
			}
		}
	}

	public void SortRatios()
	{
		foreach (List<ConfigDataGodDemonLinkSlotRatioInfo> value in m_ratioInfos.Values)
		{
			value.Sort((ConfigDataGodDemonLinkSlotRatioInfo p1, ConfigDataGodDemonLinkSlotRatioInfo p2) => p1.Star - p2.Star);
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharGodDemonLinkSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharGodDemonLinkSlotInfo(ConfigDataCharGodDemonLinkSlotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnLockStar_ = p1.UnLockStar_;
		RatioInfos_ = p1.RatioInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharGodDemonLinkSlotInfo Clone()
	{
		return new ConfigDataCharGodDemonLinkSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharGodDemonLinkSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharGodDemonLinkSlotInfo p1)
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
		if (UnLockStar != p1.UnLockStar)
		{
			return false;
		}
		if (!RatioInfos_.Equals(p1.RatioInfos_))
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
		if (UnLockStar != 0)
		{
			num ^= UnLockStar.GetHashCode();
		}
		num ^= RatioInfos_.GetHashCode();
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
		if (UnLockStar != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnLockStar);
		}
		RatioInfos_.WriteTo(p1, _repeated_RatioInfos_codec);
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
		if (UnLockStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockStar);
		}
		num += RatioInfos_.CalculateSize(_repeated_RatioInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharGodDemonLinkSlotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnLockStar != 0)
		{
			UnLockStar = p1.UnLockStar;
		}
		if (RatioInfos_ == CommonFields.DefaultInts)
		{
			RatioInfos_ = CommonFields.TempInts;
			RatioInfos_.Add(p1.RatioInfos_);
			if (RatioInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RatioInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RatioInfos_.Add(p1.RatioInfos_);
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
				UnLockStar = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (RatioInfos_ == CommonFields.DefaultInts)
				{
					RatioInfos_ = CommonFields.TempInts;
					RatioInfos_.AddEntriesFrom(p1, _repeated_RatioInfos_codec);
					if (RatioInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RatioInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RatioInfos_.AddEntriesFrom(p1, _repeated_RatioInfos_codec);
				}
				break;
			}
		}
	}
}
