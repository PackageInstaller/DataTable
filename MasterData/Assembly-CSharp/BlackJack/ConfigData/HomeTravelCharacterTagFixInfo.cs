using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class HomeTravelCharacterTagFixInfo : IMessage<HomeTravelCharacterTagFixInfo>, IMessage, IEquatable<HomeTravelCharacterTagFixInfo>, IDeepCloneable<HomeTravelCharacterTagFixInfo>
{
	private static readonly MessageParser<HomeTravelCharacterTagFixInfo> _parser = new MessageParser<HomeTravelCharacterTagFixInfo>(() => new HomeTravelCharacterTagFixInfo());

	private UnknownFieldSet _unknownFields;

	public const int TagFieldNumber = 1;

	private HomeTravelCharacterTagType Tag_;

	public const int FixValueFieldNumber = 2;

	private int FixValue_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeTravelCharacterTagFixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(119);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public HomeTravelCharacterTagType Tag
	{
		get
		{
			return Tag_;
		}
		set
		{
			Tag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FixValue
	{
		get
		{
			return FixValue_;
		}
		set
		{
			FixValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeTravelCharacterTagFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public HomeTravelCharacterTagFixInfo(HomeTravelCharacterTagFixInfo p1)
		: this()
	{
		Tag_ = p1.Tag_;
		FixValue_ = p1.FixValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeTravelCharacterTagFixInfo Clone()
	{
		return new HomeTravelCharacterTagFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeTravelCharacterTagFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeTravelCharacterTagFixInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Tag != p1.Tag)
		{
			return false;
		}
		if (FixValue != p1.FixValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Tag != HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
		{
			num ^= Tag.GetHashCode();
		}
		if (FixValue != 0)
		{
			num ^= FixValue.GetHashCode();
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
		if (Tag != HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Tag);
		}
		if (FixValue != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(FixValue);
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
		if (Tag != HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Tag);
		}
		if (FixValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FixValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeTravelCharacterTagFixInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Tag != HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
			{
				Tag = p1.Tag;
			}
			if (p1.FixValue != 0)
			{
				FixValue = p1.FixValue;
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
				Tag_ = (HomeTravelCharacterTagType)p1.ReadEnum();
				break;
			case 16u:
				FixValue = p1.ReadInt32();
				break;
			}
		}
	}
}
