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
	public ConfigDataMoraleEffectInfo(ConfigDataMoraleEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ItemInfo_ = _1.ItemInfo_.Clone();
		Efx_ = _1.Efx_;
		Point_ = _1.Point_.Clone();
		RightPoint_ = _1.RightPoint_.Clone();
		StartPoint_ = _1.StartPoint_;
		ShowInfo_ = _1.ShowInfo_.Clone();
		BasePoint_ = _1.BasePoint_;
		State_ = _1.State_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMoraleEffectInfo Clone()
	{
		return new ConfigDataMoraleEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMoraleEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMoraleEffectInfo _1)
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
		if (!ItemInfo_.Equals(_1.ItemInfo_))
		{
			return false;
		}
		if (Efx != _1.Efx)
		{
			return false;
		}
		if (!Point_.Equals(_1.Point_))
		{
			return false;
		}
		if (!RightPoint_.Equals(_1.RightPoint_))
		{
			return false;
		}
		if (StartPoint != _1.StartPoint)
		{
			return false;
		}
		if (!ShowInfo_.Equals(_1.ShowInfo_))
		{
			return false;
		}
		if (BasePoint != _1.BasePoint)
		{
			return false;
		}
		if (!State_.Equals(_1.State_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ItemInfo_.WriteTo(_1, _repeated_ItemInfo_codec);
		if (Efx.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Efx);
		}
		Point_.WriteTo(_1, _repeated_Point_codec);
		RightPoint_.WriteTo(_1, _repeated_RightPoint_codec);
		if (StartPoint != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(StartPoint);
		}
		ShowInfo_.WriteTo(_1, _repeated_ShowInfo_codec);
		if (BasePoint != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(BasePoint);
		}
		State_.WriteTo(_1, _repeated_State_codec);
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
	public void MergeFrom(ConfigDataMoraleEffectInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ItemInfo_ == CommonFields.DefaultInts)
		{
			ItemInfo_ = CommonFields.TempInts;
			ItemInfo_.Add(_1.ItemInfo_);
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
			ItemInfo_.Add(_1.ItemInfo_);
		}
		if (_1.Efx.Length != 0)
		{
			Efx = _1.Efx;
		}
		if (Point_ == CommonFields.DefaultInts)
		{
			Point_ = CommonFields.TempInts;
			Point_.Add(_1.Point_);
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
			Point_.Add(_1.Point_);
		}
		if (RightPoint_ == CommonFields.DefaultInts)
		{
			RightPoint_ = CommonFields.TempInts;
			RightPoint_.Add(_1.RightPoint_);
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
			RightPoint_.Add(_1.RightPoint_);
		}
		if (_1.StartPoint != 0)
		{
			StartPoint = _1.StartPoint;
		}
		if (ShowInfo_ == CommonFields.DefaultMoraleShowInfos)
		{
			ShowInfo_ = CommonFields.TempMoraleShowInfos;
			ShowInfo_.Add(_1.ShowInfo_);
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
			ShowInfo_.Add(_1.ShowInfo_);
		}
		if (_1.BasePoint != 0)
		{
			BasePoint = _1.BasePoint;
		}
		if (State_ == CommonFields.DefaultMoraleShowInfos)
		{
			State_ = CommonFields.TempMoraleShowInfos;
			State_.Add(_1.State_);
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
			State_.Add(_1.State_);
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
			case 26u:
				if (ItemInfo_ == CommonFields.DefaultInts)
				{
					ItemInfo_ = CommonFields.TempInts;
					ItemInfo_.AddEntriesFrom(_1, _repeated_ItemInfo_codec);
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
					ItemInfo_.AddEntriesFrom(_1, _repeated_ItemInfo_codec);
				}
				break;
			case 34u:
				Efx = string.Intern(_1.ReadString());
				break;
			case 40u:
			case 42u:
				if (Point_ == CommonFields.DefaultInts)
				{
					Point_ = CommonFields.TempInts;
					Point_.AddEntriesFrom(_1, _repeated_Point_codec);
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
					Point_.AddEntriesFrom(_1, _repeated_Point_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RightPoint_ == CommonFields.DefaultInts)
				{
					RightPoint_ = CommonFields.TempInts;
					RightPoint_.AddEntriesFrom(_1, _repeated_RightPoint_codec);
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
					RightPoint_.AddEntriesFrom(_1, _repeated_RightPoint_codec);
				}
				break;
			case 56u:
				StartPoint = _1.ReadInt32();
				break;
			case 66u:
				if (ShowInfo_ == CommonFields.DefaultMoraleShowInfos)
				{
					ShowInfo_ = CommonFields.TempMoraleShowInfos;
					ShowInfo_.AddEntriesFrom(_1, _repeated_ShowInfo_codec);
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
					ShowInfo_.AddEntriesFrom(_1, _repeated_ShowInfo_codec);
				}
				break;
			case 72u:
				BasePoint = _1.ReadInt32();
				break;
			case 82u:
				if (State_ == CommonFields.DefaultMoraleShowInfos)
				{
					State_ = CommonFields.TempMoraleShowInfos;
					State_.AddEntriesFrom(_1, _repeated_State_codec);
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
					State_.AddEntriesFrom(_1, _repeated_State_codec);
				}
				break;
			}
		}
	}
}
