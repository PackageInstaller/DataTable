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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string UnlockDesc => ConfigDataUtils._0024kGb(UnlockDescStrKey);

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

	public string Word => ConfigDataUtils._0024kGb(WordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCharacterPerformanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPerformanceInfo(ConfigDataCharacterPerformanceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockValue_ = _1.UnlockValue_.Clone();
		Animation_ = _1.Animation_;
		Voice_ = _1.Voice_;
		NameStrKey_ = _1.NameStrKey_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		WordStrKey_ = _1.WordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPerformanceInfo Clone()
	{
		return new ConfigDataCharacterPerformanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterPerformanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterPerformanceInfo _1)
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
		if (!UnlockValue_.Equals(_1.UnlockValue_))
		{
			return false;
		}
		if (Animation != _1.Animation)
		{
			return false;
		}
		if (Voice != _1.Voice)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
		{
			return false;
		}
		if (WordStrKey != _1.WordStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		UnlockValue_.WriteTo(_1, _repeated_UnlockValue_codec);
		if (Animation.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Animation);
		}
		if (Voice.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Voice);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(NameStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(UnlockDescStrKey);
		}
		if (WordStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(WordStrKey);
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
	public void MergeFrom(ConfigDataCharacterPerformanceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (UnlockValue_ == CommonFields.DefaultConditionInfos)
		{
			UnlockValue_ = CommonFields.TempConditionInfos;
			UnlockValue_.Add(_1.UnlockValue_);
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
			UnlockValue_.Add(_1.UnlockValue_);
		}
		if (_1.Animation.Length != 0)
		{
			Animation = _1.Animation;
		}
		if (_1.Voice.Length != 0)
		{
			Voice = _1.Voice;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnlockDescStrKey.Length != 0)
		{
			UnlockDescStrKey = _1.UnlockDescStrKey;
		}
		if (_1.WordStrKey.Length != 0)
		{
			WordStrKey = _1.WordStrKey;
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
				if (UnlockValue_ == CommonFields.DefaultConditionInfos)
				{
					UnlockValue_ = CommonFields.TempConditionInfos;
					UnlockValue_.AddEntriesFrom(_1, _repeated_UnlockValue_codec);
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
					UnlockValue_.AddEntriesFrom(_1, _repeated_UnlockValue_codec);
				}
				break;
			case 34u:
				Animation = string.Intern(_1.ReadString());
				break;
			case 42u:
				Voice = string.Intern(_1.ReadString());
				break;
			case 50u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				WordStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
