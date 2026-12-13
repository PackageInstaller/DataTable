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
	public ProRiftSectionLevelInfo(ProRiftSectionLevelInfo _1)
		: this()
	{
		SeciontId_ = _1.SeciontId_;
		Grade_ = _1.Grade_;
		ChallengeNums_ = _1.ChallengeNums_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRiftSectionLevelInfo Clone()
	{
		return new ProRiftSectionLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRiftSectionLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRiftSectionLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SeciontId != _1.SeciontId)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (ChallengeNums != _1.ChallengeNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SeciontId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SeciontId);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Grade);
		}
		if (ChallengeNums != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ChallengeNums);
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
	public void MergeFrom(ProRiftSectionLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SeciontId != 0)
			{
				SeciontId = _1.SeciontId;
			}
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			if (_1.ChallengeNums != 0)
			{
				ChallengeNums = _1.ChallengeNums;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				SeciontId = _1.ReadInt32();
				break;
			case 16u:
				Grade = _1.ReadInt32();
				break;
			case 24u:
				ChallengeNums = _1.ReadInt32();
				break;
			}
		}
	}
}
