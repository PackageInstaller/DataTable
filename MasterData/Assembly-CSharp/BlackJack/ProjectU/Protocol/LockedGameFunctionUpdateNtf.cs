using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LockedGameFunctionUpdateNtf : IMessage<LockedGameFunctionUpdateNtf>, IMessage, IEquatable<LockedGameFunctionUpdateNtf>, IDeepCloneable<LockedGameFunctionUpdateNtf>
{
	private static readonly MessageParser<LockedGameFunctionUpdateNtf> _parser = new MessageParser<LockedGameFunctionUpdateNtf>(() => new LockedGameFunctionUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int LockedGameFuctionListFieldNumber = 1;

	private static readonly FieldCodec<ProLockedGameFuction> _repeated_LockedGameFuctionList_codec = FieldCodec.ForMessage(10u, ProLockedGameFuction.Parser);

	private readonly RepeatedField<ProLockedGameFuction> LockedGameFuctionList_ = new RepeatedField<ProLockedGameFuction>();

	[DebuggerNonUserCode]
	public static MessageParser<LockedGameFunctionUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameFunctionLockReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProLockedGameFuction> LockedGameFuctionList => LockedGameFuctionList_;

	[DebuggerNonUserCode]
	public LockedGameFunctionUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public LockedGameFunctionUpdateNtf(LockedGameFunctionUpdateNtf p1)
		: this()
	{
		LockedGameFuctionList_ = p1.LockedGameFuctionList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LockedGameFunctionUpdateNtf Clone()
	{
		return new LockedGameFunctionUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LockedGameFunctionUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(LockedGameFunctionUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!LockedGameFuctionList_.Equals(p1.LockedGameFuctionList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LockedGameFuctionList_.GetHashCode();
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
		LockedGameFuctionList_.WriteTo(p1, _repeated_LockedGameFuctionList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LockedGameFuctionList_.CalculateSize(_repeated_LockedGameFuctionList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LockedGameFunctionUpdateNtf p1)
	{
		if (p1 != null)
		{
			LockedGameFuctionList_.Add(p1.LockedGameFuctionList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				LockedGameFuctionList_.AddEntriesFrom(p1, _repeated_LockedGameFuctionList_codec);
			}
		}
	}
}
