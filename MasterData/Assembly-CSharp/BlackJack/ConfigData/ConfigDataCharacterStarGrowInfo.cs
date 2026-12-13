using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterStarGrowInfo : IMessage<ConfigDataCharacterStarGrowInfo>, IMessage, IEquatable<ConfigDataCharacterStarGrowInfo>, IDeepCloneable<ConfigDataCharacterStarGrowInfo>
{
	public static Dictionary<int, List<int>> frag2CharIds = new Dictionary<int, List<int>>();

	private static readonly MessageParser<ConfigDataCharacterStarGrowInfo> _parser = new MessageParser<ConfigDataCharacterStarGrowInfo>(() => new ConfigDataCharacterStarGrowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RarityFieldNumber = 3;

	private string Rarity_ = "";

	public const int ComposeAndUpStarItemIdFieldNumber = 4;

	private int ComposeAndUpStarItemId_;

	public const int UpStarCountsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UpStarCounts_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> UpStarCounts_ = CommonFields.DefaultInts;

	public const int ComposeCountFieldNumber = 6;

	private int ComposeCount_;

	public const int ClipExchangeFieldNumber = 7;

	private int ClipExchange_;

	public int FullStarCount => UpStarCounts.Count + 1;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterStarGrowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterStarGrowInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ComposeAndUpStarItemId
	{
		get
		{
			return ComposeAndUpStarItemId_;
		}
		set
		{
			ComposeAndUpStarItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UpStarCounts => UpStarCounts_;

	[DebuggerNonUserCode]
	public int ComposeCount
	{
		get
		{
			return ComposeCount_;
		}
		set
		{
			ComposeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClipExchange
	{
		get
		{
			return ClipExchange_;
		}
		set
		{
			ClipExchange_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStarGrowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStarGrowInfo(ConfigDataCharacterStarGrowInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Rarity_ = _1.Rarity_;
		ComposeAndUpStarItemId_ = _1.ComposeAndUpStarItemId_;
		UpStarCounts_ = _1.UpStarCounts_.Clone();
		ComposeCount_ = _1.ComposeCount_;
		ClipExchange_ = _1.ClipExchange_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStarGrowInfo Clone()
	{
		return new ConfigDataCharacterStarGrowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterStarGrowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStarGrowInfo _1)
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
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (ComposeAndUpStarItemId != _1.ComposeAndUpStarItemId)
		{
			return false;
		}
		if (!UpStarCounts_.Equals(_1.UpStarCounts_))
		{
			return false;
		}
		if (ComposeCount != _1.ComposeCount)
		{
			return false;
		}
		if (ClipExchange != _1.ClipExchange)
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
		if (Rarity.Length != 0)
		{
			num ^= Rarity.GetHashCode();
		}
		if (ComposeAndUpStarItemId != 0)
		{
			num ^= ComposeAndUpStarItemId.GetHashCode();
		}
		num ^= UpStarCounts_.GetHashCode();
		if (ComposeCount != 0)
		{
			num ^= ComposeCount.GetHashCode();
		}
		if (ClipExchange != 0)
		{
			num ^= ClipExchange.GetHashCode();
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
		if (Rarity.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Rarity);
		}
		if (ComposeAndUpStarItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ComposeAndUpStarItemId);
		}
		UpStarCounts_.WriteTo(_1, _repeated_UpStarCounts_codec);
		if (ComposeCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ComposeCount);
		}
		if (ClipExchange != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ClipExchange);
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
		if (Rarity.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Rarity);
		}
		if (ComposeAndUpStarItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComposeAndUpStarItemId);
		}
		num += UpStarCounts_.CalculateSize(_repeated_UpStarCounts_codec);
		if (ComposeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ComposeCount);
		}
		if (ClipExchange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClipExchange);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterStarGrowInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Rarity.Length != 0)
		{
			Rarity = _1.Rarity;
		}
		if (_1.ComposeAndUpStarItemId != 0)
		{
			ComposeAndUpStarItemId = _1.ComposeAndUpStarItemId;
		}
		if (UpStarCounts_ == CommonFields.DefaultInts)
		{
			UpStarCounts_ = CommonFields.TempInts;
			UpStarCounts_.Add(_1.UpStarCounts_);
			if (UpStarCounts_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UpStarCounts_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UpStarCounts_.Add(_1.UpStarCounts_);
		}
		if (_1.ComposeCount != 0)
		{
			ComposeCount = _1.ComposeCount;
		}
		if (_1.ClipExchange != 0)
		{
			ClipExchange = _1.ClipExchange;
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
			case 26u:
				Rarity = string.Intern(_1.ReadString());
				break;
			case 32u:
				ComposeAndUpStarItemId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (UpStarCounts_ == CommonFields.DefaultInts)
				{
					UpStarCounts_ = CommonFields.TempInts;
					UpStarCounts_.AddEntriesFrom(_1, _repeated_UpStarCounts_codec);
					if (UpStarCounts_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UpStarCounts_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UpStarCounts_.AddEntriesFrom(_1, _repeated_UpStarCounts_codec);
				}
				break;
			case 48u:
				ComposeCount = _1.ReadInt32();
				break;
			case 56u:
				ClipExchange = _1.ReadInt32();
				break;
			}
		}
	}
}
