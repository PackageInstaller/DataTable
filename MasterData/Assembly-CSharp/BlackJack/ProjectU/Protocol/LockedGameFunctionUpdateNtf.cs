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
	public LockedGameFunctionUpdateNtf(LockedGameFunctionUpdateNtf _1)
		: this()
	{
		LockedGameFuctionList_ = _1.LockedGameFuctionList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LockedGameFunctionUpdateNtf Clone()
	{
		return new LockedGameFunctionUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LockedGameFunctionUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(LockedGameFunctionUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!LockedGameFuctionList_.Equals(_1.LockedGameFuctionList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		LockedGameFuctionList_.WriteTo(_1, _repeated_LockedGameFuctionList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(LockedGameFunctionUpdateNtf _1)
	{
		if (_1 != null)
		{
			LockedGameFuctionList_.Add(_1.LockedGameFuctionList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				LockedGameFuctionList_.AddEntriesFrom(_1, _repeated_LockedGameFuctionList_codec);
			}
		}
	}
}
