using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharacterEquipInstanceInfo : IMessage<ProCharacterEquipInstanceInfo>, IMessage, IEquatable<ProCharacterEquipInstanceInfo>, IDeepCloneable<ProCharacterEquipInstanceInfo>
{
	private static readonly MessageParser<ProCharacterEquipInstanceInfo> _parser = new MessageParser<ProCharacterEquipInstanceInfo>(() => new ProCharacterEquipInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int EquipTypeFieldNumber = 2;

	private int EquipType_;

	public const int SectionFieldNumber = 3;

	private int Section_;

	public const int ScrollInfoFieldNumber = 4;

	private ProBagItemInfo ScrollInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharacterEquipInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(40);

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
	public ProBagItemInfo ScrollInfo
	{
		get
		{
			return ScrollInfo_;
		}
		set
		{
			ScrollInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharacterEquipInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCharacterEquipInstanceInfo(ProCharacterEquipInstanceInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		EquipType_ = _1.EquipType_;
		Section_ = _1.Section_;
		ScrollInfo_ = ((_1.ScrollInfo_ != null) ? _1.ScrollInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharacterEquipInstanceInfo Clone()
	{
		return new ProCharacterEquipInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharacterEquipInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharacterEquipInstanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (EquipType != _1.EquipType)
		{
			return false;
		}
		if (Section != _1.Section)
		{
			return false;
		}
		if (!object.Equals(ScrollInfo, _1.ScrollInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (ScrollInfo_ != null)
		{
			num ^= ScrollInfo.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (EquipType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EquipType);
		}
		if (Section != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Section);
		}
		if (ScrollInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ScrollInfo);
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
		if (ScrollInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ScrollInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharacterEquipInstanceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CharId != 0)
		{
			CharId = _1.CharId;
		}
		if (_1.EquipType != 0)
		{
			EquipType = _1.EquipType;
		}
		if (_1.Section != 0)
		{
			Section = _1.Section;
		}
		if (_1.ScrollInfo_ != null)
		{
			if (ScrollInfo_ == null)
			{
				ScrollInfo_ = new ProBagItemInfo();
			}
			ScrollInfo.MergeFrom(_1.ScrollInfo);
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
			case 8u:
				CharId = _1.ReadInt32();
				break;
			case 16u:
				EquipType = _1.ReadInt32();
				break;
			case 24u:
				Section = _1.ReadInt32();
				break;
			case 34u:
				if (ScrollInfo_ == null)
				{
					ScrollInfo_ = new ProBagItemInfo();
				}
				_1.ReadMessage(ScrollInfo_);
				break;
			}
		}
	}
}
