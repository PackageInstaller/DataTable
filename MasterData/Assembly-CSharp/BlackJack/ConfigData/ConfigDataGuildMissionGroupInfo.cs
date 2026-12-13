using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildMissionGroupInfo : IMessage<ConfigDataGuildMissionGroupInfo>, IMessage, IEquatable<ConfigDataGuildMissionGroupInfo>, IDeepCloneable<ConfigDataGuildMissionGroupInfo>
{
	private static readonly MessageParser<ConfigDataGuildMissionGroupInfo> _parser = new MessageParser<ConfigDataGuildMissionGroupInfo>(() => new ConfigDataGuildMissionGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MissionListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MissionList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildMissionGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildMissionGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionGroupInfo(ConfigDataGuildMissionGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MissionList_ = _1.MissionList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildMissionGroupInfo Clone()
	{
		return new ConfigDataGuildMissionGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildMissionGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildMissionGroupInfo _1)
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
		if (!MissionList_.Equals(_1.MissionList_))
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
		num ^= MissionList_.GetHashCode();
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
		MissionList_.WriteTo(_1, _repeated_MissionList_codec);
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
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildMissionGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(_1.MissionList_);
			if (MissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionList_.Add(_1.MissionList_);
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
			case 26u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
					if (MissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
				}
				break;
			}
		}
	}
}
