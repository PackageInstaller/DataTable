using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNoviceMissionInfo : IMessage<ConfigDataNoviceMissionInfo>, IMessage, IEquatable<ConfigDataNoviceMissionInfo>, IDeepCloneable<ConfigDataNoviceMissionInfo>
{
	private static readonly MessageParser<ConfigDataNoviceMissionInfo> _parser = new MessageParser<ConfigDataNoviceMissionInfo>(() => new ConfigDataNoviceMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AcceptQuestFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AcceptQuest_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AcceptQuest_ = CommonFields.DefaultInts;

	public const int ActivateTimeFieldNumber = 4;

	private int ActivateTime_;

	public const int DeactivateTimeFieldNumber = 5;

	private int DeactivateTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNoviceMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNoviceMissionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AcceptQuest => AcceptQuest_;

	[DebuggerNonUserCode]
	public int ActivateTime
	{
		get
		{
			return ActivateTime_;
		}
		set
		{
			ActivateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeactivateTime
	{
		get
		{
			return DeactivateTime_;
		}
		set
		{
			DeactivateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceMissionInfo(ConfigDataNoviceMissionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AcceptQuest_ = _1.AcceptQuest_.Clone();
		ActivateTime_ = _1.ActivateTime_;
		DeactivateTime_ = _1.DeactivateTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceMissionInfo Clone()
	{
		return new ConfigDataNoviceMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataNoviceMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNoviceMissionInfo _1)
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
		if (!AcceptQuest_.Equals(_1.AcceptQuest_))
		{
			return false;
		}
		if (ActivateTime != _1.ActivateTime)
		{
			return false;
		}
		if (DeactivateTime != _1.DeactivateTime)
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
		num ^= AcceptQuest_.GetHashCode();
		if (ActivateTime != 0)
		{
			num ^= ActivateTime.GetHashCode();
		}
		if (DeactivateTime != 0)
		{
			num ^= DeactivateTime.GetHashCode();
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
		AcceptQuest_.WriteTo(_1, _repeated_AcceptQuest_codec);
		if (ActivateTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ActivateTime);
		}
		if (DeactivateTime != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DeactivateTime);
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
		num += AcceptQuest_.CalculateSize(_repeated_AcceptQuest_codec);
		if (ActivateTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivateTime);
		}
		if (DeactivateTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeactivateTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNoviceMissionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (AcceptQuest_ == CommonFields.DefaultInts)
		{
			AcceptQuest_ = CommonFields.TempInts;
			AcceptQuest_.Add(_1.AcceptQuest_);
			if (AcceptQuest_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AcceptQuest_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AcceptQuest_.Add(_1.AcceptQuest_);
		}
		if (_1.ActivateTime != 0)
		{
			ActivateTime = _1.ActivateTime;
		}
		if (_1.DeactivateTime != 0)
		{
			DeactivateTime = _1.DeactivateTime;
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
				if (AcceptQuest_ == CommonFields.DefaultInts)
				{
					AcceptQuest_ = CommonFields.TempInts;
					AcceptQuest_.AddEntriesFrom(_1, _repeated_AcceptQuest_codec);
					if (AcceptQuest_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AcceptQuest_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AcceptQuest_.AddEntriesFrom(_1, _repeated_AcceptQuest_codec);
				}
				break;
			case 32u:
				ActivateTime = _1.ReadInt32();
				break;
			case 40u:
				DeactivateTime = _1.ReadInt32();
				break;
			}
		}
	}
}
