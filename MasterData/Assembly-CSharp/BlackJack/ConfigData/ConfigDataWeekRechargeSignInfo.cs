using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWeekRechargeSignInfo : IMessage<ConfigDataWeekRechargeSignInfo>, IMessage, IEquatable<ConfigDataWeekRechargeSignInfo>, IDeepCloneable<ConfigDataWeekRechargeSignInfo>
{
	private static readonly MessageParser<ConfigDataWeekRechargeSignInfo> _parser = new MessageParser<ConfigDataWeekRechargeSignInfo>(() => new ConfigDataWeekRechargeSignInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IsDefaultActiveFieldNumber = 3;

	private bool IsDefaultActive_;

	public const int Rewards1FieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_Rewards1_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Rewards1_ = CommonFields.DefaultItemInfos;

	public const int Rewards2FieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_Rewards2_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Rewards2_ = CommonFields.DefaultItemInfos;

	public const int Rewards3FieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_Rewards3_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Rewards3_ = CommonFields.DefaultItemInfos;

	public const int Rewards4FieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_Rewards4_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Rewards4_ = CommonFields.DefaultItemInfos;

	public const int Rewards5FieldNumber = 8;

	private static readonly FieldCodec<ItemInfo> _repeated_Rewards5_codec = FieldCodec.ForMessage(66u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Rewards5_ = CommonFields.DefaultItemInfos;

	public const int Rewards6FieldNumber = 9;

	private static readonly FieldCodec<ItemInfo> _repeated_Rewards6_codec = FieldCodec.ForMessage(74u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Rewards6_ = CommonFields.DefaultItemInfos;

	public const int Rewards7FieldNumber = 10;

	private static readonly FieldCodec<ItemInfo> _repeated_Rewards7_codec = FieldCodec.ForMessage(82u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Rewards7_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWeekRechargeSignInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWeekRechargeSignInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool IsDefaultActive
	{
		get
		{
			return IsDefaultActive_;
		}
		set
		{
			IsDefaultActive_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Rewards1 => Rewards1_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Rewards2 => Rewards2_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Rewards3 => Rewards3_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Rewards4 => Rewards4_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Rewards5 => Rewards5_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Rewards6 => Rewards6_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Rewards7 => Rewards7_;

	[DebuggerNonUserCode]
	public ConfigDataWeekRechargeSignInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWeekRechargeSignInfo(ConfigDataWeekRechargeSignInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		IsDefaultActive_ = p1.IsDefaultActive_;
		Rewards1_ = p1.Rewards1_.Clone();
		Rewards2_ = p1.Rewards2_.Clone();
		Rewards3_ = p1.Rewards3_.Clone();
		Rewards4_ = p1.Rewards4_.Clone();
		Rewards5_ = p1.Rewards5_.Clone();
		Rewards6_ = p1.Rewards6_.Clone();
		Rewards7_ = p1.Rewards7_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWeekRechargeSignInfo Clone()
	{
		return new ConfigDataWeekRechargeSignInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWeekRechargeSignInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWeekRechargeSignInfo p1)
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
		if (IsDefaultActive != p1.IsDefaultActive)
		{
			return false;
		}
		if (!Rewards1_.Equals(p1.Rewards1_))
		{
			return false;
		}
		if (!Rewards2_.Equals(p1.Rewards2_))
		{
			return false;
		}
		if (!Rewards3_.Equals(p1.Rewards3_))
		{
			return false;
		}
		if (!Rewards4_.Equals(p1.Rewards4_))
		{
			return false;
		}
		if (!Rewards5_.Equals(p1.Rewards5_))
		{
			return false;
		}
		if (!Rewards6_.Equals(p1.Rewards6_))
		{
			return false;
		}
		if (!Rewards7_.Equals(p1.Rewards7_))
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
		if (IsDefaultActive)
		{
			num ^= IsDefaultActive.GetHashCode();
		}
		num ^= Rewards1_.GetHashCode();
		num ^= Rewards2_.GetHashCode();
		num ^= Rewards3_.GetHashCode();
		num ^= Rewards4_.GetHashCode();
		num ^= Rewards5_.GetHashCode();
		num ^= Rewards6_.GetHashCode();
		num ^= Rewards7_.GetHashCode();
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
		if (IsDefaultActive)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsDefaultActive);
		}
		Rewards1_.WriteTo(p1, _repeated_Rewards1_codec);
		Rewards2_.WriteTo(p1, _repeated_Rewards2_codec);
		Rewards3_.WriteTo(p1, _repeated_Rewards3_codec);
		Rewards4_.WriteTo(p1, _repeated_Rewards4_codec);
		Rewards5_.WriteTo(p1, _repeated_Rewards5_codec);
		Rewards6_.WriteTo(p1, _repeated_Rewards6_codec);
		Rewards7_.WriteTo(p1, _repeated_Rewards7_codec);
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
		if (IsDefaultActive)
		{
			num += 2;
		}
		num += Rewards1_.CalculateSize(_repeated_Rewards1_codec);
		num += Rewards2_.CalculateSize(_repeated_Rewards2_codec);
		num += Rewards3_.CalculateSize(_repeated_Rewards3_codec);
		num += Rewards4_.CalculateSize(_repeated_Rewards4_codec);
		num += Rewards5_.CalculateSize(_repeated_Rewards5_codec);
		num += Rewards6_.CalculateSize(_repeated_Rewards6_codec);
		num += Rewards7_.CalculateSize(_repeated_Rewards7_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWeekRechargeSignInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.IsDefaultActive)
		{
			IsDefaultActive = p1.IsDefaultActive;
		}
		if (Rewards1_ == CommonFields.DefaultItemInfos)
		{
			Rewards1_ = CommonFields.TempItemInfos;
			Rewards1_.Add(p1.Rewards1_);
			if (Rewards1_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Rewards1_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Rewards1_.Add(p1.Rewards1_);
		}
		if (Rewards2_ == CommonFields.DefaultItemInfos)
		{
			Rewards2_ = CommonFields.TempItemInfos;
			Rewards2_.Add(p1.Rewards2_);
			if (Rewards2_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Rewards2_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Rewards2_.Add(p1.Rewards2_);
		}
		if (Rewards3_ == CommonFields.DefaultItemInfos)
		{
			Rewards3_ = CommonFields.TempItemInfos;
			Rewards3_.Add(p1.Rewards3_);
			if (Rewards3_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Rewards3_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Rewards3_.Add(p1.Rewards3_);
		}
		if (Rewards4_ == CommonFields.DefaultItemInfos)
		{
			Rewards4_ = CommonFields.TempItemInfos;
			Rewards4_.Add(p1.Rewards4_);
			if (Rewards4_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Rewards4_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Rewards4_.Add(p1.Rewards4_);
		}
		if (Rewards5_ == CommonFields.DefaultItemInfos)
		{
			Rewards5_ = CommonFields.TempItemInfos;
			Rewards5_.Add(p1.Rewards5_);
			if (Rewards5_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Rewards5_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Rewards5_.Add(p1.Rewards5_);
		}
		if (Rewards6_ == CommonFields.DefaultItemInfos)
		{
			Rewards6_ = CommonFields.TempItemInfos;
			Rewards6_.Add(p1.Rewards6_);
			if (Rewards6_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Rewards6_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Rewards6_.Add(p1.Rewards6_);
		}
		if (Rewards7_ == CommonFields.DefaultItemInfos)
		{
			Rewards7_ = CommonFields.TempItemInfos;
			Rewards7_.Add(p1.Rewards7_);
			if (Rewards7_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Rewards7_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Rewards7_.Add(p1.Rewards7_);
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
				IsDefaultActive = p1.ReadBool();
				break;
			case 34u:
				if (Rewards1_ == CommonFields.DefaultItemInfos)
				{
					Rewards1_ = CommonFields.TempItemInfos;
					Rewards1_.AddEntriesFrom(p1, _repeated_Rewards1_codec);
					if (Rewards1_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Rewards1_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Rewards1_.AddEntriesFrom(p1, _repeated_Rewards1_codec);
				}
				break;
			case 42u:
				if (Rewards2_ == CommonFields.DefaultItemInfos)
				{
					Rewards2_ = CommonFields.TempItemInfos;
					Rewards2_.AddEntriesFrom(p1, _repeated_Rewards2_codec);
					if (Rewards2_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Rewards2_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Rewards2_.AddEntriesFrom(p1, _repeated_Rewards2_codec);
				}
				break;
			case 50u:
				if (Rewards3_ == CommonFields.DefaultItemInfos)
				{
					Rewards3_ = CommonFields.TempItemInfos;
					Rewards3_.AddEntriesFrom(p1, _repeated_Rewards3_codec);
					if (Rewards3_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Rewards3_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Rewards3_.AddEntriesFrom(p1, _repeated_Rewards3_codec);
				}
				break;
			case 58u:
				if (Rewards4_ == CommonFields.DefaultItemInfos)
				{
					Rewards4_ = CommonFields.TempItemInfos;
					Rewards4_.AddEntriesFrom(p1, _repeated_Rewards4_codec);
					if (Rewards4_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Rewards4_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Rewards4_.AddEntriesFrom(p1, _repeated_Rewards4_codec);
				}
				break;
			case 66u:
				if (Rewards5_ == CommonFields.DefaultItemInfos)
				{
					Rewards5_ = CommonFields.TempItemInfos;
					Rewards5_.AddEntriesFrom(p1, _repeated_Rewards5_codec);
					if (Rewards5_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Rewards5_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Rewards5_.AddEntriesFrom(p1, _repeated_Rewards5_codec);
				}
				break;
			case 74u:
				if (Rewards6_ == CommonFields.DefaultItemInfos)
				{
					Rewards6_ = CommonFields.TempItemInfos;
					Rewards6_.AddEntriesFrom(p1, _repeated_Rewards6_codec);
					if (Rewards6_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Rewards6_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Rewards6_.AddEntriesFrom(p1, _repeated_Rewards6_codec);
				}
				break;
			case 82u:
				if (Rewards7_ == CommonFields.DefaultItemInfos)
				{
					Rewards7_ = CommonFields.TempItemInfos;
					Rewards7_.AddEntriesFrom(p1, _repeated_Rewards7_codec);
					if (Rewards7_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Rewards7_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Rewards7_.AddEntriesFrom(p1, _repeated_Rewards7_codec);
				}
				break;
			}
		}
	}
}
