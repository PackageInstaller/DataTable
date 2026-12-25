using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSixXuanXuLevelRecordInfo : IMessage<ProSixXuanXuLevelRecordInfo>, IMessage, IEquatable<ProSixXuanXuLevelRecordInfo>, IDeepCloneable<ProSixXuanXuLevelRecordInfo>
{
	private static readonly MessageParser<ProSixXuanXuLevelRecordInfo> _parser = new MessageParser<ProSixXuanXuLevelRecordInfo>(() => new ProSixXuanXuLevelRecordInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int CompletedFieldNumber = 2;

	private bool Completed_;

	public const int ChallengeRecordFieldNumber = 5;

	private ProSixXuanXuChallengeRecordInfo ChallengeRecord_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSixXuanXuLevelRecordInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool Completed
	{
		get
		{
			return Completed_;
		}
		set
		{
			Completed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordInfo ChallengeRecord
	{
		get
		{
			return ChallengeRecord_;
		}
		set
		{
			ChallengeRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuLevelRecordInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuLevelRecordInfo(ProSixXuanXuLevelRecordInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		Completed_ = p1.Completed_;
		ChallengeRecord_ = ((p1.ChallengeRecord_ != null) ? p1.ChallengeRecord_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuLevelRecordInfo Clone()
	{
		return new ProSixXuanXuLevelRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSixXuanXuLevelRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuLevelRecordInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (Completed != p1.Completed)
		{
			return false;
		}
		if (!object.Equals(ChallengeRecord, p1.ChallengeRecord))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (Completed)
		{
			num ^= Completed.GetHashCode();
		}
		if (ChallengeRecord_ != null)
		{
			num ^= ChallengeRecord.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (Completed)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(Completed);
		}
		if (ChallengeRecord_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(ChallengeRecord);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (Completed)
		{
			num += 2;
		}
		if (ChallengeRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChallengeRecord);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSixXuanXuLevelRecordInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.Completed)
		{
			Completed = p1.Completed;
		}
		if (p1.ChallengeRecord_ != null)
		{
			if (ChallengeRecord_ == null)
			{
				ChallengeRecord_ = new ProSixXuanXuChallengeRecordInfo();
			}
			ChallengeRecord.MergeFrom(p1.ChallengeRecord);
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				Completed = p1.ReadBool();
				break;
			case 42u:
				if (ChallengeRecord_ == null)
				{
					ChallengeRecord_ = new ProSixXuanXuChallengeRecordInfo();
				}
				p1.ReadMessage(ChallengeRecord_);
				break;
			}
		}
	}
}
