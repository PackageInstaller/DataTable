using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBanPickSimpleCharInfo : IMessage<ProBanPickSimpleCharInfo>, IMessage, IEquatable<ProBanPickSimpleCharInfo>, IDeepCloneable<ProBanPickSimpleCharInfo>
{
	private static readonly MessageParser<ProBanPickSimpleCharInfo> _parser = new MessageParser<ProBanPickSimpleCharInfo>(() => new ProBanPickSimpleCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharTypeFieldNumber = 1;

	private int CharType_;

	public const int CharIdFieldNumber = 2;

	private int CharId_;

	public const int StarFieldNumber = 3;

	private int Star_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	public const int CurrentSkinFieldNumber = 5;

	private int CurrentSkin_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBanPickSimpleCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharType
	{
		get
		{
			return CharType_;
		}
		set
		{
			CharType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrentSkin
	{
		get
		{
			return CurrentSkin_;
		}
		set
		{
			CurrentSkin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBanPickSimpleCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBanPickSimpleCharInfo(ProBanPickSimpleCharInfo p1)
		: this()
	{
		CharType_ = p1.CharType_;
		CharId_ = p1.CharId_;
		Star_ = p1.Star_;
		Level_ = p1.Level_;
		CurrentSkin_ = p1.CurrentSkin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBanPickSimpleCharInfo Clone()
	{
		return new ProBanPickSimpleCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBanPickSimpleCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBanPickSimpleCharInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharType != p1.CharType)
		{
			return false;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (CurrentSkin != p1.CurrentSkin)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharType != 0)
		{
			num ^= CharType.GetHashCode();
		}
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (CurrentSkin != 0)
		{
			num ^= CurrentSkin.GetHashCode();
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
		if (CharType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharType);
		}
		if (CharId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharId);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Star);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
		}
		if (CurrentSkin != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CurrentSkin);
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
		if (CharType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharType);
		}
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (CurrentSkin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentSkin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBanPickSimpleCharInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharType != 0)
			{
				CharType = p1.CharType;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.CurrentSkin != 0)
			{
				CurrentSkin = p1.CurrentSkin;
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
			case 8u:
				CharType = p1.ReadInt32();
				break;
			case 16u:
				CharId = p1.ReadInt32();
				break;
			case 24u:
				Star = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			case 40u:
				CurrentSkin = p1.ReadInt32();
				break;
			}
		}
	}
}
