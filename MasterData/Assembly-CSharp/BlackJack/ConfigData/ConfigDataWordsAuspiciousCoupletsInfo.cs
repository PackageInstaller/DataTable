using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWordsAuspiciousCoupletsInfo : IMessage<ConfigDataWordsAuspiciousCoupletsInfo>, IMessage, IEquatable<ConfigDataWordsAuspiciousCoupletsInfo>, IDeepCloneable<ConfigDataWordsAuspiciousCoupletsInfo>
{
	private static readonly MessageParser<ConfigDataWordsAuspiciousCoupletsInfo> _parser = new MessageParser<ConfigDataWordsAuspiciousCoupletsInfo>(() => new ConfigDataWordsAuspiciousCoupletsInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TopScrollFieldNumber = 3;

	private static readonly FieldCodec<WordFillInfo> _repeated_TopScroll_codec = FieldCodec.ForMessage(26u, WordFillInfo.Parser);

	private RepeatedField<WordFillInfo> TopScroll_ = CommonFields.DefaultWordFillInfos;

	public const int TopScrollContentFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_TopScrollContent_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> TopScrollContent_ = CommonFields.DefaultInts;

	public const int RightScrollFieldNumber = 5;

	private static readonly FieldCodec<WordFillInfo> _repeated_RightScroll_codec = FieldCodec.ForMessage(42u, WordFillInfo.Parser);

	private RepeatedField<WordFillInfo> RightScroll_ = CommonFields.DefaultWordFillInfos;

	public const int RightScrollContentFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RightScrollContent_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RightScrollContent_ = CommonFields.DefaultInts;

	public const int LeftScrollFieldNumber = 7;

	private static readonly FieldCodec<WordFillInfo> _repeated_LeftScroll_codec = FieldCodec.ForMessage(58u, WordFillInfo.Parser);

	private RepeatedField<WordFillInfo> LeftScroll_ = CommonFields.DefaultWordFillInfos;

	public const int LeftScrollContentFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_LeftScrollContent_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> LeftScrollContent_ = CommonFields.DefaultInts;

	public const int RewardFieldNumber = 9;

	private int Reward_;

	public const int PreCoupletsFieldNumber = 10;

	private int PreCouplets_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWordsAuspiciousCoupletsInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWordsAuspiciousCoupletsInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<WordFillInfo> TopScroll => TopScroll_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TopScrollContent => TopScrollContent_;

	[DebuggerNonUserCode]
	public RepeatedField<WordFillInfo> RightScroll => RightScroll_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RightScrollContent => RightScrollContent_;

	[DebuggerNonUserCode]
	public RepeatedField<WordFillInfo> LeftScroll => LeftScroll_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LeftScrollContent => LeftScrollContent_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PreCouplets
	{
		get
		{
			return PreCouplets_;
		}
		set
		{
			PreCouplets_ = value;
		}
	}

	public List<WordFillInfo> GetWordFillInfos(CoupletsScrollType p1)
	{
		return p1 switch
		{
			CoupletsScrollType.CoupletsScrollType_TopScroll => TopScroll, 
			CoupletsScrollType.CoupletsScrollType_RightScroll => RightScroll, 
			CoupletsScrollType.CoupletsScrollType_LeftScroll => LeftScroll, 
			_ => new List<WordFillInfo>(), 
		};
	}

	[DebuggerNonUserCode]
	public ConfigDataWordsAuspiciousCoupletsInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWordsAuspiciousCoupletsInfo(ConfigDataWordsAuspiciousCoupletsInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		TopScroll_ = p1.TopScroll_.Clone();
		TopScrollContent_ = p1.TopScrollContent_.Clone();
		RightScroll_ = p1.RightScroll_.Clone();
		RightScrollContent_ = p1.RightScrollContent_.Clone();
		LeftScroll_ = p1.LeftScroll_.Clone();
		LeftScrollContent_ = p1.LeftScrollContent_.Clone();
		Reward_ = p1.Reward_;
		PreCouplets_ = p1.PreCouplets_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWordsAuspiciousCoupletsInfo Clone()
	{
		return new ConfigDataWordsAuspiciousCoupletsInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWordsAuspiciousCoupletsInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWordsAuspiciousCoupletsInfo p1)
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
		if (!TopScroll_.Equals(p1.TopScroll_))
		{
			return false;
		}
		if (!TopScrollContent_.Equals(p1.TopScrollContent_))
		{
			return false;
		}
		if (!RightScroll_.Equals(p1.RightScroll_))
		{
			return false;
		}
		if (!RightScrollContent_.Equals(p1.RightScrollContent_))
		{
			return false;
		}
		if (!LeftScroll_.Equals(p1.LeftScroll_))
		{
			return false;
		}
		if (!LeftScrollContent_.Equals(p1.LeftScrollContent_))
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (PreCouplets != p1.PreCouplets)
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
		num ^= TopScroll_.GetHashCode();
		num ^= TopScrollContent_.GetHashCode();
		num ^= RightScroll_.GetHashCode();
		num ^= RightScrollContent_.GetHashCode();
		num ^= LeftScroll_.GetHashCode();
		num ^= LeftScrollContent_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (PreCouplets != 0)
		{
			num ^= PreCouplets.GetHashCode();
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
		TopScroll_.WriteTo(p1, _repeated_TopScroll_codec);
		TopScrollContent_.WriteTo(p1, _repeated_TopScrollContent_codec);
		RightScroll_.WriteTo(p1, _repeated_RightScroll_codec);
		RightScrollContent_.WriteTo(p1, _repeated_RightScrollContent_codec);
		LeftScroll_.WriteTo(p1, _repeated_LeftScroll_codec);
		LeftScrollContent_.WriteTo(p1, _repeated_LeftScrollContent_codec);
		if (Reward != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Reward);
		}
		if (PreCouplets != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(PreCouplets);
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
		num += TopScroll_.CalculateSize(_repeated_TopScroll_codec);
		num += TopScrollContent_.CalculateSize(_repeated_TopScrollContent_codec);
		num += RightScroll_.CalculateSize(_repeated_RightScroll_codec);
		num += RightScrollContent_.CalculateSize(_repeated_RightScrollContent_codec);
		num += LeftScroll_.CalculateSize(_repeated_LeftScroll_codec);
		num += LeftScrollContent_.CalculateSize(_repeated_LeftScrollContent_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (PreCouplets != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreCouplets);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWordsAuspiciousCoupletsInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (TopScroll_ == CommonFields.DefaultWordFillInfos)
		{
			TopScroll_ = CommonFields.TempWordFillInfos;
			TopScroll_.Add(p1.TopScroll_);
			if (TopScroll_.Count != 0)
			{
				CommonFields.TempWordFillInfos = new RepeatedField<WordFillInfo>();
			}
			else
			{
				TopScroll_ = CommonFields.DefaultWordFillInfos;
			}
		}
		else
		{
			TopScroll_.Add(p1.TopScroll_);
		}
		if (TopScrollContent_ == CommonFields.DefaultInts)
		{
			TopScrollContent_ = CommonFields.TempInts;
			TopScrollContent_.Add(p1.TopScrollContent_);
			if (TopScrollContent_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TopScrollContent_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TopScrollContent_.Add(p1.TopScrollContent_);
		}
		if (RightScroll_ == CommonFields.DefaultWordFillInfos)
		{
			RightScroll_ = CommonFields.TempWordFillInfos;
			RightScroll_.Add(p1.RightScroll_);
			if (RightScroll_.Count != 0)
			{
				CommonFields.TempWordFillInfos = new RepeatedField<WordFillInfo>();
			}
			else
			{
				RightScroll_ = CommonFields.DefaultWordFillInfos;
			}
		}
		else
		{
			RightScroll_.Add(p1.RightScroll_);
		}
		if (RightScrollContent_ == CommonFields.DefaultInts)
		{
			RightScrollContent_ = CommonFields.TempInts;
			RightScrollContent_.Add(p1.RightScrollContent_);
			if (RightScrollContent_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RightScrollContent_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RightScrollContent_.Add(p1.RightScrollContent_);
		}
		if (LeftScroll_ == CommonFields.DefaultWordFillInfos)
		{
			LeftScroll_ = CommonFields.TempWordFillInfos;
			LeftScroll_.Add(p1.LeftScroll_);
			if (LeftScroll_.Count != 0)
			{
				CommonFields.TempWordFillInfos = new RepeatedField<WordFillInfo>();
			}
			else
			{
				LeftScroll_ = CommonFields.DefaultWordFillInfos;
			}
		}
		else
		{
			LeftScroll_.Add(p1.LeftScroll_);
		}
		if (LeftScrollContent_ == CommonFields.DefaultInts)
		{
			LeftScrollContent_ = CommonFields.TempInts;
			LeftScrollContent_.Add(p1.LeftScrollContent_);
			if (LeftScrollContent_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LeftScrollContent_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LeftScrollContent_.Add(p1.LeftScrollContent_);
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.PreCouplets != 0)
		{
			PreCouplets = p1.PreCouplets;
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
				if (TopScroll_ == CommonFields.DefaultWordFillInfos)
				{
					TopScroll_ = CommonFields.TempWordFillInfos;
					TopScroll_.AddEntriesFrom(p1, _repeated_TopScroll_codec);
					if (TopScroll_.Count != 0)
					{
						CommonFields.TempWordFillInfos = new RepeatedField<WordFillInfo>();
					}
					else
					{
						TopScroll_ = CommonFields.DefaultWordFillInfos;
					}
				}
				else
				{
					TopScroll_.AddEntriesFrom(p1, _repeated_TopScroll_codec);
				}
				break;
			case 32u:
			case 34u:
				if (TopScrollContent_ == CommonFields.DefaultInts)
				{
					TopScrollContent_ = CommonFields.TempInts;
					TopScrollContent_.AddEntriesFrom(p1, _repeated_TopScrollContent_codec);
					if (TopScrollContent_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TopScrollContent_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TopScrollContent_.AddEntriesFrom(p1, _repeated_TopScrollContent_codec);
				}
				break;
			case 42u:
				if (RightScroll_ == CommonFields.DefaultWordFillInfos)
				{
					RightScroll_ = CommonFields.TempWordFillInfos;
					RightScroll_.AddEntriesFrom(p1, _repeated_RightScroll_codec);
					if (RightScroll_.Count != 0)
					{
						CommonFields.TempWordFillInfos = new RepeatedField<WordFillInfo>();
					}
					else
					{
						RightScroll_ = CommonFields.DefaultWordFillInfos;
					}
				}
				else
				{
					RightScroll_.AddEntriesFrom(p1, _repeated_RightScroll_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RightScrollContent_ == CommonFields.DefaultInts)
				{
					RightScrollContent_ = CommonFields.TempInts;
					RightScrollContent_.AddEntriesFrom(p1, _repeated_RightScrollContent_codec);
					if (RightScrollContent_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RightScrollContent_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RightScrollContent_.AddEntriesFrom(p1, _repeated_RightScrollContent_codec);
				}
				break;
			case 58u:
				if (LeftScroll_ == CommonFields.DefaultWordFillInfos)
				{
					LeftScroll_ = CommonFields.TempWordFillInfos;
					LeftScroll_.AddEntriesFrom(p1, _repeated_LeftScroll_codec);
					if (LeftScroll_.Count != 0)
					{
						CommonFields.TempWordFillInfos = new RepeatedField<WordFillInfo>();
					}
					else
					{
						LeftScroll_ = CommonFields.DefaultWordFillInfos;
					}
				}
				else
				{
					LeftScroll_.AddEntriesFrom(p1, _repeated_LeftScroll_codec);
				}
				break;
			case 64u:
			case 66u:
				if (LeftScrollContent_ == CommonFields.DefaultInts)
				{
					LeftScrollContent_ = CommonFields.TempInts;
					LeftScrollContent_.AddEntriesFrom(p1, _repeated_LeftScrollContent_codec);
					if (LeftScrollContent_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LeftScrollContent_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LeftScrollContent_.AddEntriesFrom(p1, _repeated_LeftScrollContent_codec);
				}
				break;
			case 72u:
				Reward = p1.ReadInt32();
				break;
			case 80u:
				PreCouplets = p1.ReadInt32();
				break;
			}
		}
	}
}
