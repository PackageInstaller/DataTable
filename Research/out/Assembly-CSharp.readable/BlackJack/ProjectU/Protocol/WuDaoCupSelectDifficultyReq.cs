using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WuDaoCupSelectDifficultyReq : IMessage<WuDaoCupSelectDifficultyReq>, IMessage, IEquatable<WuDaoCupSelectDifficultyReq>, IDeepCloneable<WuDaoCupSelectDifficultyReq>
{
	private static readonly MessageParser<WuDaoCupSelectDifficultyReq> _parser = new MessageParser<WuDaoCupSelectDifficultyReq>(() => new WuDaoCupSelectDifficultyReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int DifficultyFieldNumber = 2;

	private int Difficulty_;

	public const int ConfirmResetFieldNumber = 3;

	private bool ConfirmReset_;

	[DebuggerNonUserCode]
	public static MessageParser<WuDaoCupSelectDifficultyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WuDaoCupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ConfirmReset
	{
		get
		{
			return ConfirmReset_;
		}
		set
		{
			ConfirmReset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WuDaoCupSelectDifficultyReq()
	{
	}

	[DebuggerNonUserCode]
	public WuDaoCupSelectDifficultyReq(WuDaoCupSelectDifficultyReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		Difficulty_ = p1.Difficulty_;
		ConfirmReset_ = p1.ConfirmReset_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WuDaoCupSelectDifficultyReq Clone()
	{
		return new WuDaoCupSelectDifficultyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WuDaoCupSelectDifficultyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(WuDaoCupSelectDifficultyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (ConfirmReset != p1.ConfirmReset)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (ConfirmReset)
		{
			num ^= ConfirmReset.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (Difficulty != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Difficulty);
		}
		if (ConfirmReset)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(ConfirmReset);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (ConfirmReset)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WuDaoCupSelectDifficultyReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			if (p1.ConfirmReset)
			{
				ConfirmReset = p1.ConfirmReset;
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				Difficulty = p1.ReadInt32();
				break;
			case 24u:
				ConfirmReset = p1.ReadBool();
				break;
			}
		}
	}
}
