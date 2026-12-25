using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoLimitOpenInfo : IMessage<ConfigDataFaBaoLimitOpenInfo>, IMessage, IEquatable<ConfigDataFaBaoLimitOpenInfo>, IDeepCloneable<ConfigDataFaBaoLimitOpenInfo>
{
	private List<ConfigDataFaBaoLimitModeInfo> m_limitModes = new List<ConfigDataFaBaoLimitModeInfo>();

	private static Dictionary<int, ConfigDataFaBaoLimitOpenInfo> s_openLevels = new Dictionary<int, ConfigDataFaBaoLimitOpenInfo>();

	private static readonly MessageParser<ConfigDataFaBaoLimitOpenInfo> _parser = new MessageParser<ConfigDataFaBaoLimitOpenInfo>(() => new ConfigDataFaBaoLimitOpenInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PlayerLevelFieldNumber = 3;

	private int PlayerLevel_;

	public const int LimitModeIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LimitModeIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LimitModeIds_ = CommonFields.DefaultInts;

	public const int OpenHoursFieldNumber = 5;

	private int OpenHours_;

	public IEnumerable<ConfigDataFaBaoLimitModeInfo> LimitModes => m_limitModes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoLimitOpenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoLimitOpenInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PlayerLevel
	{
		get
		{
			return PlayerLevel_;
		}
		set
		{
			PlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LimitModeIds => LimitModeIds_;

	[DebuggerNonUserCode]
	public int OpenHours
	{
		get
		{
			return OpenHours_;
		}
		set
		{
			OpenHours_ = value;
		}
	}

	public void RegistLimitMode(ConfigDataFaBaoLimitModeInfo p1)
	{
		m_limitModes.Add(p1);
	}

	public static ConfigDataFaBaoLimitOpenInfo GetOpenLimitOfPlayerLevel(int p1)
	{
		ConfigDataFaBaoLimitOpenInfo value = null;
		if (!s_openLevels.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public static void RegistLimitOpenInfo(ConfigDataFaBaoLimitOpenInfo p1)
	{
		s_openLevels.set_Item(p1.PlayerLevel, p1);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLimitOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLimitOpenInfo(ConfigDataFaBaoLimitOpenInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PlayerLevel_ = p1.PlayerLevel_;
		LimitModeIds_ = p1.LimitModeIds_.Clone();
		OpenHours_ = p1.OpenHours_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLimitOpenInfo Clone()
	{
		return new ConfigDataFaBaoLimitOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoLimitOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLimitOpenInfo p1)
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
		if (PlayerLevel != p1.PlayerLevel)
		{
			return false;
		}
		if (!LimitModeIds_.Equals(p1.LimitModeIds_))
		{
			return false;
		}
		if (OpenHours != p1.OpenHours)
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
		if (PlayerLevel != 0)
		{
			num ^= PlayerLevel.GetHashCode();
		}
		num ^= LimitModeIds_.GetHashCode();
		if (OpenHours != 0)
		{
			num ^= OpenHours.GetHashCode();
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
		if (PlayerLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PlayerLevel);
		}
		LimitModeIds_.WriteTo(p1, _repeated_LimitModeIds_codec);
		if (OpenHours != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OpenHours);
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
		if (PlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerLevel);
		}
		num += LimitModeIds_.CalculateSize(_repeated_LimitModeIds_codec);
		if (OpenHours != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpenHours);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoLimitOpenInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PlayerLevel != 0)
		{
			PlayerLevel = p1.PlayerLevel;
		}
		if (LimitModeIds_ == CommonFields.DefaultInts)
		{
			LimitModeIds_ = CommonFields.TempInts;
			LimitModeIds_.Add(p1.LimitModeIds_);
			if (LimitModeIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LimitModeIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LimitModeIds_.Add(p1.LimitModeIds_);
		}
		if (p1.OpenHours != 0)
		{
			OpenHours = p1.OpenHours;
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
				PlayerLevel = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (LimitModeIds_ == CommonFields.DefaultInts)
				{
					LimitModeIds_ = CommonFields.TempInts;
					LimitModeIds_.AddEntriesFrom(p1, _repeated_LimitModeIds_codec);
					if (LimitModeIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LimitModeIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LimitModeIds_.AddEntriesFrom(p1, _repeated_LimitModeIds_codec);
				}
				break;
			case 40u:
				OpenHours = p1.ReadInt32();
				break;
			}
		}
	}
}
