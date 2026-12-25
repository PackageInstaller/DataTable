using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaBattleSectionStartAck : IMessage<UnrealSeaBattleSectionStartAck>, IMessage, IEquatable<UnrealSeaBattleSectionStartAck>, IDeepCloneable<UnrealSeaBattleSectionStartAck>
{
	private static readonly MessageParser<UnrealSeaBattleSectionStartAck> _parser = new MessageParser<UnrealSeaBattleSectionStartAck>(() => new UnrealSeaBattleSectionStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int BeginInfoFieldNumber = 4;

	private ProBattleBeginInfo BeginInfo_;

	public const int ActivityIdFieldNumber = 5;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaBattleSectionStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BeginInfo
	{
		get
		{
			return BeginInfo_;
		}
		set
		{
			BeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionStartAck()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionStartAck(UnrealSeaBattleSectionStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SectionId_ = p1.SectionId_;
		LevelId_ = p1.LevelId_;
		BeginInfo_ = ((p1.BeginInfo_ != null) ? p1.BeginInfo_.Clone() : null);
		ActivityId_ = p1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionStartAck Clone()
	{
		return new UnrealSeaBattleSectionStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UnrealSeaBattleSectionStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaBattleSectionStartAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!object.Equals(BeginInfo, p1.BeginInfo))
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (BeginInfo_ != null)
		{
			num ^= BeginInfo.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SectionId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelId);
		}
		if (BeginInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BeginInfo);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ActivityId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (BeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BeginInfo);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaBattleSectionStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.SectionId != 0)
		{
			SectionId = p1.SectionId;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(p1.BeginInfo);
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				SectionId = p1.ReadInt32();
				break;
			case 24u:
				LevelId = p1.ReadInt32();
				break;
			case 34u:
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BeginInfo_);
				break;
			case 40u:
				ActivityId = p1.ReadInt32();
				break;
			}
		}
	}
}
