using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OldWorldClassisWeeklyTreasureBoxGetReq : IMessage<OldWorldClassisWeeklyTreasureBoxGetReq>, IMessage, IEquatable<OldWorldClassisWeeklyTreasureBoxGetReq>, IDeepCloneable<OldWorldClassisWeeklyTreasureBoxGetReq>
{
	private static readonly MessageParser<OldWorldClassisWeeklyTreasureBoxGetReq> _parser = new MessageParser<OldWorldClassisWeeklyTreasureBoxGetReq>(() => new OldWorldClassisWeeklyTreasureBoxGetReq());

	private UnknownFieldSet _unknownFields;

	public const int GameFunctionTypeFieldNumber = 1;

	private int GameFunctionType_;

	[DebuggerNonUserCode]
	public static MessageParser<OldWorldClassisWeeklyTreasureBoxGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OldWorldClassicReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OldWorldClassisWeeklyTreasureBoxGetReq()
	{
	}

	[DebuggerNonUserCode]
	public OldWorldClassisWeeklyTreasureBoxGetReq(OldWorldClassisWeeklyTreasureBoxGetReq _1)
		: this()
	{
		GameFunctionType_ = _1.GameFunctionType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldWorldClassisWeeklyTreasureBoxGetReq Clone()
	{
		return new OldWorldClassisWeeklyTreasureBoxGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OldWorldClassisWeeklyTreasureBoxGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldWorldClassisWeeklyTreasureBoxGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameFunctionType != _1.GameFunctionType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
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
		if (GameFunctionType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GameFunctionType);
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
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OldWorldClassisWeeklyTreasureBoxGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.GameFunctionType != 0)
			{
				GameFunctionType = _1.GameFunctionType;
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
				GameFunctionType = _1.ReadInt32();
			}
		}
	}
}
