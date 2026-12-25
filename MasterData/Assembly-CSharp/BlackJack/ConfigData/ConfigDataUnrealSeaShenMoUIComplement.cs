using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaShenMoUIComplement : IMessage<ConfigDataUnrealSeaShenMoUIComplement>, IMessage, IEquatable<ConfigDataUnrealSeaShenMoUIComplement>, IDeepCloneable<ConfigDataUnrealSeaShenMoUIComplement>
{
	private static readonly MessageParser<ConfigDataUnrealSeaShenMoUIComplement> _parser = new MessageParser<ConfigDataUnrealSeaShenMoUIComplement>(() => new ConfigDataUnrealSeaShenMoUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TimeLineIDFieldNumber = 3;

	private int TimeLineID_;

	public const int ScreenSpaceDissolveSettingPathFieldNumber = 4;

	private string ScreenSpaceDissolveSettingPath_ = "";

	public const int ActorListFieldNumber = 5;

	private static readonly FieldCodec<ShenMoActorInfo> _repeated_ActorList_codec = FieldCodec.ForMessage(42u, ShenMoActorInfo.Parser);

	private RepeatedField<ShenMoActorInfo> ActorList_ = CommonFields.DefaultShenMoActorInfos;

	public const int CharpterDescNameFieldNumber = 6;

	private string CharpterDescName_ = "";

	public const int CharpterDescAppearFxPathFieldNumber = 7;

	private string CharpterDescAppearFxPath_ = "";

	public const int CharpterDescDisappearFxPathFieldNumber = 8;

	private string CharpterDescDisappearFxPath_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaShenMoUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaShenMoUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int TimeLineID
	{
		get
		{
			return TimeLineID_;
		}
		set
		{
			TimeLineID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ScreenSpaceDissolveSettingPath
	{
		get
		{
			return ScreenSpaceDissolveSettingPath_;
		}
		set
		{
			ScreenSpaceDissolveSettingPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ShenMoActorInfo> ActorList => ActorList_;

	[DebuggerNonUserCode]
	public string CharpterDescName
	{
		get
		{
			return CharpterDescName_;
		}
		set
		{
			CharpterDescName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CharpterDescAppearFxPath
	{
		get
		{
			return CharpterDescAppearFxPath_;
		}
		set
		{
			CharpterDescAppearFxPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CharpterDescDisappearFxPath
	{
		get
		{
			return CharpterDescDisappearFxPath_;
		}
		set
		{
			CharpterDescDisappearFxPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaShenMoUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaShenMoUIComplement(ConfigDataUnrealSeaShenMoUIComplement p1)
		: this()
	{
		ID_ = p1.ID_;
		TimeLineID_ = p1.TimeLineID_;
		ScreenSpaceDissolveSettingPath_ = p1.ScreenSpaceDissolveSettingPath_;
		ActorList_ = p1.ActorList_.Clone();
		CharpterDescName_ = p1.CharpterDescName_;
		CharpterDescAppearFxPath_ = p1.CharpterDescAppearFxPath_;
		CharpterDescDisappearFxPath_ = p1.CharpterDescDisappearFxPath_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaShenMoUIComplement Clone()
	{
		return new ConfigDataUnrealSeaShenMoUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaShenMoUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaShenMoUIComplement p1)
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
		if (TimeLineID != p1.TimeLineID)
		{
			return false;
		}
		if (ScreenSpaceDissolveSettingPath != p1.ScreenSpaceDissolveSettingPath)
		{
			return false;
		}
		if (!ActorList_.Equals(p1.ActorList_))
		{
			return false;
		}
		if (CharpterDescName != p1.CharpterDescName)
		{
			return false;
		}
		if (CharpterDescAppearFxPath != p1.CharpterDescAppearFxPath)
		{
			return false;
		}
		if (CharpterDescDisappearFxPath != p1.CharpterDescDisappearFxPath)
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
		if (TimeLineID != 0)
		{
			num ^= TimeLineID.GetHashCode();
		}
		if (ScreenSpaceDissolveSettingPath.Length != 0)
		{
			num ^= ScreenSpaceDissolveSettingPath.GetHashCode();
		}
		num ^= ActorList_.GetHashCode();
		if (CharpterDescName.Length != 0)
		{
			num ^= CharpterDescName.GetHashCode();
		}
		if (CharpterDescAppearFxPath.Length != 0)
		{
			num ^= CharpterDescAppearFxPath.GetHashCode();
		}
		if (CharpterDescDisappearFxPath.Length != 0)
		{
			num ^= CharpterDescDisappearFxPath.GetHashCode();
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
		if (TimeLineID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TimeLineID);
		}
		if (ScreenSpaceDissolveSettingPath.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(ScreenSpaceDissolveSettingPath);
		}
		ActorList_.WriteTo(p1, _repeated_ActorList_codec);
		if (CharpterDescName.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(CharpterDescName);
		}
		if (CharpterDescAppearFxPath.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(CharpterDescAppearFxPath);
		}
		if (CharpterDescDisappearFxPath.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(CharpterDescDisappearFxPath);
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
		if (TimeLineID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeLineID);
		}
		if (ScreenSpaceDissolveSettingPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScreenSpaceDissolveSettingPath);
		}
		num += ActorList_.CalculateSize(_repeated_ActorList_codec);
		if (CharpterDescName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CharpterDescName);
		}
		if (CharpterDescAppearFxPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CharpterDescAppearFxPath);
		}
		if (CharpterDescDisappearFxPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CharpterDescDisappearFxPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaShenMoUIComplement p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.TimeLineID != 0)
		{
			TimeLineID = p1.TimeLineID;
		}
		if (p1.ScreenSpaceDissolveSettingPath.Length != 0)
		{
			ScreenSpaceDissolveSettingPath = p1.ScreenSpaceDissolveSettingPath;
		}
		if (ActorList_ == CommonFields.DefaultShenMoActorInfos)
		{
			ActorList_ = CommonFields.TempShenMoActorInfos;
			ActorList_.Add(p1.ActorList_);
			if (ActorList_.Count != 0)
			{
				CommonFields.TempShenMoActorInfos = new RepeatedField<ShenMoActorInfo>();
			}
			else
			{
				ActorList_ = CommonFields.DefaultShenMoActorInfos;
			}
		}
		else
		{
			ActorList_.Add(p1.ActorList_);
		}
		if (p1.CharpterDescName.Length != 0)
		{
			CharpterDescName = p1.CharpterDescName;
		}
		if (p1.CharpterDescAppearFxPath.Length != 0)
		{
			CharpterDescAppearFxPath = p1.CharpterDescAppearFxPath;
		}
		if (p1.CharpterDescDisappearFxPath.Length != 0)
		{
			CharpterDescDisappearFxPath = p1.CharpterDescDisappearFxPath;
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
				TimeLineID = p1.ReadInt32();
				break;
			case 34u:
				ScreenSpaceDissolveSettingPath = string.Intern(p1.ReadString());
				break;
			case 42u:
				if (ActorList_ == CommonFields.DefaultShenMoActorInfos)
				{
					ActorList_ = CommonFields.TempShenMoActorInfos;
					ActorList_.AddEntriesFrom(p1, _repeated_ActorList_codec);
					if (ActorList_.Count != 0)
					{
						CommonFields.TempShenMoActorInfos = new RepeatedField<ShenMoActorInfo>();
					}
					else
					{
						ActorList_ = CommonFields.DefaultShenMoActorInfos;
					}
				}
				else
				{
					ActorList_.AddEntriesFrom(p1, _repeated_ActorList_codec);
				}
				break;
			case 50u:
				CharpterDescName = string.Intern(p1.ReadString());
				break;
			case 58u:
				CharpterDescAppearFxPath = string.Intern(p1.ReadString());
				break;
			case 66u:
				CharpterDescDisappearFxPath = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
