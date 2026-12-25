using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterPerformanceInfo : IMessage<ConfigDataCharacterPerformanceInfo>, IMessage, IEquatable<ConfigDataCharacterPerformanceInfo>, IDeepCloneable<ConfigDataCharacterPerformanceInfo>
{
	private static readonly MessageParser<ConfigDataCharacterPerformanceInfo> _parser = new MessageParser<ConfigDataCharacterPerformanceInfo>(() => new ConfigDataCharacterPerformanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockValueFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockValue_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockValue_ = CommonFields.DefaultConditionInfos;

	public const int AnimationFieldNumber = 4;

	private string Animation_ = "";

	public const int VoiceFieldNumber = 5;

	private string Voice_ = "";

	public const int NameStrKeyFieldNumber = 6;

	private string NameStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 7;

	private string UnlockDescStrKey_ = "";

	public const int WordStrKeyFieldNumber = 8;

	private string WordStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterPerformanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterPerformanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockValue => UnlockValue_;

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
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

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

	public string Word => ConfigDataUtils._0024Shb(WordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterPerformanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPerformanceInfo(ConfigDataCharacterPerformanceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockValue_ = p1.UnlockValue_.Clone();
		Animation_ = p1.Animation_;
		Voice_ = p1.Voice_;
		NameStrKey_ = p1.NameStrKey_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		WordStrKey_ = p1.WordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPerformanceInfo Clone()
	{
		return new ConfigDataCharacterPerformanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterPerformanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterPerformanceInfo p1)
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
		if (!UnlockValue_.Equals(p1.UnlockValue_))
		{
			return false;
		}
		if (Animation != p1.Animation)
		{
			return false;
		}
		if (Voice != p1.Voice)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
		{
			return false;
		}
		if (WordStrKey != p1.WordStrKey)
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
		num ^= UnlockValue_.GetHashCode();
		if (Animation.Length != 0)
		{
			num ^= Animation.GetHashCode();
		}
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
		}
		if (WordStrKey.Length != 0)
		{
			num ^= WordStrKey.GetHashCode();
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
		UnlockValue_.WriteTo(p1, _repeated_UnlockValue_codec);
		if (Animation.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Animation);
		}
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Voice);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(NameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(UnlockDescStrKey);
		}
		if (WordStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(WordStrKey);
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
		num += UnlockValue_.CalculateSize(_repeated_UnlockValue_codec);
		if (Animation.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Animation);
		}
		if (Voice.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Voice);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (WordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterPerformanceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockValue_ == CommonFields.DefaultConditionInfos)
		{
			UnlockValue_ = CommonFields.TempConditionInfos;
			UnlockValue_.Add(p1.UnlockValue_);
			if (UnlockValue_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockValue_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockValue_.Add(p1.UnlockValue_);
		}
		if (p1.Animation.Length != 0)
		{
			Animation = p1.Animation;
		}
		if (p1.Voice.Length != 0)
		{
			Voice = p1.Voice;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = p1.UnlockDescStrKey;
		}
		if (p1.WordStrKey.Length != 0)
		{
			WordStrKey = p1.WordStrKey;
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
				if (UnlockValue_ == CommonFields.DefaultConditionInfos)
				{
					UnlockValue_ = CommonFields.TempConditionInfos;
					UnlockValue_.AddEntriesFrom(p1, _repeated_UnlockValue_codec);
					if (UnlockValue_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockValue_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockValue_.AddEntriesFrom(p1, _repeated_UnlockValue_codec);
				}
				break;
			case 34u:
				Animation = string.Intern(p1.ReadString());
				break;
			case 42u:
				Voice = string.Intern(p1.ReadString());
				break;
			case 50u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				WordStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
