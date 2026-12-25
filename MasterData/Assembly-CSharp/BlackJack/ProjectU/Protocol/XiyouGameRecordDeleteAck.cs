using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouGameRecordDeleteAck : IMessage<XiyouGameRecordDeleteAck>, IMessage, IEquatable<XiyouGameRecordDeleteAck>, IDeepCloneable<XiyouGameRecordDeleteAck>
{
	private static readonly MessageParser<XiyouGameRecordDeleteAck> _parser = new MessageParser<XiyouGameRecordDeleteAck>(() => new XiyouGameRecordDeleteAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GameRecordIdFieldNumber = 2;

	private int GameRecordId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouGameRecordDeleteAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(26);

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
	public int GameRecordId
	{
		get
		{
			return GameRecordId_;
		}
		set
		{
			GameRecordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordDeleteAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordDeleteAck(XiyouGameRecordDeleteAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GameRecordId_ = p1.GameRecordId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordDeleteAck Clone()
	{
		return new XiyouGameRecordDeleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouGameRecordDeleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouGameRecordDeleteAck p1)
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
		if (GameRecordId != p1.GameRecordId)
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
		if (GameRecordId != 0)
		{
			num ^= GameRecordId.GetHashCode();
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
		if (GameRecordId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GameRecordId);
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
		if (GameRecordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameRecordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouGameRecordDeleteAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.GameRecordId != 0)
			{
				GameRecordId = p1.GameRecordId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				GameRecordId = p1.ReadInt32();
				break;
			}
		}
	}
}
