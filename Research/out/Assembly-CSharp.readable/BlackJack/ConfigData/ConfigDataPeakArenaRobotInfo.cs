using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaRobotInfo : IMessage<ConfigDataPeakArenaRobotInfo>, IMessage, IEquatable<ConfigDataPeakArenaRobotInfo>, IDeepCloneable<ConfigDataPeakArenaRobotInfo>
{
	private static readonly MessageParser<ConfigDataPeakArenaRobotInfo> _parser = new MessageParser<ConfigDataPeakArenaRobotInfo>(() => new ConfigDataPeakArenaRobotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RuleFieldNumber = 3;

	private PeakArenaRobotRule Rule_;

	public const int ParamFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Param_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Param_ = CommonFields.DefaultInts;

	public const int FormationIDFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_FormationID_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> FormationID_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaRobotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaRobotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public PeakArenaRobotRule Rule
	{
		get
		{
			return Rule_;
		}
		set
		{
			Rule_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Param => Param_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationID => FormationID_;

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRobotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRobotInfo(ConfigDataPeakArenaRobotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Rule_ = p1.Rule_;
		Param_ = p1.Param_.Clone();
		FormationID_ = p1.FormationID_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaRobotInfo Clone()
	{
		return new ConfigDataPeakArenaRobotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaRobotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaRobotInfo p1)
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
		if (Rule != p1.Rule)
		{
			return false;
		}
		if (!Param_.Equals(p1.Param_))
		{
			return false;
		}
		if (!FormationID_.Equals(p1.FormationID_))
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
		if (Rule != PeakArenaRobotRule.PeakArenaRobotRule_Unknow)
		{
			num ^= Rule.GetHashCode();
		}
		num ^= Param_.GetHashCode();
		num ^= FormationID_.GetHashCode();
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
		if (Rule != PeakArenaRobotRule.PeakArenaRobotRule_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Rule);
		}
		Param_.WriteTo(p1, _repeated_Param_codec);
		FormationID_.WriteTo(p1, _repeated_FormationID_codec);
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
		if (Rule != PeakArenaRobotRule.PeakArenaRobotRule_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rule);
		}
		num += Param_.CalculateSize(_repeated_Param_codec);
		num += FormationID_.CalculateSize(_repeated_FormationID_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaRobotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Rule != PeakArenaRobotRule.PeakArenaRobotRule_Unknow)
		{
			Rule = p1.Rule;
		}
		if (Param_ == CommonFields.DefaultInts)
		{
			Param_ = CommonFields.TempInts;
			Param_.Add(p1.Param_);
			if (Param_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Param_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Param_.Add(p1.Param_);
		}
		if (FormationID_ == CommonFields.DefaultInts)
		{
			FormationID_ = CommonFields.TempInts;
			FormationID_.Add(p1.FormationID_);
			if (FormationID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FormationID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FormationID_.Add(p1.FormationID_);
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
				Rule_ = (PeakArenaRobotRule)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (Param_ == CommonFields.DefaultInts)
				{
					Param_ = CommonFields.TempInts;
					Param_.AddEntriesFrom(p1, _repeated_Param_codec);
					if (Param_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Param_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Param_.AddEntriesFrom(p1, _repeated_Param_codec);
				}
				break;
			case 40u:
			case 42u:
				if (FormationID_ == CommonFields.DefaultInts)
				{
					FormationID_ = CommonFields.TempInts;
					FormationID_.AddEntriesFrom(p1, _repeated_FormationID_codec);
					if (FormationID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FormationID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FormationID_.AddEntriesFrom(p1, _repeated_FormationID_codec);
				}
				break;
			}
		}
	}
}
