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
	public ConfigDataGuildBattleBalanceInfo(ConfigDataGuildBattleBalanceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleBalanceAddDistance_ = _1.BattleBalanceAddDistance_;
		FinalBalanceDropIdList_ = _1.FinalBalanceDropIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleBalanceInfo Clone()
	{
		return new ConfigDataGuildBattleBalanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattleBalanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleBalanceInfo _1)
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
		if (BattleBalanceAddDistance != _1.BattleBalanceAddDistance)
		{
			return false;
		}
		if (!FinalBalanceDropIdList_.Equals(_1.FinalBalanceDropIdList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BattleBalanceAddDistance != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleBalanceAddDistance);
		}
		FinalBalanceDropIdList_.WriteTo(_1, _repeated_FinalBalanceDropIdList_codec);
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
	public void MergeFrom(ConfigDataGuildBattleBalanceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BattleBalanceAddDistance != 0)
		{
			BattleBalanceAddDistance = _1.BattleBalanceAddDistance;
		}
		if (FinalBalanceDropIdList_ == CommonFields.DefaultInts)
		{
			FinalBalanceDropIdList_ = CommonFields.TempInts;
			FinalBalanceDropIdList_.Add(_1.FinalBalanceDropIdList_);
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
			FinalBalanceDropIdList_.Add(_1.FinalBalanceDropIdList_);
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
				BattleBalanceAddDistance = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (FinalBalanceDropIdList_ == CommonFields.DefaultInts)
				{
					FinalBalanceDropIdList_ = CommonFields.TempInts;
					FinalBalanceDropIdList_.AddEntriesFrom(_1, _repeated_FinalBalanceDropIdList_codec);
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
					FinalBalanceDropIdList_.AddEntriesFrom(_1, _repeated_FinalBalanceDropIdList_codec);
				}
				break;
			}
		}
	}
}
