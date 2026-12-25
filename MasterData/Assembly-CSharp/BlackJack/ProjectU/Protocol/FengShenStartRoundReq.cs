using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenStartRoundReq : IMessage<FengShenStartRoundReq>, IMessage, IEquatable<FengShenStartRoundReq>, IDeepCloneable<FengShenStartRoundReq>
{
	private static readonly MessageParser<FengShenStartRoundReq> _parser = new MessageParser<FengShenStartRoundReq>(() => new FengShenStartRoundReq());

	private UnknownFieldSet _unknownFields;

	public const int RoundIdFieldNumber = 1;

	private int RoundId_;

	public const int ChiefIdFieldNumber = 2;

	private int ChiefId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenStartRoundReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RoundId
	{
		get
		{
			return RoundId_;
		}
		set
		{
			RoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChiefId
	{
		get
		{
			return ChiefId_;
		}
		set
		{
			ChiefId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FengShenStartRoundReq()
	{
	}

	[DebuggerNonUserCode]
	public FengShenStartRoundReq(FengShenStartRoundReq p1)
		: this()
	{
		RoundId_ = p1.RoundId_;
		ChiefId_ = p1.ChiefId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenStartRoundReq Clone()
	{
		return new FengShenStartRoundReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenStartRoundReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenStartRoundReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RoundId != p1.RoundId)
		{
			return false;
		}
		if (ChiefId != p1.ChiefId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		if (ChiefId != 0)
		{
			num ^= ChiefId.GetHashCode();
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
		if (RoundId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RoundId);
		}
		if (ChiefId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ChiefId);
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
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		if (ChiefId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenStartRoundReq p1)
	{
		if (p1 != null)
		{
			if (p1.RoundId != 0)
			{
				RoundId = p1.RoundId;
			}
			if (p1.ChiefId != 0)
			{
				ChiefId = p1.ChiefId;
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
				RoundId = p1.ReadInt32();
				break;
			case 16u:
				ChiefId = p1.ReadInt32();
				break;
			}
		}
	}
}
