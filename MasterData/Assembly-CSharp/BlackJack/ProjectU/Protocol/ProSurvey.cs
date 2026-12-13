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
	public ProSurvey(ProSurvey _1)
		: this()
	{
		Id_ = _1.Id_;
		StartTime_ = _1.StartTime_;
		EndTime_ = _1.EndTime_;
		Status_ = _1.Status_;
		StartLevel_ = _1.StartLevel_;
		EndLevel_ = _1.EndLevel_;
		IsHide_ = _1.IsHide_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSurvey Clone()
	{
		return new ProSurvey(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSurvey);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSurvey _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (StartTime != _1.StartTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (Status != _1.Status)
		{
			return false;
		}
		if (StartLevel != _1.StartLevel)
		{
			return false;
		}
		if (EndLevel != _1.EndLevel)
		{
			return false;
		}
		if (IsHide != _1.IsHide)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (StartTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(EndTime);
		}
		if (Status != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Status);
		}
		if (StartLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StartLevel);
		}
		if (EndLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EndLevel);
		}
		if (IsHide)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(IsHide);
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
	public void MergeFrom(ProSurvey _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.StartTime != 0L)
			{
				StartTime = _1.StartTime;
			}
			if (_1.EndTime != 0L)
			{
				EndTime = _1.EndTime;
			}
			if (_1.Status != 0)
			{
				Status = _1.Status;
			}
			if (_1.StartLevel != 0)
			{
				StartLevel = _1.StartLevel;
			}
			if (_1.EndLevel != 0)
			{
				EndLevel = _1.EndLevel;
			}
			if (_1.IsHide)
			{
				IsHide = _1.IsHide;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				StartTime = _1.ReadInt64();
				break;
			case 24u:
				EndTime = _1.ReadInt64();
				break;
			case 32u:
				Status = _1.ReadInt32();
				break;
			case 40u:
				StartLevel = _1.ReadInt32();
				break;
			case 48u:
				EndLevel = _1.ReadInt32();
				break;
			case 56u:
				IsHide = _1.ReadBool();
				break;
			}
		}
	}
}
