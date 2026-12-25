using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GMCmdReq : IMessage<GMCmdReq>, IMessage, IEquatable<GMCmdReq>, IDeepCloneable<GMCmdReq>
{
	private static readonly MessageParser<GMCmdReq> _parser = new MessageParser<GMCmdReq>(() => new GMCmdReq());

	private UnknownFieldSet _unknownFields;

	public const int CmdFieldNumber = 1;

	private string Cmd_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GMCmdReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GMCmdReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Cmd
	{
		get
		{
			return Cmd_;
		}
		set
		{
			Cmd_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GMCmdReq()
	{
	}

	[DebuggerNonUserCode]
	public GMCmdReq(GMCmdReq p1)
		: this()
	{
		Cmd_ = p1.Cmd_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GMCmdReq Clone()
	{
		return new GMCmdReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GMCmdReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GMCmdReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Cmd != p1.Cmd)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Cmd.Length != 0)
		{
			num ^= Cmd.GetHashCode();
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
		if (Cmd.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Cmd);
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
		if (Cmd.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Cmd);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GMCmdReq p1)
	{
		if (p1 != null)
		{
			if (p1.Cmd.Length != 0)
			{
				Cmd = p1.Cmd;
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
				Cmd = p1.ReadString();
			}
		}
	}
}
