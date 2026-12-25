using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianCourtBattleStartReq : IMessage<BaoQingTianCourtBattleStartReq>, IMessage, IEquatable<BaoQingTianCourtBattleStartReq>, IDeepCloneable<BaoQingTianCourtBattleStartReq>
{
	private static readonly MessageParser<BaoQingTianCourtBattleStartReq> _parser = new MessageParser<BaoQingTianCourtBattleStartReq>(() => new BaoQingTianCourtBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int CaseIdFieldNumber = 1;

	private int CaseId_;

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianCourtBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BaoQingTianReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CaseId
	{
		get
		{
			return CaseId_;
		}
		set
		{
			CaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleStartReq(BaoQingTianCourtBattleStartReq p1)
		: this()
	{
		CaseId_ = p1.CaseId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianCourtBattleStartReq Clone()
	{
		return new BaoQingTianCourtBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BaoQingTianCourtBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianCourtBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CaseId != p1.CaseId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CaseId != 0)
		{
			num ^= CaseId.GetHashCode();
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
		if (CaseId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CaseId);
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
		if (CaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CaseId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BaoQingTianCourtBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.CaseId != 0)
			{
				CaseId = p1.CaseId;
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
				CaseId = p1.ReadInt32();
			}
		}
	}
}
