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
	public ClimbTowerUnlockTalentReq(ClimbTowerUnlockTalentReq _1)
		: this()
	{
		TalentId_ = _1.TalentId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerUnlockTalentReq Clone()
	{
		return new ClimbTowerUnlockTalentReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerUnlockTalentReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerUnlockTalentReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TalentId != _1.TalentId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TalentId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TalentId);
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
	public void MergeFrom(ClimbTowerUnlockTalentReq _1)
	{
		if (_1 != null)
		{
			if (_1.TalentId != 0)
			{
				TalentId = _1.TalentId;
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
				TalentId = _1.ReadInt32();
			}
		}
	}
}
