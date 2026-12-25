using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerUnlockTalentReq : IMessage<ClimbTowerUnlockTalentReq>, IMessage, IEquatable<ClimbTowerUnlockTalentReq>, IDeepCloneable<ClimbTowerUnlockTalentReq>
{
	private static readonly MessageParser<ClimbTowerUnlockTalentReq> _parser = new MessageParser<ClimbTowerUnlockTalentReq>(() => new ClimbTowerUnlockTalentReq());

	private UnknownFieldSet _unknownFields;

	public const int TalentIdFieldNumber = 1;

	private int TalentId_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerUnlockTalentReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TalentId
	{
		get
		{
			return TalentId_;
		}
		set
		{
			TalentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerUnlockTalentReq()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerUnlockTalentReq(ClimbTowerUnlockTalentReq p1)
		: this()
	{
		TalentId_ = p1.TalentId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerUnlockTalentReq Clone()
	{
		return new ClimbTowerUnlockTalentReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerUnlockTalentReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerUnlockTalentReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TalentId != p1.TalentId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TalentId != 0)
		{
			num ^= TalentId.GetHashCode();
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
		if (TalentId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TalentId);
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
		if (TalentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerUnlockTalentReq p1)
	{
		if (p1 != null)
		{
			if (p1.TalentId != 0)
			{
				TalentId = p1.TalentId;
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
				TalentId = p1.ReadInt32();
			}
		}
	}
}
