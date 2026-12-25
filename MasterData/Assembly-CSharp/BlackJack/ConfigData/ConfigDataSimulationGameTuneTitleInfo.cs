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

	public const int WorldVoiceIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_WorldVoiceIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> WorldVoiceIds_ = CommonFields.DefaultInts;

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

	public const int ShowCond1MsgStrKeyFieldNumber = 13;

	private string ShowCond1MsgStrKey_ = "";

	public const int ShowCond2MsgStrKeyFieldNumber = 14;

	private string ShowCond2MsgStrKey_ = "";

	public const int IntroductionStrKeyFieldNumber = 15;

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
	public RepeatedField<int> WorldVoiceIds => WorldVoiceIds_;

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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string ShowCond1Msg => ConfigDataUtils._0024Shb(ShowCond1MsgStrKey);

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

	public string ShowCond2Msg => ConfigDataUtils._0024Shb(ShowCond2MsgStrKey);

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

	public string Introduction => ConfigDataUtils._0024Shb(IntroductionStrKey);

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
	public ConfigDataSimulationGameTuneTitleInfo(ConfigDataSimulationGameTuneTitleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockConds_ = p1.UnlockConds_.Clone();
		Sort_ = p1.Sort_;
		FamePointsBase_ = p1.FamePointsBase_;
		WorldVoiceIds_ = p1.WorldVoiceIds_.Clone();
		ShowConds_ = p1.ShowConds_.Clone();
		Icon_ = p1.Icon_;
		TotalTime_ = p1.TotalTime_;
		WordSpeed_ = p1.WordSpeed_;
		Animation_ = p1.Animation_;
		NameStrKey_ = p1.NameStrKey_;
		ShowCond1MsgStrKey_ = p1.ShowCond1MsgStrKey_;
		ShowCond2MsgStrKey_ = p1.ShowCond2MsgStrKey_;
		IntroductionStrKey_ = p1.IntroductionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSimulationGameTuneTitleInfo Clone()
	{
		return new ConfigDataSimulationGameTuneTitleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSimulationGameTuneTitleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSimulationGameTuneTitleInfo p1)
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
		if (!UnlockConds_.Equals(p1.UnlockConds_))
		{
			return false;
		}
		if (Sort != p1.Sort)
		{
			return false;
		}
		if (FamePointsBase != p1.FamePointsBase)
		{
			return false;
		}
		if (!WorldVoiceIds_.Equals(p1.WorldVoiceIds_))
		{
			return false;
		}
		if (!ShowConds_.Equals(p1.ShowConds_))
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (TotalTime != p1.TotalTime)
		{
			return false;
		}
		if (WordSpeed != p1.WordSpeed)
		{
			return false;
		}
		if (Animation != p1.Animation)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ShowCond1MsgStrKey != p1.ShowCond1MsgStrKey)
		{
			return false;
		}
		if (ShowCond2MsgStrKey != p1.ShowCond2MsgStrKey)
		{
			return false;
		}
		if (IntroductionStrKey != p1.IntroductionStrKey)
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
		num ^= UnlockConds_.GetHashCode();
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (FamePointsBase != 0)
		{
			num ^= FamePointsBase.GetHashCode();
		}
		num ^= WorldVoiceIds_.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		UnlockConds_.WriteTo(p1, _repeated_UnlockConds_codec);
		if (Sort != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Sort);
		}
		if (FamePointsBase != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FamePointsBase);
		}
		WorldVoiceIds_.WriteTo(p1, _repeated_WorldVoiceIds_codec);
		ShowConds_.WriteTo(p1, _repeated_ShowConds_codec);
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Icon);
		}
		if (TotalTime != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TotalTime);
		}
		if (WordSpeed != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(WordSpeed);
		}
		if (Animation.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(Animation);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(NameStrKey);
		}
		if (ShowCond1MsgStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(ShowCond1MsgStrKey);
		}
		if (ShowCond2MsgStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(ShowCond2MsgStrKey);
		}
		if (IntroductionStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(IntroductionStrKey);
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
		num += UnlockConds_.CalculateSize(_repeated_UnlockConds_codec);
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (FamePointsBase != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FamePointsBase);
		}
		num += WorldVoiceIds_.CalculateSize(_repeated_WorldVoiceIds_codec);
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
			num += 1 + CodedOutputStream.ComputeStringSize(IntroductionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSimulationGameTuneTitleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
		{
			UnlockConds_ = CommonFields.TempSGUnLockConds;
			UnlockConds_.Add(p1.UnlockConds_);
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
			UnlockConds_.Add(p1.UnlockConds_);
		}
		if (p1.Sort != 0)
		{
			Sort = p1.Sort;
		}
		if (p1.FamePointsBase != 0)
		{
			FamePointsBase = p1.FamePointsBase;
		}
		if (WorldVoiceIds_ == CommonFields.DefaultInts)
		{
			WorldVoiceIds_ = CommonFields.TempInts;
			WorldVoiceIds_.Add(p1.WorldVoiceIds_);
			if (WorldVoiceIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WorldVoiceIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WorldVoiceIds_.Add(p1.WorldVoiceIds_);
		}
		if (ShowConds_ == CommonFields.DefaultSGShowConds)
		{
			ShowConds_ = CommonFields.TempSGShowConds;
			ShowConds_.Add(p1.ShowConds_);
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
			ShowConds_.Add(p1.ShowConds_);
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.TotalTime != 0)
		{
			TotalTime = p1.TotalTime;
		}
		if (p1.WordSpeed != 0)
		{
			WordSpeed = p1.WordSpeed;
		}
		if (p1.Animation.Length != 0)
		{
			Animation = p1.Animation;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.ShowCond1MsgStrKey.Length != 0)
		{
			ShowCond1MsgStrKey = p1.ShowCond1MsgStrKey;
		}
		if (p1.ShowCond2MsgStrKey.Length != 0)
		{
			ShowCond2MsgStrKey = p1.ShowCond2MsgStrKey;
		}
		if (p1.IntroductionStrKey.Length != 0)
		{
			IntroductionStrKey = p1.IntroductionStrKey;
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
				if (UnlockConds_ == CommonFields.DefaultSGUnLockConds)
				{
					UnlockConds_ = CommonFields.TempSGUnLockConds;
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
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
					UnlockConds_.AddEntriesFrom(p1, _repeated_UnlockConds_codec);
				}
				break;
			case 32u:
				Sort = p1.ReadInt32();
				break;
			case 40u:
				FamePointsBase = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (WorldVoiceIds_ == CommonFields.DefaultInts)
				{
					WorldVoiceIds_ = CommonFields.TempInts;
					WorldVoiceIds_.AddEntriesFrom(p1, _repeated_WorldVoiceIds_codec);
					if (WorldVoiceIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WorldVoiceIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WorldVoiceIds_.AddEntriesFrom(p1, _repeated_WorldVoiceIds_codec);
				}
				break;
			case 58u:
				if (ShowConds_ == CommonFields.DefaultSGShowConds)
				{
					ShowConds_ = CommonFields.TempSGShowConds;
					ShowConds_.AddEntriesFrom(p1, _repeated_ShowConds_codec);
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
					ShowConds_.AddEntriesFrom(p1, _repeated_ShowConds_codec);
				}
				break;
			case 66u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 72u:
				TotalTime = p1.ReadInt32();
				break;
			case 80u:
				WordSpeed = p1.ReadInt32();
				break;
			case 90u:
				Animation = string.Intern(p1.ReadString());
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 106u:
				ShowCond1MsgStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				ShowCond2MsgStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				IntroductionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
