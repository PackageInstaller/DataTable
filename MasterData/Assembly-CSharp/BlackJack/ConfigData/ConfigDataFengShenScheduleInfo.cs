using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenScheduleInfo : IMessage<ConfigDataFengShenScheduleInfo>, IMessage, IEquatable<ConfigDataFengShenScheduleInfo>, IDeepCloneable<ConfigDataFengShenScheduleInfo>
{
	private static int m_nLoopStartId;

	private static int m_nLoopEndId;

	private static readonly MessageParser<ConfigDataFengShenScheduleInfo> _parser = new MessageParser<ConfigDataFengShenScheduleInfo>(() => new ConfigDataFengShenScheduleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NextScheduleIdFieldNumber = 3;

	private int NextScheduleId_;

	public const int IsLoopStartFieldNumber = 4;

	private bool IsLoopStart_;

	public const int IsLoopEndFieldNumber = 5;

	private bool IsLoopEnd_;

	public const int IsBattleScheduleFieldNumber = 6;

	private bool IsBattleSchedule_;

	public static bool AllHasInit { get; set; }

	public bool HasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenScheduleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenScheduleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NextScheduleId
	{
		get
		{
			return NextScheduleId_;
		}
		set
		{
			NextScheduleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLoopStart
	{
		get
		{
			return IsLoopStart_;
		}
		set
		{
			IsLoopStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsLoopEnd
	{
		get
		{
			return IsLoopEnd_;
		}
		set
		{
			IsLoopEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBattleSchedule
	{
		get
		{
			return IsBattleSchedule_;
		}
		set
		{
			IsBattleSchedule_ = value;
		}
	}

	public static void SetLoopStartId(int _1)
	{
		m_nLoopStartId = _1;
	}

	public static void SetLoopEndId(int _1)
	{
		m_nLoopEndId = _1;
	}

	public static int GetLoopStartId()
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo();
		return m_nLoopStartId;
	}

	public static int GetLoopEndId()
	{
		ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo();
		return m_nLoopEndId;
	}

	public static void ClearConfigDataCacheForGM()
	{
		AllHasInit = false;
		m_nLoopStartId = 0;
		m_nLoopEndId = 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenScheduleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenScheduleInfo(ConfigDataFengShenScheduleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NextScheduleId_ = _1.NextScheduleId_;
		IsLoopStart_ = _1.IsLoopStart_;
		IsLoopEnd_ = _1.IsLoopEnd_;
		IsBattleSchedule_ = _1.IsBattleSchedule_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenScheduleInfo Clone()
	{
		return new ConfigDataFengShenScheduleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenScheduleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenScheduleInfo _1)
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
		if (NextScheduleId != _1.NextScheduleId)
		{
			return false;
		}
		if (IsLoopStart != _1.IsLoopStart)
		{
			return false;
		}
		if (IsLoopEnd != _1.IsLoopEnd)
		{
			return false;
		}
		if (IsBattleSchedule != _1.IsBattleSchedule)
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
		if (NextScheduleId != 0)
		{
			num ^= NextScheduleId.GetHashCode();
		}
		if (IsLoopStart)
		{
			num ^= IsLoopStart.GetHashCode();
		}
		if (IsLoopEnd)
		{
			num ^= IsLoopEnd.GetHashCode();
		}
		if (IsBattleSchedule)
		{
			num ^= IsBattleSchedule.GetHashCode();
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
		if (NextScheduleId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NextScheduleId);
		}
		if (IsLoopStart)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsLoopStart);
		}
		if (IsLoopEnd)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsLoopEnd);
		}
		if (IsBattleSchedule)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsBattleSchedule);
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
		if (NextScheduleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextScheduleId);
		}
		if (IsLoopStart)
		{
			num += 2;
		}
		if (IsLoopEnd)
		{
			num += 2;
		}
		if (IsBattleSchedule)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenScheduleInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NextScheduleId != 0)
			{
				NextScheduleId = _1.NextScheduleId;
			}
			if (_1.IsLoopStart)
			{
				IsLoopStart = _1.IsLoopStart;
			}
			if (_1.IsLoopEnd)
			{
				IsLoopEnd = _1.IsLoopEnd;
			}
			if (_1.IsBattleSchedule)
			{
				IsBattleSchedule = _1.IsBattleSchedule;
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
				NextScheduleId = _1.ReadInt32();
				break;
			case 32u:
				IsLoopStart = _1.ReadBool();
				break;
			case 40u:
				IsLoopEnd = _1.ReadBool();
				break;
			case 48u:
				IsBattleSchedule = _1.ReadBool();
				break;
			}
		}
	}
}
