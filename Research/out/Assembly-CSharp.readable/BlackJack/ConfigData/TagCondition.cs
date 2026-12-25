using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class TagCondition : IMessage<TagCondition>, IMessage, IEquatable<TagCondition>, IDeepCloneable<TagCondition>
{
	private static readonly MessageParser<TagCondition> _parser = new MessageParser<TagCondition>(() => new TagCondition());

	private UnknownFieldSet _unknownFields;

	public const int CondTypeFieldNumber = 1;

	private PVPLobbyRoomTagRulesType CondType_;

	public const int CondValueFieldNumber = 2;

	private int CondValue_;

	[DebuggerNonUserCode]
	public static MessageParser<TagCondition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(215);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public PVPLobbyRoomTagRulesType CondType
	{
		get
		{
			return CondType_;
		}
		set
		{
			CondType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondValue
	{
		get
		{
			return CondValue_;
		}
		set
		{
			CondValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TagCondition()
	{
	}

	[DebuggerNonUserCode]
	public TagCondition(TagCondition p1)
		: this()
	{
		CondType_ = p1.CondType_;
		CondValue_ = p1.CondValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TagCondition Clone()
	{
		return new TagCondition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TagCondition);
	}

	[DebuggerNonUserCode]
	public bool Equals(TagCondition p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CondType != p1.CondType)
		{
			return false;
		}
		if (CondValue != p1.CondValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CondType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
		{
			num ^= CondType.GetHashCode();
		}
		if (CondValue != 0)
		{
			num ^= CondValue.GetHashCode();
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
		if (CondType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)CondType);
		}
		if (CondValue != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CondValue);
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
		if (CondType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CondType);
		}
		if (CondValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TagCondition p1)
	{
		if (p1 != null)
		{
			if (p1.CondType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
			{
				CondType = p1.CondType;
			}
			if (p1.CondValue != 0)
			{
				CondValue = p1.CondValue;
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
				CondType_ = (PVPLobbyRoomTagRulesType)p1.ReadEnum();
				break;
			case 16u:
				CondValue = p1.ReadInt32();
				break;
			}
		}
	}
}
