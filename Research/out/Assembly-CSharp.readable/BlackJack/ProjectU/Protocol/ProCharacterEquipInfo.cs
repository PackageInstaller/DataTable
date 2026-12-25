using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterEquipInfo : IMessage<ProCharacterEquipInfo>, IMessage, IEquatable<ProCharacterEquipInfo>, IDeepCloneable<ProCharacterEquipInfo>
{
	private static readonly MessageParser<ProCharacterEquipInfo> _parser = new MessageParser<ProCharacterEquipInfo>(() => new ProCharacterEquipInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int EquipTypeFieldNumber = 2;

	private int EquipType_;

	public const int SectionFieldNumber = 3;

	private int Section_;

	public const int ScrollInstanceIdFieldNumber = 4;

	private long ScrollInstanceId_;

	public const int ScrollIdFieldNumber = 5;

	private int ScrollId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterEquipInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(79);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int EquipType
	{
		get
		{
			return EquipType_;
		}
		set
		{
			EquipType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Section
	{
		get
		{
			return Section_;
		}
		set
		{
			Section_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ScrollInstanceId
	{
		get
		{
			return ScrollInstanceId_;
		}
		set
		{
			ScrollInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ScrollId
	{
		get
		{
			return ScrollId_;
		}
		set
		{
			ScrollId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterEquipInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterEquipInfo(ProCharacterEquipInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		EquipType_ = p1.EquipType_;
		Section_ = p1.Section_;
		ScrollInstanceId_ = p1.ScrollInstanceId_;
		ScrollId_ = p1.ScrollId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterEquipInfo Clone()
	{
		return new ProCharacterEquipInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharacterEquipInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterEquipInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (EquipType != p1.EquipType)
		{
			return false;
		}
		if (Section != p1.Section)
		{
			return false;
		}
		if (ScrollInstanceId != p1.ScrollInstanceId)
		{
			return false;
		}
		if (ScrollId != p1.ScrollId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (EquipType != 0)
		{
			num ^= EquipType.GetHashCode();
		}
		if (Section != 0)
		{
			num ^= Section.GetHashCode();
		}
		if (ScrollInstanceId != 0L)
		{
			num ^= ScrollInstanceId.GetHashCode();
		}
		if (ScrollId != 0)
		{
			num ^= ScrollId.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (EquipType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EquipType);
		}
		if (Section != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Section);
		}
		if (ScrollInstanceId != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(ScrollInstanceId);
		}
		if (ScrollId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ScrollId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (EquipType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipType);
		}
		if (Section != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Section);
		}
		if (ScrollInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ScrollInstanceId);
		}
		if (ScrollId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScrollId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterEquipInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.EquipType != 0)
			{
				EquipType = p1.EquipType;
			}
			if (p1.Section != 0)
			{
				Section = p1.Section;
			}
			if (p1.ScrollInstanceId != 0L)
			{
				ScrollInstanceId = p1.ScrollInstanceId;
			}
			if (p1.ScrollId != 0)
			{
				ScrollId = p1.ScrollId;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				EquipType = p1.ReadInt32();
				break;
			case 24u:
				Section = p1.ReadInt32();
				break;
			case 32u:
				ScrollInstanceId = p1.ReadInt64();
				break;
			case 40u:
				ScrollId = p1.ReadInt32();
				break;
			}
		}
	}
}
