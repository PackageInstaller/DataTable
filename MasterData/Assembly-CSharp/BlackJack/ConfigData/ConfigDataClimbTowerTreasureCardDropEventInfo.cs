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
	public ConfigDataClimbTowerTreasureCardDropEventInfo(ConfigDataClimbTowerTreasureCardDropEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ProduceCount_ = p1.ProduceCount_;
		TreasureCardPool_ = p1.TreasureCardPool_.Clone();
		TreasureCardRatio_ = p1.TreasureCardRatio_.Clone();
		IsCurse_ = p1.IsCurse_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardDropEventInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardDropEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataClimbTowerTreasureCardDropEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardDropEventInfo p1)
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
		if (ProduceCount != p1.ProduceCount)
		{
			return false;
		}
		if (!TreasureCardPool_.Equals(p1.TreasureCardPool_))
		{
			return false;
		}
		if (!TreasureCardRatio_.Equals(p1.TreasureCardRatio_))
		{
			return false;
		}
		if (IsCurse != p1.IsCurse)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ProduceCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ProduceCount);
		}
		TreasureCardPool_.WriteTo(p1, _repeated_TreasureCardPool_codec);
		TreasureCardRatio_.WriteTo(p1, _repeated_TreasureCardRatio_codec);
		if (IsCurse)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsCurse);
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
	public void MergeFrom(ConfigDataClimbTowerTreasureCardDropEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ProduceCount != 0)
		{
			ProduceCount = p1.ProduceCount;
		}
		if (TreasureCardPool_ == CommonFields.DefaultInts)
		{
			TreasureCardPool_ = CommonFields.TempInts;
			TreasureCardPool_.Add(p1.TreasureCardPool_);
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
			TreasureCardPool_.Add(p1.TreasureCardPool_);
		}
		if (TreasureCardRatio_ == CommonFields.DefaultInts)
		{
			TreasureCardRatio_ = CommonFields.TempInts;
			TreasureCardRatio_.Add(p1.TreasureCardRatio_);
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
			TreasureCardRatio_.Add(p1.TreasureCardRatio_);
		}
		if (p1.IsCurse)
		{
			IsCurse = p1.IsCurse;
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
				ProduceCount = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (TreasureCardPool_ == CommonFields.DefaultInts)
				{
					TreasureCardPool_ = CommonFields.TempInts;
					TreasureCardPool_.AddEntriesFrom(p1, _repeated_TreasureCardPool_codec);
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
					TreasureCardPool_.AddEntriesFrom(p1, _repeated_TreasureCardPool_codec);
				}
				break;
			case 40u:
			case 42u:
				if (TreasureCardRatio_ == CommonFields.DefaultInts)
				{
					TreasureCardRatio_ = CommonFields.TempInts;
					TreasureCardRatio_.AddEntriesFrom(p1, _repeated_TreasureCardRatio_codec);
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
					TreasureCardRatio_.AddEntriesFrom(p1, _repeated_TreasureCardRatio_codec);
				}
				break;
			case 48u:
				IsCurse = p1.ReadBool();
				break;
			}
		}
	}
}
