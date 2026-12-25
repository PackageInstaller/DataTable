using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeSweepReq : IMessage<CliqueChallengeSweepReq>, IMessage, IEquatable<CliqueChallengeSweepReq>, IDeepCloneable<CliqueChallengeSweepReq>
{
	private static readonly MessageParser<CliqueChallengeSweepReq> _parser = new MessageParser<CliqueChallengeSweepReq>(() => new CliqueChallengeSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int CliqueTypeFieldNumber = 1;

	private int CliqueType_;

	public const int MaterialContainerIdxFieldNumber = 2;

	private int MaterialContainerIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CliqueType
	{
		get
		{
			return CliqueType_;
		}
		set
		{
			CliqueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaterialContainerIdx
	{
		get
		{
			return MaterialContainerIdx_;
		}
		set
		{
			MaterialContainerIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSweepReq(CliqueChallengeSweepReq p1)
		: this()
	{
		CliqueType_ = p1.CliqueType_;
		MaterialContainerIdx_ = p1.MaterialContainerIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeSweepReq Clone()
	{
		return new CliqueChallengeSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeSweepReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CliqueType != p1.CliqueType)
		{
			return false;
		}
		if (MaterialContainerIdx != p1.MaterialContainerIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CliqueType != 0)
		{
			num ^= CliqueType.GetHashCode();
		}
		if (MaterialContainerIdx != 0)
		{
			num ^= MaterialContainerIdx.GetHashCode();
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
		if (CliqueType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CliqueType);
		}
		if (MaterialContainerIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MaterialContainerIdx);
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
		if (CliqueType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueType);
		}
		if (MaterialContainerIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaterialContainerIdx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeSweepReq p1)
	{
		if (p1 != null)
		{
			if (p1.CliqueType != 0)
			{
				CliqueType = p1.CliqueType;
			}
			if (p1.MaterialContainerIdx != 0)
			{
				MaterialContainerIdx = p1.MaterialContainerIdx;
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
				CliqueType = p1.ReadInt32();
				break;
			case 16u:
				MaterialContainerIdx = p1.ReadInt32();
				break;
			}
		}
	}
}
