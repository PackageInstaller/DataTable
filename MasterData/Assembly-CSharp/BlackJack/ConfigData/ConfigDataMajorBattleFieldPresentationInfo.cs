using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldPresentationInfo : IMessage<ConfigDataMajorBattleFieldPresentationInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldPresentationInfo>, IDeepCloneable<ConfigDataMajorBattleFieldPresentationInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldPresentationInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldPresentationInfo>(() => new ConfigDataMajorBattleFieldPresentationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PresentationTypeFieldNumber = 3;

	private int PresentationType_;

	public const int PlayModeFieldNumber = 4;

	private int PlayMode_;

	public const int P1FieldNumber = 5;

	private int P1_;

	public const int P2FieldNumber = 6;

	private int P2_;

	public const int SP1FieldNumber = 7;

	private string SP1_ = "";

	public const int VoiceFieldNumber = 8;

	private string Voice_ = "";

	public const int SortIdFieldNumber = 9;

	private int SortId_;

	public const int TextStrKeyFieldNumber = 10;

	private string TextStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldPresentationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldPresentationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PresentationType
	{
		get
		{
			return PresentationType_;
		}
		set
		{
			PresentationType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayMode
	{
		get
		{
			return PlayMode_;
		}
		set
		{
			PlayMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SP1
	{
		get
		{
			return SP1_;
		}
		set
		{
			SP1_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int SortId
	{
		get
		{
			return SortId_;
		}
		set
		{
			SortId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TextStrKey
	{
		get
		{
			return TextStrKey_;
		}
		set
		{
			TextStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Text => ConfigDataUtils._0024Shb(TextStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPresentationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPresentationInfo(ConfigDataMajorBattleFieldPresentationInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PresentationType_ = p1.PresentationType_;
		PlayMode_ = p1.PlayMode_;
		P1_ = p1.P1_;
		P2_ = p1.P2_;
		SP1_ = p1.SP1_;
		Voice_ = p1.Voice_;
		SortId_ = p1.SortId_;
		TextStrKey_ = p1.TextStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPresentationInfo Clone()
	{
		return new ConfigDataMajorBattleFieldPresentationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldPresentationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldPresentationInfo p1)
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
		if (PresentationType != p1.PresentationType)
		{
			return false;
		}
		if (PlayMode != p1.PlayMode)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (P2 != p1.P2)
		{
			return false;
		}
		if (SP1 != p1.SP1)
		{
			return false;
		}
		if (Voice != p1.Voice)
		{
			return false;
		}
		if (SortId != p1.SortId)
		{
			return false;
		}
		if (TextStrKey != p1.TextStrKey)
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
		if (PresentationType != 0)
		{
			num ^= PresentationType.GetHashCode();
		}
		if (PlayMode != 0)
		{
			num ^= PlayMode.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (SP1.Length != 0)
		{
			num ^= SP1.GetHashCode();
		}
		if (Voice.Length != 0)
		{
			num ^= Voice.GetHashCode();
		}
		if (SortId != 0)
		{
			num ^= SortId.GetHashCode();
		}
		if (TextStrKey.Length != 0)
		{
			num ^= TextStrKey.GetHashCode();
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
		if (PresentationType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PresentationType);
		}
		if (PlayMode != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PlayMode);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(P2);
		}
		if (SP1.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(SP1);
		}
		if (Voice.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(Voice);
		}
		if (SortId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SortId);
		}
		if (TextStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(TextStrKey);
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
		if (PresentationType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PresentationType);
		}
		if (PlayMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayMode);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (SP1.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SP1);
		}
		if (Voice.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Voice);
		}
		if (SortId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortId);
		}
		if (TextStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TextStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldPresentationInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.PresentationType != 0)
			{
				PresentationType = p1.PresentationType;
			}
			if (p1.PlayMode != 0)
			{
				PlayMode = p1.PlayMode;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
			}
			if (p1.P2 != 0)
			{
				P2 = p1.P2;
			}
			if (p1.SP1.Length != 0)
			{
				SP1 = p1.SP1;
			}
			if (p1.Voice.Length != 0)
			{
				Voice = p1.Voice;
			}
			if (p1.SortId != 0)
			{
				SortId = p1.SortId;
			}
			if (p1.TextStrKey.Length != 0)
			{
				TextStrKey = p1.TextStrKey;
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
			case 24u:
				PresentationType = p1.ReadInt32();
				break;
			case 32u:
				PlayMode = p1.ReadInt32();
				break;
			case 40u:
				P1 = p1.ReadInt32();
				break;
			case 48u:
				P2 = p1.ReadInt32();
				break;
			case 58u:
				SP1 = string.Intern(p1.ReadString());
				break;
			case 66u:
				Voice = string.Intern(p1.ReadString());
				break;
			case 72u:
				SortId = p1.ReadInt32();
				break;
			case 82u:
				TextStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
