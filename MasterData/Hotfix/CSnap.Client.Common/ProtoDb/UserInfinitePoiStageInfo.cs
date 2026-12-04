using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserInfinitePoiStageInfo : IMessage<UserInfinitePoiStageInfo>, IMessage, IEquatable<UserInfinitePoiStageInfo>, IDeepCloneable<UserInfinitePoiStageInfo>
{
	private static readonly MessageParser<UserInfinitePoiStageInfo> _parser = new MessageParser<UserInfinitePoiStageInfo>(() => new UserInfinitePoiStageInfo());

	private UnknownFieldSet _unknownFields;

	public const int StageIdFieldNumber = 1;

	private int stageId_;

	public const int PassFieldNumber = 2;

	private bool pass_;

	public const int LastGradeFieldNumber = 3;

	private int lastGrade_;

	public const int LastPassTimeFieldNumber = 4;

	private int lastPassTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserInfinitePoiStageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StageId
	{
		get
		{
			return stageId_;
		}
		set
		{
			stageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Pass
	{
		get
		{
			return pass_;
		}
		set
		{
			pass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastGrade
	{
		get
		{
			return lastGrade_;
		}
		set
		{
			lastGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastPassTime
	{
		get
		{
			return lastPassTime_;
		}
		set
		{
			lastPassTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiStageInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiStageInfo(UserInfinitePoiStageInfo other)
		: this()
	{
		stageId_ = other.stageId_;
		pass_ = other.pass_;
		lastGrade_ = other.lastGrade_;
		lastPassTime_ = other.lastPassTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiStageInfo Clone()
	{
		return new UserInfinitePoiStageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserInfinitePoiStageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserInfinitePoiStageInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StageId != other.StageId)
		{
			return false;
		}
		if (Pass != other.Pass)
		{
			return false;
		}
		if (LastGrade != other.LastGrade)
		{
			return false;
		}
		if (LastPassTime != other.LastPassTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StageId != 0)
		{
			num ^= StageId.GetHashCode();
		}
		if (Pass)
		{
			num ^= Pass.GetHashCode();
		}
		if (LastGrade != 0)
		{
			num ^= LastGrade.GetHashCode();
		}
		if (LastPassTime != 0)
		{
			num ^= LastPassTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (StageId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(StageId);
		}
		if (Pass)
		{
			output.WriteRawTag(16);
			output.WriteBool(Pass);
		}
		if (LastGrade != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(LastGrade);
		}
		if (LastPassTime != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(LastPassTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (StageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageId);
		}
		if (Pass)
		{
			num += 2;
		}
		if (LastGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastGrade);
		}
		if (LastPassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastPassTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserInfinitePoiStageInfo other)
	{
		if (other != null)
		{
			if (other.StageId != 0)
			{
				StageId = other.StageId;
			}
			if (other.Pass)
			{
				Pass = other.Pass;
			}
			if (other.LastGrade != 0)
			{
				LastGrade = other.LastGrade;
			}
			if (other.LastPassTime != 0)
			{
				LastPassTime = other.LastPassTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				StageId = input.ReadInt32();
				break;
			case 16u:
				Pass = input.ReadBool();
				break;
			case 24u:
				LastGrade = input.ReadInt32();
				break;
			case 32u:
				LastPassTime = input.ReadInt32();
				break;
			}
		}
	}
}
