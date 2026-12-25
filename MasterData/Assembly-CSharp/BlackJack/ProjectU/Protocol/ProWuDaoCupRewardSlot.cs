using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWuDaoCupRewardSlot : IMessage<ProWuDaoCupRewardSlot>, IMessage, IEquatable<ProWuDaoCupRewardSlot>, IDeepCloneable<ProWuDaoCupRewardSlot>
{
	private static readonly MessageParser<ProWuDaoCupRewardSlot> _parser = new MessageParser<ProWuDaoCupRewardSlot>(() => new ProWuDaoCupRewardSlot());

	private UnknownFieldSet _unknownFields;

	public const int DifficultyFieldNumber = 1;

	private int Difficulty_;

	public const int ProsperityIdFieldNumber = 2;

	private int ProsperityId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWuDaoCupRewardSlot> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WuDaoCupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int ProsperityId
	{
		get
		{
			return ProsperityId_;
		}
		set
		{
			ProsperityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupRewardSlot()
	{
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupRewardSlot(ProWuDaoCupRewardSlot p1)
		: this()
	{
		Difficulty_ = p1.Difficulty_;
		ProsperityId_ = p1.ProsperityId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWuDaoCupRewardSlot Clone()
	{
		return new ProWuDaoCupRewardSlot(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWuDaoCupRewardSlot);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWuDaoCupRewardSlot p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (ProsperityId != p1.ProsperityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		if (ProsperityId != 0)
		{
			num ^= ProsperityId.GetHashCode();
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
		if (Difficulty != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Difficulty);
		}
		if (ProsperityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ProsperityId);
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
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		if (ProsperityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProsperityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWuDaoCupRewardSlot p1)
	{
		if (p1 != null)
		{
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			if (p1.ProsperityId != 0)
			{
				ProsperityId = p1.ProsperityId;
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
				Difficulty = p1.ReadInt32();
				break;
			case 16u:
				ProsperityId = p1.ReadInt32();
				break;
			}
		}
	}
}
