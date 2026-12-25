using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattleBalanceInfo : IMessage<ConfigDataGuildBattleBalanceInfo>, IMessage, IEquatable<ConfigDataGuildBattleBalanceInfo>, IDeepCloneable<ConfigDataGuildBattleBalanceInfo>
{
	private static readonly MessageParser<ConfigDataGuildBattleBalanceInfo> _parser = new MessageParser<ConfigDataGuildBattleBalanceInfo>(() => new ConfigDataGuildBattleBalanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleBalanceAddDistanceFieldNumber = 3;

	private int BattleBalanceAddDistance_;

	public const int FinalBalanceDropIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FinalBalanceDropIdList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> FinalBalanceDropIdList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattleBalanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattleBalanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleBalanceAddDistance
	{
		get
		{
			return BattleBalanceAddDistance_;
		}
		set
		{
			BattleBalanceAddDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FinalBalanceDropIdList => FinalBalanceDropIdList_;

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleBalanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleBalanceInfo(ConfigDataGuildBattleBalanceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleBalanceAddDistance_ = p1.BattleBalanceAddDistance_;
		FinalBalanceDropIdList_ = p1.FinalBalanceDropIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleBalanceInfo Clone()
	{
		return new ConfigDataGuildBattleBalanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattleBalanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleBalanceInfo p1)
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
		if (BattleBalanceAddDistance != p1.BattleBalanceAddDistance)
		{
			return false;
		}
		if (!FinalBalanceDropIdList_.Equals(p1.FinalBalanceDropIdList_))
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
		if (BattleBalanceAddDistance != 0)
		{
			num ^= BattleBalanceAddDistance.GetHashCode();
		}
		num ^= FinalBalanceDropIdList_.GetHashCode();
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
		if (BattleBalanceAddDistance != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleBalanceAddDistance);
		}
		FinalBalanceDropIdList_.WriteTo(p1, _repeated_FinalBalanceDropIdList_codec);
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
		if (BattleBalanceAddDistance != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleBalanceAddDistance);
		}
		num += FinalBalanceDropIdList_.CalculateSize(_repeated_FinalBalanceDropIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattleBalanceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BattleBalanceAddDistance != 0)
		{
			BattleBalanceAddDistance = p1.BattleBalanceAddDistance;
		}
		if (FinalBalanceDropIdList_ == CommonFields.DefaultInts)
		{
			FinalBalanceDropIdList_ = CommonFields.TempInts;
			FinalBalanceDropIdList_.Add(p1.FinalBalanceDropIdList_);
			if (FinalBalanceDropIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FinalBalanceDropIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FinalBalanceDropIdList_.Add(p1.FinalBalanceDropIdList_);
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
				BattleBalanceAddDistance = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (FinalBalanceDropIdList_ == CommonFields.DefaultInts)
				{
					FinalBalanceDropIdList_ = CommonFields.TempInts;
					FinalBalanceDropIdList_.AddEntriesFrom(p1, _repeated_FinalBalanceDropIdList_codec);
					if (FinalBalanceDropIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FinalBalanceDropIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FinalBalanceDropIdList_.AddEntriesFrom(p1, _repeated_FinalBalanceDropIdList_codec);
				}
				break;
			}
		}
	}
}
