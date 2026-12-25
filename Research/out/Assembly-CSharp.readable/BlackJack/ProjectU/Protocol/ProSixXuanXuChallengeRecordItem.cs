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
	public ProSixXuanXuChallengeRecordItem(ProSixXuanXuChallengeRecordItem p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		Record_ = ((p1.Record_ != null) ? p1.Record_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuChallengeRecordItem Clone()
	{
		return new ProSixXuanXuChallengeRecordItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSixXuanXuChallengeRecordItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuChallengeRecordItem p1)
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
		if (!object.Equals(Record, p1.Record))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (Record_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Record);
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
	public void MergeFrom(ProSixXuanXuChallengeRecordItem p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.Record_ != null)
		{
			if (Record_ == null)
			{
				Record_ = new ProSixXuanXuChallengeRecordInfo();
			}
			Record.MergeFrom(p1.Record);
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
			case 18u:
				if (Record_ == null)
				{
					Record_ = new ProSixXuanXuChallengeRecordInfo();
				}
				p1.ReadMessage(Record_);
				break;
			}
		}
	}
}
