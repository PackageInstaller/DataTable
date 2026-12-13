using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTreasureCardDropEventInfo : IMessage<ConfigDataClimbTowerTreasureCardDropEventInfo>, IMessage, IEquatable<ConfigDataClimbTowerTreasureCardDropEventInfo>, IDeepCloneable<ConfigDataClimbTowerTreasureCardDropEventInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerTreasureCardDropEventInfo> _parser = new MessageParser<ConfigDataClimbTowerTreasureCardDropEventInfo>(() => new ConfigDataClimbTowerTreasureCardDropEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ProduceCountFieldNumber = 3;

	private int ProduceCount_;

	public const int TreasureCardPoolFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TreasureCardPool_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> TreasureCardPool_ = CommonFields.DefaultInts;

	public const int TreasureCardRatioFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_TreasureCardRatio_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> TreasureCardRatio_ = CommonFields.DefaultInts;

	public const int IsCurseFieldNumber = 6;

	private bool IsCurse_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTreasureCardDropEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTreasureCardDropEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ProduceCount
	{
		get
		{
			return ProduceCount_;
		}
		set
		{
			ProduceCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureCardPool => TreasureCardPool_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TreasureCardRatio => TreasureCardRatio_;

	[DebuggerNonUserCode]
	public bool IsCurse
	{
		get
		{
			return IsCurse_;
		}
		set
		{
			IsCurse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardDropEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardDropEventInfo(ConfigDataClimbTowerTreasureCardDropEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ProduceCount_ = _1.ProduceCount_;
		TreasureCardPool_ = _1.TreasureCardPool_.Clone();
		TreasureCardRatio_ = _1.TreasureCardRatio_.Clone();
		IsCurse_ = _1.IsCurse_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardDropEventInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardDropEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerTreasureCardDropEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardDropEventInfo _1)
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
		if (ProduceCount != _1.ProduceCount)
		{
			return false;
		}
		if (!TreasureCardPool_.Equals(_1.TreasureCardPool_))
		{
			return false;
		}
		if (!TreasureCardRatio_.Equals(_1.TreasureCardRatio_))
		{
			return false;
		}
		if (IsCurse != _1.IsCurse)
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
		if (ProduceCount != 0)
		{
			num ^= ProduceCount.GetHashCode();
		}
		num ^= TreasureCardPool_.GetHashCode();
		num ^= TreasureCardRatio_.GetHashCode();
		if (IsCurse)
		{
			num ^= IsCurse.GetHashCode();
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
		if (ProduceCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ProduceCount);
		}
		TreasureCardPool_.WriteTo(_1, _repeated_TreasureCardPool_codec);
		TreasureCardRatio_.WriteTo(_1, _repeated_TreasureCardRatio_codec);
		if (IsCurse)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsCurse);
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
		if (ProduceCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProduceCount);
		}
		num += TreasureCardPool_.CalculateSize(_repeated_TreasureCardPool_codec);
		num += TreasureCardRatio_.CalculateSize(_repeated_TreasureCardRatio_codec);
		if (IsCurse)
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
	public void MergeFrom(ConfigDataClimbTowerTreasureCardDropEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ProduceCount != 0)
		{
			ProduceCount = _1.ProduceCount;
		}
		if (TreasureCardPool_ == CommonFields.DefaultInts)
		{
			TreasureCardPool_ = CommonFields.TempInts;
			TreasureCardPool_.Add(_1.TreasureCardPool_);
			if (TreasureCardPool_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TreasureCardPool_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TreasureCardPool_.Add(_1.TreasureCardPool_);
		}
		if (TreasureCardRatio_ == CommonFields.DefaultInts)
		{
			TreasureCardRatio_ = CommonFields.TempInts;
			TreasureCardRatio_.Add(_1.TreasureCardRatio_);
			if (TreasureCardRatio_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TreasureCardRatio_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TreasureCardRatio_.Add(_1.TreasureCardRatio_);
		}
		if (_1.IsCurse)
		{
			IsCurse = _1.IsCurse;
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
				ProduceCount = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (TreasureCardPool_ == CommonFields.DefaultInts)
				{
					TreasureCardPool_ = CommonFields.TempInts;
					TreasureCardPool_.AddEntriesFrom(_1, _repeated_TreasureCardPool_codec);
					if (TreasureCardPool_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TreasureCardPool_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TreasureCardPool_.AddEntriesFrom(_1, _repeated_TreasureCardPool_codec);
				}
				break;
			case 40u:
			case 42u:
				if (TreasureCardRatio_ == CommonFields.DefaultInts)
				{
					TreasureCardRatio_ = CommonFields.TempInts;
					TreasureCardRatio_.AddEntriesFrom(_1, _repeated_TreasureCardRatio_codec);
					if (TreasureCardRatio_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TreasureCardRatio_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TreasureCardRatio_.AddEntriesFrom(_1, _repeated_TreasureCardRatio_codec);
				}
				break;
			case 48u:
				IsCurse = _1.ReadBool();
				break;
			}
		}
	}
}
