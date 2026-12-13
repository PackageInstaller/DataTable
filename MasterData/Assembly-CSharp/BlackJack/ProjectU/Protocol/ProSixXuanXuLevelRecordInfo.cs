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
	public ProSixXuanXuLevelRecordInfo(ProSixXuanXuLevelRecordInfo _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		Completed_ = _1.Completed_;
		ChallengeRecord_ = ((_1.ChallengeRecord_ != null) ? _1.ChallengeRecord_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuLevelRecordInfo Clone()
	{
		return new ProSixXuanXuLevelRecordInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSixXuanXuLevelRecordInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuLevelRecordInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (Completed != _1.Completed)
		{
			return false;
		}
		if (!object.Equals(ChallengeRecord, _1.ChallengeRecord))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (Completed)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(Completed);
		}
		if (ChallengeRecord_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(ChallengeRecord);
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
	public void MergeFrom(ProSixXuanXuLevelRecordInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.Completed)
		{
			Completed = _1.Completed;
		}
		if (_1.ChallengeRecord_ != null)
		{
			if (ChallengeRecord_ == null)
			{
				ChallengeRecord_ = new ProSixXuanXuChallengeRecordInfo();
			}
			ChallengeRecord.MergeFrom(_1.ChallengeRecord);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				Completed = _1.ReadBool();
				break;
			case 42u:
				if (ChallengeRecord_ == null)
				{
					ChallengeRecord_ = new ProSixXuanXuChallengeRecordInfo();
				}
				_1.ReadMessage(ChallengeRecord_);
				break;
			}
		}
	}
}
