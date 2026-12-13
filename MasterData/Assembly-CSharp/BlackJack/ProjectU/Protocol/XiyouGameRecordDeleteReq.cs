using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouGameRecordDeleteReq : IMessage<XiyouGameRecordDeleteReq>, IMessage, IEquatable<XiyouGameRecordDeleteReq>, IDeepCloneable<XiyouGameRecordDeleteReq>
{
	private static readonly MessageParser<XiyouGameRecordDeleteReq> _parser = new MessageParser<XiyouGameRecordDeleteReq>(() => new XiyouGameRecordDeleteReq());

	private UnknownFieldSet _unknownFields;

	public const int GameRecordIdFieldNumber = 1;

	private int GameRecordId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouGameRecordDeleteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public XiyouGameRecordDeleteReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordDeleteReq(XiyouGameRecordDeleteReq _1)
		: this()
	{
		GameRecordId_ = _1.GameRecordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordDeleteReq Clone()
	{
		return new XiyouGameRecordDeleteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouGameRecordDeleteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouGameRecordDeleteReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (GameRecordId != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(XiyouGameRecordDeleteReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				GameRecordId = _1.ReadInt32();
			}
		}
	}
}
