using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CreateCharacterReq : IMessage<CreateCharacterReq>, IMessage, IEquatable<CreateCharacterReq>, IDeepCloneable<CreateCharacterReq>
{
	private static readonly MessageParser<CreateCharacterReq> _parser = new MessageParser<CreateCharacterReq>(() => new CreateCharacterReq());

	private UnknownFieldSet _unknownFields;

	public const int NickNameFieldNumber = 1;

	private string NickName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CreateCharacterReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string NickName
	{
		get
		{
			return NickName_;
		}
		set
		{
			NickName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CreateCharacterReq()
	{
	}

	[DebuggerNonUserCode]
	public CreateCharacterReq(CreateCharacterReq p1)
		: this()
	{
		NickName_ = p1.NickName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CreateCharacterReq Clone()
	{
		return new CreateCharacterReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CreateCharacterReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CreateCharacterReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (NickName != p1.NickName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NickName.Length != 0)
		{
			num ^= NickName.GetHashCode();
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
		if (NickName.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(NickName);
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
		if (NickName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NickName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CreateCharacterReq p1)
	{
		if (p1 != null)
		{
			if (p1.NickName.Length != 0)
			{
				NickName = p1.NickName;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				NickName = p1.ReadString();
			}
		}
	}
}
