using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCustomPeakArenaPublicHeroPoolInfo : IMessage<ConfigDataCustomPeakArenaPublicHeroPoolInfo>, IMessage, IEquatable<ConfigDataCustomPeakArenaPublicHeroPoolInfo>, IDeepCloneable<ConfigDataCustomPeakArenaPublicHeroPoolInfo>
{
	private static readonly MessageParser<ConfigDataCustomPeakArenaPublicHeroPoolInfo> _parser = new MessageParser<ConfigDataCustomPeakArenaPublicHeroPoolInfo>(() => new ConfigDataCustomPeakArenaPublicHeroPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SelectTimeFieldNumber = 3;

	private string SelectTime_ = "";

	public const int SeasonIdFieldNumber = 4;

	private int SeasonId_;

	public const int OffsetDayFieldNumber = 5;

	private int OffsetDay_;

	public const int SelectedCharIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_SelectedCharIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> SelectedCharIds_ = CommonFields.DefaultInts;

	public DateTime SelectTimeDate { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCustomPeakArenaPublicHeroPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCustomPeakArenaPublicHeroPoolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SelectTime
	{
		get
		{
			return SelectTime_;
		}
		set
		{
			SelectTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OffsetDay
	{
		get
		{
			return OffsetDay_;
		}
		set
		{
			OffsetDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedCharIds => SelectedCharIds_;

	[DebuggerNonUserCode]
	public ConfigDataCustomPeakArenaPublicHeroPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCustomPeakArenaPublicHeroPoolInfo(ConfigDataCustomPeakArenaPublicHeroPoolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SelectTime_ = p1.SelectTime_;
		SeasonId_ = p1.SeasonId_;
		OffsetDay_ = p1.OffsetDay_;
		SelectedCharIds_ = p1.SelectedCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCustomPeakArenaPublicHeroPoolInfo Clone()
	{
		return new ConfigDataCustomPeakArenaPublicHeroPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCustomPeakArenaPublicHeroPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCustomPeakArenaPublicHeroPoolInfo p1)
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
		if (SelectTime != p1.SelectTime)
		{
			return false;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		if (OffsetDay != p1.OffsetDay)
		{
			return false;
		}
		if (!SelectedCharIds_.Equals(p1.SelectedCharIds_))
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
		if (SelectTime.Length != 0)
		{
			num ^= SelectTime.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (OffsetDay != 0)
		{
			num ^= OffsetDay.GetHashCode();
		}
		num ^= SelectedCharIds_.GetHashCode();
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
		if (SelectTime.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SelectTime);
		}
		if (SeasonId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SeasonId);
		}
		if (OffsetDay != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(OffsetDay);
		}
		SelectedCharIds_.WriteTo(p1, _repeated_SelectedCharIds_codec);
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
		if (SelectTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SelectTime);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (OffsetDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OffsetDay);
		}
		num += SelectedCharIds_.CalculateSize(_repeated_SelectedCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCustomPeakArenaPublicHeroPoolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.SelectTime.Length != 0)
		{
			SelectTime = p1.SelectTime;
		}
		if (p1.SeasonId != 0)
		{
			SeasonId = p1.SeasonId;
		}
		if (p1.OffsetDay != 0)
		{
			OffsetDay = p1.OffsetDay;
		}
		if (SelectedCharIds_ == CommonFields.DefaultInts)
		{
			SelectedCharIds_ = CommonFields.TempInts;
			SelectedCharIds_.Add(p1.SelectedCharIds_);
			if (SelectedCharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SelectedCharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SelectedCharIds_.Add(p1.SelectedCharIds_);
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
				SelectTime = string.Intern(p1.ReadString());
				break;
			case 32u:
				SeasonId = p1.ReadInt32();
				break;
			case 40u:
				OffsetDay = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (SelectedCharIds_ == CommonFields.DefaultInts)
				{
					SelectedCharIds_ = CommonFields.TempInts;
					SelectedCharIds_.AddEntriesFrom(p1, _repeated_SelectedCharIds_codec);
					if (SelectedCharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SelectedCharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SelectedCharIds_.AddEntriesFrom(p1, _repeated_SelectedCharIds_codec);
				}
				break;
			}
		}
	}
}
