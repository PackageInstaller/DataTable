using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMoraleEffectInfo : IMessage<ConfigDataMoraleEffectInfo>, IMessage, IEquatable<ConfigDataMoraleEffectInfo>, IDeepCloneable<ConfigDataMoraleEffectInfo>
{
	private static readonly MessageParser<ConfigDataMoraleEffectInfo> _parser = new MessageParser<ConfigDataMoraleEffectInfo>(() => new ConfigDataMoraleEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemInfoFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ItemInfo_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ItemInfo_ = CommonFields.DefaultInts;

	public const int EfxFieldNumber = 4;

	private string Efx_ = "";

	public const int PointFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Point_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Point_ = CommonFields.DefaultInts;

	public const int RightPointFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RightPoint_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RightPoint_ = CommonFields.DefaultInts;

	public const int StartPointFieldNumber = 7;

	private int StartPoint_;

	public const int ShowInfoFieldNumber = 8;

	private static readonly FieldCodec<MoraleShowInfo> _repeated_ShowInfo_codec = FieldCodec.ForMessage(66u, MoraleShowInfo.Parser);

	private RepeatedField<MoraleShowInfo> ShowInfo_ = CommonFields.DefaultMoraleShowInfos;

	public const int BasePointFieldNumber = 9;

	private int BasePoint_;

	public const int StateFieldNumber = 10;

	private static readonly FieldCodec<MoraleShowInfo> _repeated_State_codec = FieldCodec.ForMessage(82u, MoraleShowInfo.Parser);

	private RepeatedField<MoraleShowInfo> State_ = CommonFields.DefaultMoraleShowInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMoraleEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMoraleEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ItemInfo => ItemInfo_;

	[DebuggerNonUserCode]
	public string Efx
	{
		get
		{
			return Efx_;
		}
		set
		{
			Efx_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Point => Point_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RightPoint => RightPoint_;

	[DebuggerNonUserCode]
	public int StartPoint
	{
		get
		{
			return StartPoint_;
		}
		set
		{
			StartPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MoraleShowInfo> ShowInfo => ShowInfo_;

	[DebuggerNonUserCode]
	public int BasePoint
	{
		get
		{
			return BasePoint_;
		}
		set
		{
			BasePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MoraleShowInfo> State => State_;

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectInfo(ConfigDataMoraleEffectInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ItemInfo_ = p1.ItemInfo_.Clone();
		Efx_ = p1.Efx_;
		Point_ = p1.Point_.Clone();
		RightPoint_ = p1.RightPoint_.Clone();
		StartPoint_ = p1.StartPoint_;
		ShowInfo_ = p1.ShowInfo_.Clone();
		BasePoint_ = p1.BasePoint_;
		State_ = p1.State_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectInfo Clone()
	{
		return new ConfigDataMoraleEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMoraleEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoraleEffectInfo p1)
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
		if (!ItemInfo_.Equals(p1.ItemInfo_))
		{
			return false;
		}
		if (Efx != p1.Efx)
		{
			return false;
		}
		if (!Point_.Equals(p1.Point_))
		{
			return false;
		}
		if (!RightPoint_.Equals(p1.RightPoint_))
		{
			return false;
		}
		if (StartPoint != p1.StartPoint)
		{
			return false;
		}
		if (!ShowInfo_.Equals(p1.ShowInfo_))
		{
			return false;
		}
		if (BasePoint != p1.BasePoint)
		{
			return false;
		}
		if (!State_.Equals(p1.State_))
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
		num ^= ItemInfo_.GetHashCode();
		if (Efx.Length != 0)
		{
			num ^= Efx.GetHashCode();
		}
		num ^= Point_.GetHashCode();
		num ^= RightPoint_.GetHashCode();
		if (StartPoint != 0)
		{
			num ^= StartPoint.GetHashCode();
		}
		num ^= ShowInfo_.GetHashCode();
		if (BasePoint != 0)
		{
			num ^= BasePoint.GetHashCode();
		}
		num ^= State_.GetHashCode();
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
		ItemInfo_.WriteTo(p1, _repeated_ItemInfo_codec);
		if (Efx.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Efx);
		}
		Point_.WriteTo(p1, _repeated_Point_codec);
		RightPoint_.WriteTo(p1, _repeated_RightPoint_codec);
		if (StartPoint != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(StartPoint);
		}
		ShowInfo_.WriteTo(p1, _repeated_ShowInfo_codec);
		if (BasePoint != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BasePoint);
		}
		State_.WriteTo(p1, _repeated_State_codec);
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
		num += ItemInfo_.CalculateSize(_repeated_ItemInfo_codec);
		if (Efx.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Efx);
		}
		num += Point_.CalculateSize(_repeated_Point_codec);
		num += RightPoint_.CalculateSize(_repeated_RightPoint_codec);
		if (StartPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartPoint);
		}
		num += ShowInfo_.CalculateSize(_repeated_ShowInfo_codec);
		if (BasePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BasePoint);
		}
		num += State_.CalculateSize(_repeated_State_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMoraleEffectInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ItemInfo_ == CommonFields.DefaultInts)
		{
			ItemInfo_ = CommonFields.TempInts;
			ItemInfo_.Add(p1.ItemInfo_);
			if (ItemInfo_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ItemInfo_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ItemInfo_.Add(p1.ItemInfo_);
		}
		if (p1.Efx.Length != 0)
		{
			Efx = p1.Efx;
		}
		if (Point_ == CommonFields.DefaultInts)
		{
			Point_ = CommonFields.TempInts;
			Point_.Add(p1.Point_);
			if (Point_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Point_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Point_.Add(p1.Point_);
		}
		if (RightPoint_ == CommonFields.DefaultInts)
		{
			RightPoint_ = CommonFields.TempInts;
			RightPoint_.Add(p1.RightPoint_);
			if (RightPoint_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RightPoint_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RightPoint_.Add(p1.RightPoint_);
		}
		if (p1.StartPoint != 0)
		{
			StartPoint = p1.StartPoint;
		}
		if (ShowInfo_ == CommonFields.DefaultMoraleShowInfos)
		{
			ShowInfo_ = CommonFields.TempMoraleShowInfos;
			ShowInfo_.Add(p1.ShowInfo_);
			if (ShowInfo_.Count != 0)
			{
				CommonFields.TempMoraleShowInfos = new RepeatedField<MoraleShowInfo>();
			}
			else
			{
				ShowInfo_ = CommonFields.DefaultMoraleShowInfos;
			}
		}
		else
		{
			ShowInfo_.Add(p1.ShowInfo_);
		}
		if (p1.BasePoint != 0)
		{
			BasePoint = p1.BasePoint;
		}
		if (State_ == CommonFields.DefaultMoraleShowInfos)
		{
			State_ = CommonFields.TempMoraleShowInfos;
			State_.Add(p1.State_);
			if (State_.Count != 0)
			{
				CommonFields.TempMoraleShowInfos = new RepeatedField<MoraleShowInfo>();
			}
			else
			{
				State_ = CommonFields.DefaultMoraleShowInfos;
			}
		}
		else
		{
			State_.Add(p1.State_);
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
				if (ItemInfo_ == CommonFields.DefaultInts)
				{
					ItemInfo_ = CommonFields.TempInts;
					ItemInfo_.AddEntriesFrom(p1, _repeated_ItemInfo_codec);
					if (ItemInfo_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ItemInfo_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ItemInfo_.AddEntriesFrom(p1, _repeated_ItemInfo_codec);
				}
				break;
			case 34u:
				Efx = string.Intern(p1.ReadString());
				break;
			case 40u:
			case 42u:
				if (Point_ == CommonFields.DefaultInts)
				{
					Point_ = CommonFields.TempInts;
					Point_.AddEntriesFrom(p1, _repeated_Point_codec);
					if (Point_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Point_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Point_.AddEntriesFrom(p1, _repeated_Point_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RightPoint_ == CommonFields.DefaultInts)
				{
					RightPoint_ = CommonFields.TempInts;
					RightPoint_.AddEntriesFrom(p1, _repeated_RightPoint_codec);
					if (RightPoint_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RightPoint_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RightPoint_.AddEntriesFrom(p1, _repeated_RightPoint_codec);
				}
				break;
			case 56u:
				StartPoint = p1.ReadInt32();
				break;
			case 66u:
				if (ShowInfo_ == CommonFields.DefaultMoraleShowInfos)
				{
					ShowInfo_ = CommonFields.TempMoraleShowInfos;
					ShowInfo_.AddEntriesFrom(p1, _repeated_ShowInfo_codec);
					if (ShowInfo_.Count != 0)
					{
						CommonFields.TempMoraleShowInfos = new RepeatedField<MoraleShowInfo>();
					}
					else
					{
						ShowInfo_ = CommonFields.DefaultMoraleShowInfos;
					}
				}
				else
				{
					ShowInfo_.AddEntriesFrom(p1, _repeated_ShowInfo_codec);
				}
				break;
			case 72u:
				BasePoint = p1.ReadInt32();
				break;
			case 82u:
				if (State_ == CommonFields.DefaultMoraleShowInfos)
				{
					State_ = CommonFields.TempMoraleShowInfos;
					State_.AddEntriesFrom(p1, _repeated_State_codec);
					if (State_.Count != 0)
					{
						CommonFields.TempMoraleShowInfos = new RepeatedField<MoraleShowInfo>();
					}
					else
					{
						State_ = CommonFields.DefaultMoraleShowInfos;
					}
				}
				else
				{
					State_.AddEntriesFrom(p1, _repeated_State_codec);
				}
				break;
			}
		}
	}
}
