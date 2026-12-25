using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelCityInfo : IMessage<ConfigDataHomeTravelCityInfo>, IMessage, IEquatable<ConfigDataHomeTravelCityInfo>, IDeepCloneable<ConfigDataHomeTravelCityInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelCityInfo> _parser = new MessageParser<ConfigDataHomeTravelCityInfo>(() => new ConfigDataHomeTravelCityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ConditionsFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_Conditions_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> Conditions_ = CommonFields.DefaultConditionInfos;

	public const int BannerImgFieldNumber = 4;

	private string BannerImg_ = "";

	public const int NameLocFieldNumber = 5;

	private string NameLoc_ = "";

	public const int UnlockDescLocFieldNumber = 6;

	private string UnlockDescLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelCityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelCityInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public string BannerImg
	{
		get
		{
			return BannerImg_;
		}
		set
		{
			BannerImg_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameLoc
	{
		get
		{
			return NameLoc_;
		}
		set
		{
			NameLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameLoc);

	[DebuggerNonUserCode]
	public string UnlockDescLoc
	{
		get
		{
			return UnlockDescLoc_;
		}
		set
		{
			UnlockDescLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityInfo(ConfigDataHomeTravelCityInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Conditions_ = p1.Conditions_.Clone();
		BannerImg_ = p1.BannerImg_;
		NameLoc_ = p1.NameLoc_;
		UnlockDescLoc_ = p1.UnlockDescLoc_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCityInfo Clone()
	{
		return new ConfigDataHomeTravelCityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelCityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCityInfo p1)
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
		if (!Conditions_.Equals(p1.Conditions_))
		{
			return false;
		}
		if (BannerImg != p1.BannerImg)
		{
			return false;
		}
		if (NameLoc != p1.NameLoc)
		{
			return false;
		}
		if (UnlockDescLoc != p1.UnlockDescLoc)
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
		num ^= Conditions_.GetHashCode();
		if (BannerImg.Length != 0)
		{
			num ^= BannerImg.GetHashCode();
		}
		if (NameLoc.Length != 0)
		{
			num ^= NameLoc.GetHashCode();
		}
		if (UnlockDescLoc.Length != 0)
		{
			num ^= UnlockDescLoc.GetHashCode();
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
		Conditions_.WriteTo(p1, _repeated_Conditions_codec);
		if (BannerImg.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(BannerImg);
		}
		if (NameLoc.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameLoc);
		}
		if (UnlockDescLoc.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(UnlockDescLoc);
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
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		if (BannerImg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BannerImg);
		}
		if (NameLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameLoc);
		}
		if (UnlockDescLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescLoc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelCityInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(p1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			Conditions_.Add(p1.Conditions_);
		}
		if (p1.BannerImg.Length != 0)
		{
			BannerImg = p1.BannerImg;
		}
		if (p1.NameLoc.Length != 0)
		{
			NameLoc = p1.NameLoc;
		}
		if (p1.UnlockDescLoc.Length != 0)
		{
			UnlockDescLoc = p1.UnlockDescLoc;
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
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 34u:
				BannerImg = string.Intern(p1.ReadString());
				break;
			case 42u:
				NameLoc = string.Intern(p1.ReadString());
				break;
			case 50u:
				UnlockDescLoc = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
