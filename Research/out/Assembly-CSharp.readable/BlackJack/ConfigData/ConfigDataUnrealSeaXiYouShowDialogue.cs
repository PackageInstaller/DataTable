using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaXiYouShowDialogue : IMessage<ConfigDataUnrealSeaXiYouShowDialogue>, IMessage, IEquatable<ConfigDataUnrealSeaXiYouShowDialogue>, IDeepCloneable<ConfigDataUnrealSeaXiYouShowDialogue>
{
	private static readonly MessageParser<ConfigDataUnrealSeaXiYouShowDialogue> _parser = new MessageParser<ConfigDataUnrealSeaXiYouShowDialogue>(() => new ConfigDataUnrealSeaXiYouShowDialogue());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SpeechAudioFieldNumber = 3;

	private string SpeechAudio_ = "";

	public const int TitleStrKeyFieldNumber = 4;

	private string TitleStrKey_ = "";

	public const int ContentStrKeyFieldNumber = 5;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaXiYouShowDialogue> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaXiYouShowDialogueReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string SpeechAudio
	{
		get
		{
			return SpeechAudio_;
		}
		set
		{
			SpeechAudio_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024Shb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShowDialogue()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShowDialogue(ConfigDataUnrealSeaXiYouShowDialogue p1)
		: this()
	{
		ID_ = p1.ID_;
		SpeechAudio_ = p1.SpeechAudio_;
		TitleStrKey_ = p1.TitleStrKey_;
		ContentStrKey_ = p1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaXiYouShowDialogue Clone()
	{
		return new ConfigDataUnrealSeaXiYouShowDialogue(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaXiYouShowDialogue);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaXiYouShowDialogue p1)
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
		if (SpeechAudio != p1.SpeechAudio)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != p1.ContentStrKey)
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
		if (SpeechAudio.Length != 0)
		{
			num ^= SpeechAudio.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (SpeechAudio.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(SpeechAudio);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ContentStrKey);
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
		if (SpeechAudio.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SpeechAudio);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaXiYouShowDialogue p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.SpeechAudio.Length != 0)
			{
				SpeechAudio = p1.SpeechAudio;
			}
			if (p1.TitleStrKey.Length != 0)
			{
				TitleStrKey = p1.TitleStrKey;
			}
			if (p1.ContentStrKey.Length != 0)
			{
				ContentStrKey = p1.ContentStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				SpeechAudio = string.Intern(p1.ReadString());
				break;
			case 34u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				ContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
