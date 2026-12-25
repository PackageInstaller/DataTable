using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSuhunMaterialReplaceInfo : IMessage<ConfigDataSoulSuhunMaterialReplaceInfo>, IMessage, IEquatable<ConfigDataSoulSuhunMaterialReplaceInfo>, IDeepCloneable<ConfigDataSoulSuhunMaterialReplaceInfo>
{
	private static Dictionary<int, Dictionary<int, List<ConfigDataSoulSuhunMaterialReplaceInfo>>> m_templateDic;

	private static readonly MessageParser<ConfigDataSoulSuhunMaterialReplaceInfo> _parser = new MessageParser<ConfigDataSoulSuhunMaterialReplaceInfo>(() => new ConfigDataSoulSuhunMaterialReplaceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TemplateIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_TemplateIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> TemplateIdList_ = CommonFields.DefaultInts;

	public const int ReplaceItemIdFieldNumber = 4;

	private int ReplaceItemId_;

	public const int PriorityFieldNumber = 5;

	private int Priority_;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulSuhunMaterialReplaceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSuhunMaterialReplaceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> TemplateIdList => TemplateIdList_;

	[DebuggerNonUserCode]
	public int ReplaceItemId
	{
		get
		{
			return ReplaceItemId_;
		}
		set
		{
			ReplaceItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	public static void Init(ConfigDataSoulSuhunMaterialReplaceInfo p1)
	{
		if (m_templateDic == null)
		{
			m_templateDic = new Dictionary<int, Dictionary<int, List<ConfigDataSoulSuhunMaterialReplaceInfo>>>();
		}
		foreach (int templateId in p1.TemplateIdList)
		{
			if (!m_templateDic.TryGetValue(templateId, out var value))
			{
				value = new Dictionary<int, List<ConfigDataSoulSuhunMaterialReplaceInfo>>();
				m_templateDic.Add(templateId, value);
			}
			if (!value.TryGetValue(p1.ReplaceItemId, out var value2))
			{
				value2 = new List<ConfigDataSoulSuhunMaterialReplaceInfo>();
				value.Add(p1.ReplaceItemId, value2);
			}
			value2.Add(p1);
			value2.Sort((ConfigDataSoulSuhunMaterialReplaceInfo configDataSoulSuhunMaterialReplaceInfo2, ConfigDataSoulSuhunMaterialReplaceInfo configDataSoulSuhunMaterialReplaceInfo) => configDataSoulSuhunMaterialReplaceInfo.Priority - configDataSoulSuhunMaterialReplaceInfo2.Priority);
		}
	}

	public static IEnumerable<ConfigDataSoulSuhunMaterialReplaceInfo> GetAllMaterialReplaceInfos(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSoulSuhunMaterialReplaceInfo();
		if (m_templateDic == null)
		{
			return null;
		}
		if (!m_templateDic.TryGetValue(p1, out var value))
		{
			return null;
		}
		value.TryGetValue(p2, out var value2);
		return value2;
	}

	public static Dictionary<int, List<ConfigDataSoulSuhunMaterialReplaceInfo>> GetAllMaterialReplaceInfos(int p1)
	{
		ConfigDataLoader.Instance.GetAllConfigDataSoulSuhunMaterialReplaceInfo();
		if (m_templateDic == null)
		{
			return null;
		}
		if (!m_templateDic.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_templateDic = null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunMaterialReplaceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunMaterialReplaceInfo(ConfigDataSoulSuhunMaterialReplaceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TemplateIdList_ = p1.TemplateIdList_.Clone();
		ReplaceItemId_ = p1.ReplaceItemId_;
		Priority_ = p1.Priority_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuhunMaterialReplaceInfo Clone()
	{
		return new ConfigDataSoulSuhunMaterialReplaceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulSuhunMaterialReplaceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuhunMaterialReplaceInfo p1)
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
		if (!TemplateIdList_.Equals(p1.TemplateIdList_))
		{
			return false;
		}
		if (ReplaceItemId != p1.ReplaceItemId)
		{
			return false;
		}
		if (Priority != p1.Priority)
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
		num ^= TemplateIdList_.GetHashCode();
		if (ReplaceItemId != 0)
		{
			num ^= ReplaceItemId.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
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
		TemplateIdList_.WriteTo(p1, _repeated_TemplateIdList_codec);
		if (ReplaceItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ReplaceItemId);
		}
		if (Priority != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Priority);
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
		num += TemplateIdList_.CalculateSize(_repeated_TemplateIdList_codec);
		if (ReplaceItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceItemId);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulSuhunMaterialReplaceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (TemplateIdList_ == CommonFields.DefaultInts)
		{
			TemplateIdList_ = CommonFields.TempInts;
			TemplateIdList_.Add(p1.TemplateIdList_);
			if (TemplateIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TemplateIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TemplateIdList_.Add(p1.TemplateIdList_);
		}
		if (p1.ReplaceItemId != 0)
		{
			ReplaceItemId = p1.ReplaceItemId;
		}
		if (p1.Priority != 0)
		{
			Priority = p1.Priority;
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
				if (TemplateIdList_ == CommonFields.DefaultInts)
				{
					TemplateIdList_ = CommonFields.TempInts;
					TemplateIdList_.AddEntriesFrom(p1, _repeated_TemplateIdList_codec);
					if (TemplateIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TemplateIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TemplateIdList_.AddEntriesFrom(p1, _repeated_TemplateIdList_codec);
				}
				break;
			case 32u:
				ReplaceItemId = p1.ReadInt32();
				break;
			case 40u:
				Priority = p1.ReadInt32();
				break;
			}
		}
	}
}
