using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSixXuanXuChallengeRecordItem : IMessage<ProSixXuanXuChallengeRecordItem>, IMessage, IEquatable<ProSixXuanXuChallengeRecordItem>, IDeepCloneable<ProSixXuanXuChallengeRecordItem>
{
	private static readonly MessageParser<ProSixXuanXuChallengeRecordItem> _parser = new MessageParser<ProSixXuanXuChallengeRecordItem>(() => new ProSixXuanXuChallengeRecordItem());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int RecordFieldNumber = 2;

	private ProSixXuanXuChallengeRecordInfo Record_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSixXuanXuChallengeRecordItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(3);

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
	public ProSixXuanXuChallengeRecordInfo Record
	{
		get
		{
			return Record_;
		}
		set
		{
			Record_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordItem()
	{
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordItem(ProSixXuanXuChallengeRecordItem _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		Record_ = ((_1.Record_ != null) ? _1.Record_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordItem Clone()
	{
		return new ProSixXuanXuChallengeRecordItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSixXuanXuChallengeRecordItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuChallengeRecordItem _1)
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
		if (!object.Equals(Record, _1.Record))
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
		if (Record_ != null)
		{
			num ^= Record.GetHashCode();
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
		if (Record_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Record);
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
		if (Record_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Record);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSixXuanXuChallengeRecordItem _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.Record_ != null)
		{
			if (Record_ == null)
			{
				Record_ = new ProSixXuanXuChallengeRecordInfo();
			}
			Record.MergeFrom(_1.Record);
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
			case 18u:
				if (Record_ == null)
				{
					Record_ = new ProSixXuanXuChallengeRecordInfo();
				}
				_1.ReadMessage(Record_);
				break;
			}
		}
	}
}
