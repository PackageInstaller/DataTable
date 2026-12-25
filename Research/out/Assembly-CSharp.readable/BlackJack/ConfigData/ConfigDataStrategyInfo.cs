using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStrategyInfo : IMessage<ConfigDataStrategyInfo>, IMessage, IEquatable<ConfigDataStrategyInfo>, IDeepCloneable<ConfigDataStrategyInfo>
{
	private static readonly MessageParser<ConfigDataStrategyInfo> _parser = new MessageParser<ConfigDataStrategyInfo>(() => new ConfigDataStrategyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StrategiesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Strategies_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Strategies_ = CommonFields.DefaultInts;

	public const int IsUseSystemDanmuFieldNumber = 4;

	private bool IsUseSystemDanmu_;

	public const int DanmuListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DanmuList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DanmuList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStrategyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStrategyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Strategies => Strategies_;

	[DebuggerNonUserCode]
	public bool IsUseSystemDanmu
	{
		get
		{
			return IsUseSystemDanmu_;
		}
		set
		{
			IsUseSystemDanmu_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DanmuList => DanmuList_;

	[DebuggerNonUserCode]
	public ConfigDataStrategyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStrategyInfo(ConfigDataStrategyInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Strategies_ = p1.Strategies_.Clone();
		IsUseSystemDanmu_ = p1.IsUseSystemDanmu_;
		DanmuList_ = p1.DanmuList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStrategyInfo Clone()
	{
		return new ConfigDataStrategyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStrategyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStrategyInfo p1)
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
		if (!Strategies_.Equals(p1.Strategies_))
		{
			return false;
		}
		if (IsUseSystemDanmu != p1.IsUseSystemDanmu)
		{
			return false;
		}
		if (!DanmuList_.Equals(p1.DanmuList_))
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
		num ^= Strategies_.GetHashCode();
		if (IsUseSystemDanmu)
		{
			num ^= IsUseSystemDanmu.GetHashCode();
		}
		num ^= DanmuList_.GetHashCode();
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
		Strategies_.WriteTo(p1, _repeated_Strategies_codec);
		if (IsUseSystemDanmu)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsUseSystemDanmu);
		}
		DanmuList_.WriteTo(p1, _repeated_DanmuList_codec);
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
		num += Strategies_.CalculateSize(_repeated_Strategies_codec);
		if (IsUseSystemDanmu)
		{
			num += 2;
		}
		num += DanmuList_.CalculateSize(_repeated_DanmuList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStrategyInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Strategies_ == CommonFields.DefaultInts)
		{
			Strategies_ = CommonFields.TempInts;
			Strategies_.Add(p1.Strategies_);
			if (Strategies_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Strategies_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Strategies_.Add(p1.Strategies_);
		}
		if (p1.IsUseSystemDanmu)
		{
			IsUseSystemDanmu = p1.IsUseSystemDanmu;
		}
		if (DanmuList_ == CommonFields.DefaultInts)
		{
			DanmuList_ = CommonFields.TempInts;
			DanmuList_.Add(p1.DanmuList_);
			if (DanmuList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DanmuList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DanmuList_.Add(p1.DanmuList_);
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
				if (Strategies_ == CommonFields.DefaultInts)
				{
					Strategies_ = CommonFields.TempInts;
					Strategies_.AddEntriesFrom(p1, _repeated_Strategies_codec);
					if (Strategies_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Strategies_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Strategies_.AddEntriesFrom(p1, _repeated_Strategies_codec);
				}
				break;
			case 32u:
				IsUseSystemDanmu = p1.ReadBool();
				break;
			case 40u:
			case 42u:
				if (DanmuList_ == CommonFields.DefaultInts)
				{
					DanmuList_ = CommonFields.TempInts;
					DanmuList_.AddEntriesFrom(p1, _repeated_DanmuList_codec);
					if (DanmuList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DanmuList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DanmuList_.AddEntriesFrom(p1, _repeated_DanmuList_codec);
				}
				break;
			}
		}
	}
}
