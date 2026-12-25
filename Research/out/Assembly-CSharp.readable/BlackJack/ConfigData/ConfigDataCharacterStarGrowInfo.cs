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
	public ConfigDataCharacterStarGrowInfo(ConfigDataCharacterStarGrowInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Rarity_ = p1.Rarity_;
		ComposeAndUpStarItemId_ = p1.ComposeAndUpStarItemId_;
		UpStarCounts_ = p1.UpStarCounts_.Clone();
		ComposeCount_ = p1.ComposeCount_;
		ClipExchange_ = p1.ClipExchange_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterStarGrowInfo Clone()
	{
		return new ConfigDataCharacterStarGrowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterStarGrowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterStarGrowInfo p1)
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
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (ComposeAndUpStarItemId != p1.ComposeAndUpStarItemId)
		{
			return false;
		}
		if (!UpStarCounts_.Equals(p1.UpStarCounts_))
		{
			return false;
		}
		if (ComposeCount != p1.ComposeCount)
		{
			return false;
		}
		if (ClipExchange != p1.ClipExchange)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Rarity.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Rarity);
		}
		if (ComposeAndUpStarItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ComposeAndUpStarItemId);
		}
		UpStarCounts_.WriteTo(p1, _repeated_UpStarCounts_codec);
		if (ComposeCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ComposeCount);
		}
		if (ClipExchange != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ClipExchange);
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
	public void MergeFrom(ConfigDataCharacterStarGrowInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Rarity.Length != 0)
		{
			Rarity = p1.Rarity;
		}
		if (p1.ComposeAndUpStarItemId != 0)
		{
			ComposeAndUpStarItemId = p1.ComposeAndUpStarItemId;
		}
		if (UpStarCounts_ == CommonFields.DefaultInts)
		{
			UpStarCounts_ = CommonFields.TempInts;
			UpStarCounts_.Add(p1.UpStarCounts_);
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
			UpStarCounts_.Add(p1.UpStarCounts_);
		}
		if (p1.ComposeCount != 0)
		{
			ComposeCount = p1.ComposeCount;
		}
		if (p1.ClipExchange != 0)
		{
			ClipExchange = p1.ClipExchange;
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
			case 26u:
				Rarity = string.Intern(p1.ReadString());
				break;
			case 32u:
				ComposeAndUpStarItemId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (UpStarCounts_ == CommonFields.DefaultInts)
				{
					UpStarCounts_ = CommonFields.TempInts;
					UpStarCounts_.AddEntriesFrom(p1, _repeated_UpStarCounts_codec);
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
					UpStarCounts_.AddEntriesFrom(p1, _repeated_UpStarCounts_codec);
				}
				break;
			case 48u:
				ComposeCount = p1.ReadInt32();
				break;
			case 56u:
				ClipExchange = p1.ReadInt32();
				break;
			}
		}
	}
}
