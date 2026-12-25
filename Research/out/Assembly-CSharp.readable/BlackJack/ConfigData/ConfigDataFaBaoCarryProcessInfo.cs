using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoCarryProcessInfo : IMessage<ConfigDataFaBaoCarryProcessInfo>, IMessage, IEquatable<ConfigDataFaBaoCarryProcessInfo>, IDeepCloneable<ConfigDataFaBaoCarryProcessInfo>
{
	private ConfigDataFaBaoCarryProcessInfo m_nextProcess;

	private static List<ConfigDataFaBaoCarryProcessInfo> s_allProcess = new List<ConfigDataFaBaoCarryProcessInfo>();

	private static readonly MessageParser<ConfigDataFaBaoCarryProcessInfo> _parser = new MessageParser<ConfigDataFaBaoCarryProcessInfo>(() => new ConfigDataFaBaoCarryProcessInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockSortIdFieldNumber = 3;

	private int UnlockSortId_;

	public const int UnlockCondsFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConds_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConds_ = CommonFields.DefaultConditionInfos;

	public const int UnlockCondStrFieldNumber = 5;

	private string UnlockCondStr_ = "";

	public ConfigDataFaBaoCarry CarryInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoCarryProcessInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoCarryProcessInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockSortId
	{
		get
		{
			return UnlockSortId_;
		}
		set
		{
			UnlockSortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public string UnlockCondStr
	{
		get
		{
			return UnlockCondStr_;
		}
		set
		{
			UnlockCondStr_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public ConfigDataFaBaoCarryProcessInfo NextProcess()
	{
		return m_nextProcess;
	}

	public static void RegistProcess(ConfigDataFaBaoCarryProcessInfo p1)
	{
		if (p1 != null && !s_allProcess.Contains(p1))
		{
			s_allProcess.Add(p1);
		}
	}

	public static void SortProcess()
	{
		s_allProcess.Sort((ConfigDataFaBaoCarryProcessInfo p1, ConfigDataFaBaoCarryProcessInfo p2) => p1.UnlockSortId - p2.UnlockSortId);
		for (int num = 0; num < s_allProcess.Count; num++)
		{
			ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo = s_allProcess.get_Item(num);
			ConfigDataFaBaoCarryProcessInfo nextProcess = ((num == s_allProcess.Count - 1) ? null : s_allProcess.get_Item(num + 1));
			configDataFaBaoCarryProcessInfo.m_nextProcess = nextProcess;
		}
	}

	public static IEnumerable<ConfigDataFaBaoCarryProcessInfo> GetAllProcess()
	{
		return s_allProcess;
	}

	public static ConfigDataFaBaoCarryProcessInfo GetProcessOfCarryId(int p1)
	{
		return s_allProcess.Find((ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo) => configDataFaBaoCarryProcessInfo.ID == p1);
	}

	public static ConfigDataFaBaoCarryProcessInfo GetDefaultCarryProcess()
	{
		if (s_allProcess.Count == 0)
		{
			return null;
		}
		return s_allProcess.get_Item(0);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryProcessInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryProcessInfo(ConfigDataFaBaoCarryProcessInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockSortId_ = p1.UnlockSortId_;
		UnlockConds_ = p1.UnlockConds_.Clone();
		UnlockCondStr_ = p1.UnlockCondStr_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryProcessInfo Clone()
	{
		return new ConfigDataFaBaoCarryProcessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoCarryProcessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoCarryProcessInfo p1)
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
		if (UnlockSortId != p1.UnlockSortId)
		{
			return false;
		}
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (UnlockCondStr != p1.UnlockCondStr)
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
		if (UnlockSortId != 0)
		{
			num ^= UnlockSortId.GetHashCode();
		}
		num ^= UnlockConds_.GetHashCode();
		if (UnlockCondStr.Length != 0)
		{
			num ^= UnlockCondStr.GetHashCode();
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
		if (UnlockSortId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockSortId);
		}
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		if (UnlockCondStr.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(UnlockCondStr);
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
		if (UnlockSortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockSortId);
		}
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (UnlockCondStr.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockCondStr);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoCarryProcessInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.UnlockSortId != 0)
		{
			UnlockSortId = p1.UnlockSortId;
		}
		if (UnlockConds_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConds_ = CommonFields.TempConditionInfos;
			UnlockConds_.Add(p1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (p1.UnlockCondStr.Length != 0)
		{
			UnlockCondStr = p1.UnlockCondStr;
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
				UnlockSortId = p1.ReadInt32();
				break;
			case 34u:
				if (UnlockConds_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConds_ = CommonFields.TempConditionInfos;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 42u:
				UnlockCondStr = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
