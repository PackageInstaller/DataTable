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

	public static void RegistProcess(ConfigDataFaBaoCarryProcessInfo _1)
	{
		if (_1 != null && !s_allProcess.Contains(_1))
		{
			s_allProcess.Add(_1);
		}
	}

	public static void SortProcess()
	{
		s_allProcess.Sort((ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo2, ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo3) => configDataFaBaoCarryProcessInfo2.UnlockSortId - configDataFaBaoCarryProcessInfo3.UnlockSortId);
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

	public static ConfigDataFaBaoCarryProcessInfo GetProcessOfCarryId(int _1)
	{
		return s_allProcess.Find((ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo) => configDataFaBaoCarryProcessInfo.ID == _1);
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
	public ConfigDataFaBaoCarryProcessInfo(ConfigDataFaBaoCarryProcessInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockSortId_ = _1.UnlockSortId_;
		UnlockConds_ = _1.UnlockConds_.Clone();
		UnlockCondStr_ = _1.UnlockCondStr_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoCarryProcessInfo Clone()
	{
		return new ConfigDataFaBaoCarryProcessInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoCarryProcessInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoCarryProcessInfo _1)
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
		if (UnlockSortId != _1.UnlockSortId)
		{
			return false;
		}
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (UnlockCondStr != _1.UnlockCondStr)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UnlockSortId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockSortId);
		}
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (UnlockCondStr.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(UnlockCondStr);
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
	public void MergeFrom(ConfigDataFaBaoCarryProcessInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UnlockSortId != 0)
		{
			UnlockSortId = _1.UnlockSortId;
		}
		if (UnlockConds_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConds_ = CommonFields.TempConditionInfos;
			UnlockConds_.Add(_1.UnlockConds_);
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
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.UnlockCondStr.Length != 0)
		{
			UnlockCondStr = _1.UnlockCondStr;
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
				UnlockSortId = _1.ReadInt32();
				break;
			case 34u:
				if (UnlockConds_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConds_ = CommonFields.TempConditionInfos;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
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
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 42u:
				UnlockCondStr = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
