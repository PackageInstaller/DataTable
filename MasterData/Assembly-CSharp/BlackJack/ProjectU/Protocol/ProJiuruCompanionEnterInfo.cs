using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProJiuruCompanionEnterInfo : IMessage<ProJiuruCompanionEnterInfo>, IMessage, IEquatable<ProJiuruCompanionEnterInfo>, IDeepCloneable<ProJiuruCompanionEnterInfo>
{
	private static readonly MessageParser<ProJiuruCompanionEnterInfo> _parser = new MessageParser<ProJiuruCompanionEnterInfo>(() => new ProJiuruCompanionEnterInfo());

	private UnknownFieldSet _unknownFields;

	public const int EnterTypeFieldNumber = 1;

	private int EnterType_;

	public const int GradeFieldNumber = 2;

	private int Grade_;

	public const int DifficultyLevelFieldNumber = 3;

	private int DifficultyLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ProJiuruCompanionEnterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(79);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EnterType
	{
		get
		{
			return EnterType_;
		}
		set
		{
			EnterType_ = value;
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
	public int DifficultyLevel
	{
		get
		{
			return DifficultyLevel_;
		}
		set
		{
			DifficultyLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProJiuruCompanionEnterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProJiuruCompanionEnterInfo(ProJiuruCompanionEnterInfo p1)
		: this()
	{
		EnterType_ = p1.EnterType_;
		Grade_ = p1.Grade_;
		DifficultyLevel_ = p1.DifficultyLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJiuruCompanionEnterInfo Clone()
	{
		return new ProJiuruCompanionEnterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProJiuruCompanionEnterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJiuruCompanionEnterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EnterType != p1.EnterType)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (DifficultyLevel != p1.DifficultyLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EnterType != 0)
		{
			num ^= EnterType.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		if (DifficultyLevel != 0)
		{
			num ^= DifficultyLevel.GetHashCode();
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
		if (EnterType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EnterType);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Grade);
		}
		if (DifficultyLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DifficultyLevel);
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
		if (EnterType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnterType);
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		if (DifficultyLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProJiuruCompanionEnterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EnterType != 0)
			{
				EnterType = p1.EnterType;
			}
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			if (p1.DifficultyLevel != 0)
			{
				DifficultyLevel = p1.DifficultyLevel;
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
				EnterType = p1.ReadInt32();
				break;
			case 16u:
				Grade = p1.ReadInt32();
				break;
			case 24u:
				DifficultyLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
