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
	public XiyouGameRecordDeleteAck(XiyouGameRecordDeleteAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GameRecordId_ = _1.GameRecordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordDeleteAck Clone()
	{
		return new XiyouGameRecordDeleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouGameRecordDeleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouGameRecordDeleteAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (GameRecordId != _1.GameRecordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (GameRecordId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GameRecordId);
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
	public void MergeFrom(XiyouGameRecordDeleteAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.GameRecordId != 0)
			{
				GameRecordId = _1.GameRecordId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				GameRecordId = _1.ReadInt32();
				break;
			}
		}
	}
}
