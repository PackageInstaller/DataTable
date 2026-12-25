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
	public OldWorldClassisWeeklyTreasureBoxGetReq(OldWorldClassisWeeklyTreasureBoxGetReq p1)
		: this()
	{
		GameFunctionType_ = p1.GameFunctionType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldWorldClassisWeeklyTreasureBoxGetReq Clone()
	{
		return new OldWorldClassisWeeklyTreasureBoxGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OldWorldClassisWeeklyTreasureBoxGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldWorldClassisWeeklyTreasureBoxGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameFunctionType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameFunctionType);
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
	public void MergeFrom(OldWorldClassisWeeklyTreasureBoxGetReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameFunctionType != 0)
			{
				GameFunctionType = p1.GameFunctionType;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				GameFunctionType = p1.ReadInt32();
			}
		}
	}
}
