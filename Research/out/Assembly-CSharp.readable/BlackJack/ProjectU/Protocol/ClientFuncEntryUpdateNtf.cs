using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClientFuncEntryUpdateNtf : IMessage<ClientFuncEntryUpdateNtf>, IMessage, IEquatable<ClientFuncEntryUpdateNtf>, IDeepCloneable<ClientFuncEntryUpdateNtf>
{
	private static readonly MessageParser<ClientFuncEntryUpdateNtf> _parser = new MessageParser<ClientFuncEntryUpdateNtf>(() => new ClientFuncEntryUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int ClientFuncEntriesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_ClientFuncEntries_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> ClientFuncEntries_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ClientFuncEntryUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClientFuncEntryReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> ClientFuncEntries => ClientFuncEntries_;

	[DebuggerNonUserCode]
	public ClientFuncEntryUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public ClientFuncEntryUpdateNtf(ClientFuncEntryUpdateNtf p1)
		: this()
	{
		ClientFuncEntries_ = p1.ClientFuncEntries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClientFuncEntryUpdateNtf Clone()
	{
		return new ClientFuncEntryUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClientFuncEntryUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClientFuncEntryUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!ClientFuncEntries_.Equals(p1.ClientFuncEntries_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ClientFuncEntries_.GetHashCode();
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
		ClientFuncEntries_.WriteTo(p1, _repeated_ClientFuncEntries_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ClientFuncEntries_.CalculateSize(_repeated_ClientFuncEntries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClientFuncEntryUpdateNtf p1)
	{
		if (p1 != null)
		{
			ClientFuncEntries_.Add(p1.ClientFuncEntries_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ClientFuncEntries_.AddEntriesFrom(p1, _repeated_ClientFuncEntries_codec);
			}
		}
	}
}
