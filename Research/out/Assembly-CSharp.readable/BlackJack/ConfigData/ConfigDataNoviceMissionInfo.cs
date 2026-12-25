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
	public ConfigDataNoviceMissionInfo(ConfigDataNoviceMissionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AcceptQuest_ = p1.AcceptQuest_.Clone();
		ActivateTime_ = p1.ActivateTime_;
		DeactivateTime_ = p1.DeactivateTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceMissionInfo Clone()
	{
		return new ConfigDataNoviceMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataNoviceMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNoviceMissionInfo p1)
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
		if (!AcceptQuest_.Equals(p1.AcceptQuest_))
		{
			return false;
		}
		if (ActivateTime != p1.ActivateTime)
		{
			return false;
		}
		if (DeactivateTime != p1.DeactivateTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		AcceptQuest_.WriteTo(p1, _repeated_AcceptQuest_codec);
		if (ActivateTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ActivateTime);
		}
		if (DeactivateTime != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DeactivateTime);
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
	public void MergeFrom(ConfigDataNoviceMissionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (AcceptQuest_ == CommonFields.DefaultInts)
		{
			AcceptQuest_ = CommonFields.TempInts;
			AcceptQuest_.Add(p1.AcceptQuest_);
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
			AcceptQuest_.Add(p1.AcceptQuest_);
		}
		if (p1.ActivateTime != 0)
		{
			ActivateTime = p1.ActivateTime;
		}
		if (p1.DeactivateTime != 0)
		{
			DeactivateTime = p1.DeactivateTime;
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
				if (AcceptQuest_ == CommonFields.DefaultInts)
				{
					AcceptQuest_ = CommonFields.TempInts;
					AcceptQuest_.AddEntriesFrom(p1, _repeated_AcceptQuest_codec);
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
					AcceptQuest_.AddEntriesFrom(p1, _repeated_AcceptQuest_codec);
				}
				break;
			case 32u:
				ActivateTime = p1.ReadInt32();
				break;
			case 40u:
				DeactivateTime = p1.ReadInt32();
				break;
			}
		}
	}
}
