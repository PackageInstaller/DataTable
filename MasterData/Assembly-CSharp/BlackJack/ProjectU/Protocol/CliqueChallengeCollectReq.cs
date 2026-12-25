using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeCollectReq : IMessage<CliqueChallengeCollectReq>, IMessage, IEquatable<CliqueChallengeCollectReq>, IDeepCloneable<CliqueChallengeCollectReq>
{
	private static readonly MessageParser<CliqueChallengeCollectReq> _parser = new MessageParser<CliqueChallengeCollectReq>(() => new CliqueChallengeCollectReq());

	private UnknownFieldSet _unknownFields;

	public const int CliqueTypeFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_CliqueType_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> CliqueType_ = new RepeatedField<int>();

	public const int MaterialContainerIdxFieldNumber = 2;

	private int MaterialContainerIdx_;

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeCollectReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> CliqueType => CliqueType_;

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
	public CliqueChallengeCollectReq()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCollectReq(CliqueChallengeCollectReq p1)
		: this()
	{
		CliqueType_ = p1.CliqueType_.Clone();
		MaterialContainerIdx_ = p1.MaterialContainerIdx_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCollectReq Clone()
	{
		return new CliqueChallengeCollectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeCollectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeCollectReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CliqueType_.Equals(p1.CliqueType_))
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
		num ^= CliqueType_.GetHashCode();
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
		CliqueType_.WriteTo(p1, _repeated_CliqueType_codec);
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
		num += CliqueType_.CalculateSize(_repeated_CliqueType_codec);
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
	public void MergeFrom(CliqueChallengeCollectReq p1)
	{
		if (p1 != null)
		{
			CliqueType_.Add(p1.CliqueType_);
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
			case 10u:
				CliqueType_.AddEntriesFrom(p1, _repeated_CliqueType_codec);
				break;
			case 16u:
				MaterialContainerIdx = p1.ReadInt32();
				break;
			}
		}
	}
}
