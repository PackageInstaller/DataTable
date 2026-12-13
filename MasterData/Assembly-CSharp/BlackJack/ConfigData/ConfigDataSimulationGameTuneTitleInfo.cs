using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSimulationGameTuneTitleInfo : IMessage<ConfigDataSimulationGameTuneTitleInfo>, IMessage, IEquatable<ConfigDataSimulationGameTuneTitleInfo>, IDeepCloneable<ConfigDataSimulationGameTuneTitleInfo>
{
	private static readonly MessageParser<ConfigDataSimulationGameTuneTitleInfo> _parser = new MessageParser<ConfigDataSimulationGameTuneTitleInfo>(() => new ConfigDataSimulationGameTuneTitleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondsFieldNumber = 3;

	private static readonly FieldCodec<SGUnLockCond> _repeated_UnlockConds_codec = FieldCodec.ForMessage(26u, SGUnLockCond.Parser);

	private RepeatedField<SGUnLockCond> UnlockConds_ = CommonFields.DefaultSGUnLockConds;

	public const int SortFieldNumber = 4;

	private int Sort_;

	public const int FamePointsBaseFieldNumber = 5;

	private int FamePointsBase_;

	public const int VoiceFieldNumber = 6;

	private string Voice_ = "";

	public const int ShowCondsFieldNumber = 7;

	private static readonly FieldCodec<SGShowCond> _repeated_ShowConds_codec = FieldCodec.ForMessage(58u, SGShowCond.Parser);

	private RepeatedField<SGShowCond> ShowConds_ = CommonFields.DefaultSGShowConds;

	public const int IconFieldNumber = 8;

	private string Icon_ = "";

	public const int TotalTimeFieldNumber = 9;

	private int TotalTime_;

	public const int WordSpeedFieldNumber = 10;

	private int WordSpeed_;

	public const int AnimationFieldNumber = 11;

	private string Animation_ = "";

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	public const int WordStrKeyFieldNumber = 13;

	private string WordStrKey_ = "";

	public const int ShowCond1MsgStrKeyFieldNumber = 14;

	private string ShowCond1MsgStrKey_ = "";

	public const int ShowCond2MsgStrKeyFieldNumber = 15;

	private string ShowCond2MsgStrKey_ = "";

	public const int IntroductionStrKeyFieldNumber = 16;

	private string IntroductionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSimulationGameTuneTitleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSimulationGameTuneTitleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<SGUnLockCond> UnlockConds => UnlockConds_;

	[DebuggerNonUserCode]
	public int Sort
	{
		get
		{
			return Sort_;
		}
		set
		{
			Sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FamePointsBase
	{
		get
		{
			return FamePointsBase_;
		}
		set
		{
			FamePointsBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Voice
	{
		get
		{
			return Voice_;
		}
		set
		{
			Voice_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SGShowCond> ShowConds => ShowConds_;

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int TotalTime
	{
		get
		{
			return TotalTime_;
		}
		set
		{
			TotalTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordSpeed
	{
		get
		{
			return WordSpeed_;
		}
		set
		{
			WordSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Animation
	{
		get
		{
			return Animation_;
		}
		set
		{
			Animation_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string WordStrKey
	{
		get
		{
			return WordStrKey_;
		}
		set
		{
			WordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Word => ConfigDataUtils._0024MGb(WordStrKey);

	[DebuggerNonUserCode]
	public string ShowCond1MsgStrKey
	{
		get
		{
			return ShowCond1MsgStrKey_;
		}
		set
		{
			ShowCond1MsgStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ShowCond1Msg => ConfigDataUtils._0024MGb(ShowCond1MsgStrKey);

	[DebuggerNonUserCode]
	public string ShowCond2MsgStrKey
	{
		get
		{
			return ShowCond2MsgStrKey_;
		}
		set
		{
			ShowCond2MsgStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ShowCond2Msg => ConfigDataUtils._0024MGb(ShowCond2MsgStrKey);

	[DebuggerNonUserCode]
	public string IntroductionStrKey
	{
		get
		{
			return IntroductionStrKey_;
		}
		set
		{
			IntroductionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Introduction => ConfigDataUtils._0024MGb(IntroductionStrKey);

	public int SlotCount()
	{
		int result = 0;
		foreach (SGShowCond showCond in ShowConds)
		{
			if (showCond.Type == SimulationGameShowType.SimulationGameShowType_ActorNeedNum)
			{
				result = showCond.P1;
			}
		}
		return result;
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameTuneTitleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameTuneTitleInfo(ConfigDataSimulationGameTuneTitleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockConds_ = _1.UnlockConds_.Clone();
		Sort_ = _1.Sort_;
		FamePointsBase_ = _1.FamePointsBase_;
		Voice_ = _1.Voice_;
		ShowConds_ = _1.ShowConds_.Clone();
		Icon_ = _1.Icon_;
		TotalTime_ = _1.TotalTime_;
		WordSpeed_ = _1.WordSpeed_;
		Animation_ = _1.Animation_;
		NameStrKey_ = _1.NameStrKey_;
		WordStrKey_ = _1.WordStrKey_;
		ShowCond1MsgStrKey_ = _1.ShowCond1MsgStrKey_;
		ShowCond2MsgStrKey_ = _1.ShowCond2MsgStrKey_;
		IntroductionStrKey_ = _1.IntroductionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameTuneTitleInfo Clone()
	{
		return new ConfigDataSimulationGameTuneTitleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSimulationGameTuneTitleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameTuneTitleInfo _1)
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
		if (!UnlockConds_.Equals(_1.UnlockConds_))
		{
			return false;
		}
		if (Sort != _1.Sort)
		{
			return false;
		}
		if (FamePointsBase != _1.FamePointsBase)
		{
			return false;
		}
		if (Voice != _1.Voice)
		{
			return false;
		}
		if (!ShowConds_.Equals(_1.ShowConds_))
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (TotalTime != _1.TotalTime)
		{
			return false;
		}
		if (WordSpeed != _1.WordSpeed)
		{
			return false;
		}
		if (Animation != _1.Animation)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (WordStrKey != _1.WordStrKey)
		{
			return false;
		}
		if (ShowCond1MsgStrKey != _1.ShowCond1MsgStrKey)
		{
			return false;
		}
		if (ShowCond2MsgStrKey != _1.ShowCond2MsgStrKey)
		{
			return false;
		}
		if (IntroductionStrKey != _1.IntroductionStrKey)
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
		num ^= UnlockConds_.GetHashCode();
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (FamePointsBase != 0)
		{
			num ^= FamePointsBase.GetHashCode();
		}
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
		}
		num ^= ShowConds_.GetHashCode();
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (TotalTime != 0)
		{
			num ^= TotalTime.GetHashCode();
		}
		if (WordSpeed != 0)
		{
			num ^= WordSpeed.GetHashCode();
		}
		if (Animation.Length != 0)
		{
			num ^= Animation.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (WordStrKey.Length != 0)
		{
			num ^= WordStrKey.GetHashCode();
		}
		if (ShowCond1MsgStrKey.Length != 0)
		{
			num ^= ShowCond1MsgStrKey.GetHashCode();
		}
		if (ShowCond2MsgStrKey.Length != 0)
		{
			num ^= ShowCond2MsgStrKey.GetHashCode();
		}
		if (IntroductionStrKey.Length != 0)
		{
			num ^= IntroductionStrKey.GetHashCode();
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
		UnlockConds_.WriteTo(_1, _repeated_UnlockConds_codec);
		if (Sort != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Sort);
		}
		if (FamePointsBase != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(FamePointsBase);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Voice);
		}
		ShowConds_.WriteTo(_1, _repeated_ShowConds_codec);
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(Icon);
		}
		if (TotalTime != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(TotalTime);
		}
		if (WordSpeed != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(WordSpeed);
		}
		if (Animation.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(Animation);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(NameStrKey);
		}
		if (WordStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(WordStrKey);
		}
		if (ShowCond1MsgStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(ShowCond1MsgStrKey);
		}
		if (ShowCond2MsgStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(ShowCond2MsgStrKey);
		}
		if (IntroductionStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(IntroductionStrKey);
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
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (FamePointsBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FamePointsBase);
		}
		if (Voice.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Voice);
		}
		num += ShowConds_.CalculateSize(_repeated_ShowConds_codec);
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (TotalTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTime);
		}
		if (WordSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordSpeed);
		}
		if (Animation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Animation);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (WordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordStrKey);
		}
		if (ShowCond1MsgStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowCond1MsgStrKey);
		}
		if (ShowCond2MsgStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ShowCond2MsgStrKey);
		}
		if (IntroductionStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IntroductionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSimulationGameTuneTitleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
		{
			UnlockConds_ = CommonFields.TempSGUnLockConds;
			UnlockConds_.Add(_1.UnlockConds_);
			if (UnlockConds_.Count != 0)
			{
				CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
			}
			else
			{
				UnlockConds_ = CommonFields.DefaultSGUnLockConds;
			}
		}
		else
		{
			UnlockConds_.Add(_1.UnlockConds_);
		}
		if (_1.Sort != 0)
		{
			Sort = _1.Sort;
		}
		if (_1.FamePointsBase != 0)
		{
			FamePointsBase = _1.FamePointsBase;
		}
		if (_1.Voice.Length != 0)
		{
			Voice = _1.Voice;
		}
		if (ShowConds_ == CommonFields.DefaultSGShowConds)
		{
			ShowConds_ = CommonFields.TempSGShowConds;
			ShowConds_.Add(_1.ShowConds_);
			if (ShowConds_.Count != 0)
			{
				CommonFields.TempSGShowConds = new RepeatedField<SGShowCond>();
			}
			else
			{
				ShowConds_ = CommonFields.DefaultSGShowConds;
			}
		}
		else
		{
			ShowConds_.Add(_1.ShowConds_);
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.TotalTime != 0)
		{
			TotalTime = _1.TotalTime;
		}
		if (_1.WordSpeed != 0)
		{
			WordSpeed = _1.WordSpeed;
		}
		if (_1.Animation.Length != 0)
		{
			Animation = _1.Animation;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.WordStrKey.Length != 0)
		{
			WordStrKey = _1.WordStrKey;
		}
		if (_1.ShowCond1MsgStrKey.Length != 0)
		{
			ShowCond1MsgStrKey = _1.ShowCond1MsgStrKey;
		}
		if (_1.ShowCond2MsgStrKey.Length != 0)
		{
			ShowCond2MsgStrKey = _1.ShowCond2MsgStrKey;
		}
		if (_1.IntroductionStrKey.Length != 0)
		{
			IntroductionStrKey = _1.IntroductionStrKey;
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
			case 26u:
				if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
				{
					UnlockConds_ = CommonFields.TempSGUnLockConds;
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
					if (UnlockConds_.Count != 0)
					{
						CommonFields.TempSGUnLockConds = new RepeatedField<SGUnLockCond>();
					}
					else
					{
						UnlockConds_ = CommonFields.DefaultSGUnLockConds;
					}
				}
				else
				{
					UnlockConds_.AddEntriesFrom(_1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
				Sort = _1.ReadInt32();
				break;
			case 40u:
				FamePointsBase = _1.ReadInt32();
				break;
			case 50u:
				Voice = string.Intern(_1.ReadString());
				break;
			case 58u:
				if (ShowConds_ == CommonFields.DefaultSGShowConds)
				{
					ShowConds_ = CommonFields.TempSGShowConds;
					ShowConds_.AddEntriesFrom(_1, _repeated_ShowConds_codec);
					if (ShowConds_.Count != 0)
					{
						CommonFields.TempSGShowConds = new RepeatedField<SGShowCond>();
					}
					else
					{
						ShowConds_ = CommonFields.DefaultSGShowConds;
					}
				}
				else
				{
					ShowConds_.AddEntriesFrom(_1, _repeated_ShowConds_codec);
				}
				break;
			case 66u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 72u:
				TotalTime = _1.ReadInt32();
				break;
			case 80u:
				WordSpeed = _1.ReadInt32();
				break;
			case 90u:
				Animation = string.Intern(_1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				WordStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				ShowCond1MsgStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				ShowCond2MsgStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				IntroductionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
