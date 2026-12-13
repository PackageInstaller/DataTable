using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaAnniversaryVoiceInfo : IMessage<ConfigDataUnrealSeaAnniversaryVoiceInfo>, IMessage, IEquatable<ConfigDataUnrealSeaAnniversaryVoiceInfo>, IDeepCloneable<ConfigDataUnrealSeaAnniversaryVoiceInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaAnniversaryVoiceInfo> _parser = new MessageParser<ConfigDataUnrealSeaAnniversaryVoiceInfo>(() => new ConfigDataUnrealSeaAnniversaryVoiceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockActionIdFieldNumber = 3;

	private int UnlockActionId_;

	public const int PerformanceIdFieldNumber = 4;

	private int PerformanceId_;

	public const int CharIdFieldNumber = 5;

	private int CharId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaAnniversaryVoiceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaAnniversaryVoiceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockActionId
	{
		get
		{
			return UnlockActionId_;
		}
		set
		{
			UnlockActionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PerformanceId
	{
		get
		{
			return PerformanceId_;
		}
		set
		{
			PerformanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryVoiceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryVoiceInfo(ConfigDataUnrealSeaAnniversaryVoiceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockActionId_ = _1.UnlockActionId_;
		PerformanceId_ = _1.PerformanceId_;
		CharId_ = _1.CharId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryVoiceInfo Clone()
	{
		return new ConfigDataUnrealSeaAnniversaryVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaAnniversaryVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaAnniversaryVoiceInfo _1)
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
		if (UnlockActionId != _1.UnlockActionId)
		{
			return false;
		}
		if (PerformanceId != _1.PerformanceId)
		{
			return false;
		}
		if (CharId != _1.CharId)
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
		if (UnlockActionId != 0)
		{
			num ^= UnlockActionId.GetHashCode();
		}
		if (PerformanceId != 0)
		{
			num ^= PerformanceId.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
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
		if (UnlockActionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnlockActionId);
		}
		if (PerformanceId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PerformanceId);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CharId);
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
		if (UnlockActionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockActionId);
		}
		if (PerformanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerformanceId);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaAnniversaryVoiceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UnlockActionId != 0)
			{
				UnlockActionId = _1.UnlockActionId;
			}
			if (_1.PerformanceId != 0)
			{
				PerformanceId = _1.PerformanceId;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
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
				UnlockActionId = _1.ReadInt32();
				break;
			case 32u:
				PerformanceId = _1.ReadInt32();
				break;
			case 40u:
				CharId = _1.ReadInt32();
				break;
			}
		}
	}
}
