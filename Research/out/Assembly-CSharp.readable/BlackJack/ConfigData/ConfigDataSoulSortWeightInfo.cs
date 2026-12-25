using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSortWeightInfo : IMessage<ConfigDataSoulSortWeightInfo>, IMessage, IEquatable<ConfigDataSoulSortWeightInfo>, IDeepCloneable<ConfigDataSoulSortWeightInfo>
{
	private static HashSet<int> m_initializedConfigIds;

	private static Dictionary<int, Dictionary<PropertiesId, int>> m_suitGroupId2PropertyWeights;

	private static readonly MessageParser<ConfigDataSoulSortWeightInfo> _parser = new MessageParser<ConfigDataSoulSortWeightInfo>(() => new ConfigDataSoulSortWeightInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SuitGroupIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SuitGroupIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SuitGroupIds_ = CommonFields.DefaultInts;

	public const int PropertyWeightInfosFieldNumber = 4;

	private static readonly FieldCodec<SoulSortPropertyWeightInfo> _repeated_PropertyWeightInfos_codec = FieldCodec.ForMessage(34u, SoulSortPropertyWeightInfo.Parser);

	private RepeatedField<SoulSortPropertyWeightInfo> PropertyWeightInfos_ = CommonFields.DefaultSoulSortPropertyWeightInfos;

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulSortWeightInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSortWeightInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SuitGroupIds => SuitGroupIds_;

	[DebuggerNonUserCode]
	public RepeatedField<SoulSortPropertyWeightInfo> PropertyWeightInfos => PropertyWeightInfos_;

	public static void InitAll(IEnumerable<ConfigDataSoulSortWeightInfo> p1)
	{
		if (AllHasInit)
		{
			return;
		}
		if (p1 != null)
		{
			foreach (ConfigDataSoulSortWeightInfo item in p1)
			{
				AddSoulSortWeightInfo(item);
			}
		}
		AllHasInit = true;
	}

	public static void AddSoulSortWeightInfo(ConfigDataSoulSortWeightInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (m_initializedConfigIds == null)
		{
			m_initializedConfigIds = new HashSet<int>();
		}
		if (m_initializedConfigIds.Contains(p1.ID))
		{
			return;
		}
		m_initializedConfigIds.Add(p1.ID);
		if (m_suitGroupId2PropertyWeights == null)
		{
			m_suitGroupId2PropertyWeights = new Dictionary<int, Dictionary<PropertiesId, int>>();
		}
		foreach (int suitGroupId in p1.SuitGroupIds)
		{
			if (suitGroupId <= 0)
			{
				continue;
			}
			if (!m_suitGroupId2PropertyWeights.TryGetValue(suitGroupId, out var value))
			{
				value = new Dictionary<PropertiesId, int>(EqualityComparerConfigData.m_propertiesIdComparer);
				m_suitGroupId2PropertyWeights.Add(suitGroupId, value);
			}
			foreach (SoulSortPropertyWeightInfo propertyWeightInfo in p1.PropertyWeightInfos)
			{
				if (propertyWeightInfo != null && propertyWeightInfo.Weight != 0)
				{
					value.TryGetValue(propertyWeightInfo.PropertyId, out var value2);
					value.set_Item(propertyWeightInfo.PropertyId, value2 + propertyWeightInfo.Weight);
				}
			}
		}
	}

	public static int GetPropertySortWeight(int p1, PropertiesId p2)
	{
		EnsureAllHasInit();
		if (m_suitGroupId2PropertyWeights == null)
		{
			return 0;
		}
		if (!m_suitGroupId2PropertyWeights.TryGetValue(p1, out var value))
		{
			return 0;
		}
		if (!value.TryGetValue(p2, out var value2))
		{
			return 0;
		}
		return value2;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_initializedConfigIds = null;
		m_suitGroupId2PropertyWeights = null;
	}

	private static void EnsureAllHasInit()
	{
		if (!AllHasInit)
		{
			InitAll(ConfigDataLoader.Instance.GetAllConfigDataSoulSortWeightInfo()?.Values);
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSortWeightInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSortWeightInfo(ConfigDataSoulSortWeightInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SuitGroupIds_ = p1.SuitGroupIds_.Clone();
		PropertyWeightInfos_ = p1.PropertyWeightInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSortWeightInfo Clone()
	{
		return new ConfigDataSoulSortWeightInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulSortWeightInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSortWeightInfo p1)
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
		if (!SuitGroupIds_.Equals(p1.SuitGroupIds_))
		{
			return false;
		}
		if (!PropertyWeightInfos_.Equals(p1.PropertyWeightInfos_))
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
		num ^= SuitGroupIds_.GetHashCode();
		num ^= PropertyWeightInfos_.GetHashCode();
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
		SuitGroupIds_.WriteTo(p1, _repeated_SuitGroupIds_codec);
		PropertyWeightInfos_.WriteTo(p1, _repeated_PropertyWeightInfos_codec);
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
		num += SuitGroupIds_.CalculateSize(_repeated_SuitGroupIds_codec);
		num += PropertyWeightInfos_.CalculateSize(_repeated_PropertyWeightInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulSortWeightInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SuitGroupIds_ == CommonFields.DefaultInts)
		{
			SuitGroupIds_ = CommonFields.TempInts;
			SuitGroupIds_.Add(p1.SuitGroupIds_);
			if (SuitGroupIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SuitGroupIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SuitGroupIds_.Add(p1.SuitGroupIds_);
		}
		if (PropertyWeightInfos_ == CommonFields.DefaultSoulSortPropertyWeightInfos)
		{
			PropertyWeightInfos_ = CommonFields.TempSoulSortPropertyWeightInfos;
			PropertyWeightInfos_.Add(p1.PropertyWeightInfos_);
			if (PropertyWeightInfos_.Count != 0)
			{
				CommonFields.TempSoulSortPropertyWeightInfos = new RepeatedField<SoulSortPropertyWeightInfo>();
			}
			else
			{
				PropertyWeightInfos_ = CommonFields.DefaultSoulSortPropertyWeightInfos;
			}
		}
		else
		{
			PropertyWeightInfos_.Add(p1.PropertyWeightInfos_);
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
				if (SuitGroupIds_ == CommonFields.DefaultInts)
				{
					SuitGroupIds_ = CommonFields.TempInts;
					SuitGroupIds_.AddEntriesFrom(p1, _repeated_SuitGroupIds_codec);
					if (SuitGroupIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SuitGroupIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SuitGroupIds_.AddEntriesFrom(p1, _repeated_SuitGroupIds_codec);
				}
				break;
			case 34u:
				if (PropertyWeightInfos_ == CommonFields.DefaultSoulSortPropertyWeightInfos)
				{
					PropertyWeightInfos_ = CommonFields.TempSoulSortPropertyWeightInfos;
					PropertyWeightInfos_.AddEntriesFrom(p1, _repeated_PropertyWeightInfos_codec);
					if (PropertyWeightInfos_.Count != 0)
					{
						CommonFields.TempSoulSortPropertyWeightInfos = new RepeatedField<SoulSortPropertyWeightInfo>();
					}
					else
					{
						PropertyWeightInfos_ = CommonFields.DefaultSoulSortPropertyWeightInfos;
					}
				}
				else
				{
					PropertyWeightInfos_.AddEntriesFrom(p1, _repeated_PropertyWeightInfos_codec);
				}
				break;
			}
		}
	}
}
