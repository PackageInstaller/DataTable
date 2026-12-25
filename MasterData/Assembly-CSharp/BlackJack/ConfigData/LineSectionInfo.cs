using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LineSectionInfo : IMessage<LineSectionInfo>, IMessage, IEquatable<LineSectionInfo>, IDeepCloneable<LineSectionInfo>
{
	private static readonly MessageParser<LineSectionInfo> _parser = new MessageParser<LineSectionInfo>(() => new LineSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int SectionTypeFieldNumber = 1;

	private UnrealSeaLineSectionType SectionType_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	[DebuggerNonUserCode]
	public static MessageParser<LineSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(140);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UnrealSeaLineSectionType SectionType
	{
		get
		{
			return SectionType_;
		}
		set
		{
			SectionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LineSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public LineSectionInfo(LineSectionInfo p1)
		: this()
	{
		SectionType_ = p1.SectionType_;
		SectionId_ = p1.SectionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LineSectionInfo Clone()
	{
		return new LineSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LineSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LineSectionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SectionType != p1.SectionType)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SectionType != UnrealSeaLineSectionType.UnrealSeaLineSectionType_Unknow)
		{
			num ^= SectionType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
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
		if (SectionType != UnrealSeaLineSectionType.UnrealSeaLineSectionType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)SectionType);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SectionId);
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
		if (SectionType != UnrealSeaLineSectionType.UnrealSeaLineSectionType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SectionType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LineSectionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SectionType != UnrealSeaLineSectionType.UnrealSeaLineSectionType_Unknow)
			{
				SectionType = p1.SectionType;
			}
			if (p1.SectionId != 0)
			{
				SectionId = p1.SectionId;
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
				SectionType_ = (UnrealSeaLineSectionType)p1.ReadEnum();
				break;
			case 16u:
				SectionId = p1.ReadInt32();
				break;
			}
		}
	}
}
