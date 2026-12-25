using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CliqueChallengeLinBaoMatCollectAck : IMessage<CliqueChallengeLinBaoMatCollectAck>, IMessage, IEquatable<CliqueChallengeLinBaoMatCollectAck>, IDeepCloneable<CliqueChallengeLinBaoMatCollectAck>
{
	private static readonly MessageParser<CliqueChallengeLinBaoMatCollectAck> _parser = new MessageParser<CliqueChallengeLinBaoMatCollectAck>(() => new CliqueChallengeLinBaoMatCollectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MatItemsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_MatItems_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> MatItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CliqueChallengeLinBaoMatCollectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> MatItems => MatItems_;

	[DebuggerNonUserCode]
	public CliqueChallengeLinBaoMatCollectAck()
	{
	}

	[DebuggerNonUserCode]
	public CliqueChallengeLinBaoMatCollectAck(CliqueChallengeLinBaoMatCollectAck p1)
		: this()
	{
		Result_ = p1.Result_;
		MatItems_ = p1.MatItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CliqueChallengeLinBaoMatCollectAck Clone()
	{
		return new CliqueChallengeLinBaoMatCollectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CliqueChallengeLinBaoMatCollectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CliqueChallengeLinBaoMatCollectAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!MatItems_.Equals(p1.MatItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= MatItems_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		MatItems_.WriteTo(p1, _repeated_MatItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += MatItems_.CalculateSize(_repeated_MatItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CliqueChallengeLinBaoMatCollectAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			MatItems_.Add(p1.MatItems_);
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				MatItems_.AddEntriesFrom(p1, _repeated_MatItems_codec);
				break;
			}
		}
	}
}
