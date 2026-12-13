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
	public ConfigDataUnrealSeaShenMoUIComplement(ConfigDataUnrealSeaShenMoUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		TimeLineID_ = _1.TimeLineID_;
		ScreenSpaceDissolveSettingPath_ = _1.ScreenSpaceDissolveSettingPath_;
		ActorList_ = _1.ActorList_.Clone();
		CharpterDescName_ = _1.CharpterDescName_;
		CharpterDescAppearFxPath_ = _1.CharpterDescAppearFxPath_;
		CharpterDescDisappearFxPath_ = _1.CharpterDescDisappearFxPath_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaShenMoUIComplement Clone()
	{
		return new ConfigDataUnrealSeaShenMoUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaShenMoUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaShenMoUIComplement _1)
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
		if (TimeLineID != _1.TimeLineID)
		{
			return false;
		}
		if (ScreenSpaceDissolveSettingPath != _1.ScreenSpaceDissolveSettingPath)
		{
			return false;
		}
		if (!ActorList_.Equals(_1.ActorList_))
		{
			return false;
		}
		if (CharpterDescName != _1.CharpterDescName)
		{
			return false;
		}
		if (CharpterDescAppearFxPath != _1.CharpterDescAppearFxPath)
		{
			return false;
		}
		if (CharpterDescDisappearFxPath != _1.CharpterDescDisappearFxPath)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (TimeLineID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TimeLineID);
		}
		if (ScreenSpaceDissolveSettingPath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ScreenSpaceDissolveSettingPath);
		}
		ActorList_.WriteTo(_1, _repeated_ActorList_codec);
		if (CharpterDescName.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(CharpterDescName);
		}
		if (CharpterDescAppearFxPath.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(CharpterDescAppearFxPath);
		}
		if (CharpterDescDisappearFxPath.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(CharpterDescDisappearFxPath);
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
	public void MergeFrom(ConfigDataUnrealSeaShenMoUIComplement _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.TimeLineID != 0)
		{
			TimeLineID = _1.TimeLineID;
		}
		if (_1.ScreenSpaceDissolveSettingPath.Length != 0)
		{
			ScreenSpaceDissolveSettingPath = _1.ScreenSpaceDissolveSettingPath;
		}
		if (ActorList_ == CommonFields.DefaultShenMoActorInfos)
		{
			ActorList_ = CommonFields.TempShenMoActorInfos;
			ActorList_.Add(_1.ActorList_);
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
			ActorList_.Add(_1.ActorList_);
		}
		if (_1.CharpterDescName.Length != 0)
		{
			CharpterDescName = _1.CharpterDescName;
		}
		if (_1.CharpterDescAppearFxPath.Length != 0)
		{
			CharpterDescAppearFxPath = _1.CharpterDescAppearFxPath;
		}
		if (_1.CharpterDescDisappearFxPath.Length != 0)
		{
			CharpterDescDisappearFxPath = _1.CharpterDescDisappearFxPath;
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
				TimeLineID = _1.ReadInt32();
				break;
			case 34u:
				ScreenSpaceDissolveSettingPath = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (ActorList_ == CommonFields.DefaultShenMoActorInfos)
				{
					ActorList_ = CommonFields.TempShenMoActorInfos;
					ActorList_.AddEntriesFrom(_1, _repeated_ActorList_codec);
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
					ActorList_.AddEntriesFrom(_1, _repeated_ActorList_codec);
				}
				break;
			case 50u:
				CharpterDescName = string.Intern(_1.ReadString());
				break;
			case 58u:
				CharpterDescAppearFxPath = string.Intern(_1.ReadString());
				break;
			case 66u:
				CharpterDescDisappearFxPath = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
