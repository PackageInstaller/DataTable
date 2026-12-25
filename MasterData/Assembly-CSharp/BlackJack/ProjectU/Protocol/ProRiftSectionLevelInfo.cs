using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRiftSectionLevelInfo : IMessage<ProRiftSectionLevelInfo>, IMessage, IEquatable<ProRiftSectionLevelInfo>, IDeepCloneable<ProRiftSectionLevelInfo>
{
	private static readonly MessageParser<ProRiftSectionLevelInfo> _parser = new MessageParser<ProRiftSectionLevelInfo>(() => new ProRiftSectionLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeciontIdFieldNumber = 1;

	private int SeciontId_;

	public const int GradeFieldNumber = 2;

	private int Grade_;

	public const int ChallengeNumsFieldNumber = 3;

	private int ChallengeNums_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRiftSectionLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeciontId
	{
		get
		{
			return SeciontId_;
		}
		set
		{
			SeciontId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChallengeNums
	{
		get
		{
			return ChallengeNums_;
		}
		set
		{
			ChallengeNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRiftSectionLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRiftSectionLevelInfo(ProRiftSectionLevelInfo p1)
		: this()
	{
		SeciontId_ = p1.SeciontId_;
		Grade_ = p1.Grade_;
		ChallengeNums_ = p1.ChallengeNums_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRiftSectionLevelInfo Clone()
	{
		return new ProRiftSectionLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRiftSectionLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRiftSectionLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SeciontId != p1.SeciontId)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (ChallengeNums != p1.ChallengeNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeciontId != 0)
		{
			num ^= SeciontId.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (ChallengeNums != 0)
		{
			num ^= ChallengeNums.GetHashCode();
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
		if (SeciontId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SeciontId);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Grade);
		}
		if (ChallengeNums != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChallengeNums);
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
		if (SeciontId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeciontId);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (ChallengeNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRiftSectionLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SeciontId != 0)
			{
				SeciontId = p1.SeciontId;
			}
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.ChallengeNums != 0)
			{
				ChallengeNums = p1.ChallengeNums;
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
				SeciontId = p1.ReadInt32();
				break;
			case 16u:
				Grade = p1.ReadInt32();
				break;
			case 24u:
				ChallengeNums = p1.ReadInt32();
				break;
			}
		}
	}
}
