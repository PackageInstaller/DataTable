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
	public CliqueChallengeCollectReq(CliqueChallengeCollectReq _1)
		: this()
	{
		CliqueType_ = _1.CliqueType_.Clone();
		MaterialContainerIdx_ = _1.MaterialContainerIdx_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeCollectReq Clone()
	{
		return new CliqueChallengeCollectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CliqueChallengeCollectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeCollectReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CliqueType_.Equals(_1.CliqueType_))
		{
			return false;
		}
		if (MaterialContainerIdx != _1.MaterialContainerIdx)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		CliqueType_.WriteTo(_1, _repeated_CliqueType_codec);
		if (MaterialContainerIdx != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MaterialContainerIdx);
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
	public void MergeFrom(CliqueChallengeCollectReq _1)
	{
		if (_1 != null)
		{
			CliqueType_.Add(_1.CliqueType_);
			if (_1.MaterialContainerIdx != 0)
			{
				MaterialContainerIdx = _1.MaterialContainerIdx;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
			case 10u:
				CliqueType_.AddEntriesFrom(_1, _repeated_CliqueType_codec);
				break;
			case 16u:
				MaterialContainerIdx = _1.ReadInt32();
				break;
			}
		}
	}
}
