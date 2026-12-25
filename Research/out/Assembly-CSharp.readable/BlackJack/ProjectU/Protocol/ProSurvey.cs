using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSurvey : IMessage<ProSurvey>, IMessage, IEquatable<ProSurvey>, IDeepCloneable<ProSurvey>
{
	private static readonly MessageParser<ProSurvey> _parser = new MessageParser<ProSurvey>(() => new ProSurvey());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int StartTimeFieldNumber = 2;

	private long StartTime_;

	public const int EndTimeFieldNumber = 3;

	private long EndTime_;

	public const int StatusFieldNumber = 4;

	private int Status_;

	public const int StartLevelFieldNumber = 5;

	private int StartLevel_;

	public const int EndLevelFieldNumber = 6;

	private int EndLevel_;

	public const int IsHideFieldNumber = 7;

	private bool IsHide_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSurvey> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(128);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StartTime
	{
		get
		{
			return StartTime_;
		}
		set
		{
			StartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartLevel
	{
		get
		{
			return StartLevel_;
		}
		set
		{
			StartLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndLevel
	{
		get
		{
			return EndLevel_;
		}
		set
		{
			EndLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsHide
	{
		get
		{
			return IsHide_;
		}
		set
		{
			IsHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSurvey()
	{
	}

	[DebuggerNonUserCode]
	public ProSurvey(ProSurvey p1)
		: this()
	{
		Id_ = p1.Id_;
		StartTime_ = p1.StartTime_;
		EndTime_ = p1.EndTime_;
		Status_ = p1.Status_;
		StartLevel_ = p1.StartLevel_;
		EndLevel_ = p1.EndLevel_;
		IsHide_ = p1.IsHide_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSurvey Clone()
	{
		return new ProSurvey(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSurvey);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSurvey p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (StartTime != p1.StartTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		if (StartLevel != p1.StartLevel)
		{
			return false;
		}
		if (EndLevel != p1.EndLevel)
		{
			return false;
		}
		if (IsHide != p1.IsHide)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (StartLevel != 0)
		{
			num ^= StartLevel.GetHashCode();
		}
		if (EndLevel != 0)
		{
			num ^= EndLevel.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (StartTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(EndTime);
		}
		if (Status != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Status);
		}
		if (StartLevel != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StartLevel);
		}
		if (EndLevel != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EndLevel);
		}
		if (IsHide)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsHide);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (StartLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartLevel);
		}
		if (EndLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndLevel);
		}
		if (IsHide)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSurvey p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.StartTime != 0L)
			{
				StartTime = p1.StartTime;
			}
			if (p1.EndTime != 0L)
			{
				EndTime = p1.EndTime;
			}
			if (p1.Status != 0)
			{
				Status = p1.Status;
			}
			if (p1.StartLevel != 0)
			{
				StartLevel = p1.StartLevel;
			}
			if (p1.EndLevel != 0)
			{
				EndLevel = p1.EndLevel;
			}
			if (p1.IsHide)
			{
				IsHide = p1.IsHide;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				StartTime = p1.ReadInt64();
				break;
			case 24u:
				EndTime = p1.ReadInt64();
				break;
			case 32u:
				Status = p1.ReadInt32();
				break;
			case 40u:
				StartLevel = p1.ReadInt32();
				break;
			case 48u:
				EndLevel = p1.ReadInt32();
				break;
			case 56u:
				IsHide = p1.ReadBool();
				break;
			}
		}
	}
}
