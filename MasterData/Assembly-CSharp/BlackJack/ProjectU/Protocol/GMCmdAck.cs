using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GMCmdAck : IMessage<GMCmdAck>, IMessage, IEquatable<GMCmdAck>, IDeepCloneable<GMCmdAck>
{
	private static readonly MessageParser<GMCmdAck> _parser = new MessageParser<GMCmdAck>(() => new GMCmdAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CmdFieldNumber = 2;

	private string Cmd_ = "";

	public const int outputsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_outputs_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> outputs_ = new RepeatedField<ProBagItemInfo>();

	public const int SuccessCmdFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_SuccessCmd_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> SuccessCmd_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<GMCmdAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GMCmdReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<ProBagItemInfo> outputs => outputs_;

	[DebuggerNonUserCode]
	public RepeatedField<string> SuccessCmd => SuccessCmd_;

	[DebuggerNonUserCode]
	public GMCmdAck()
	{
	}

	[DebuggerNonUserCode]
	public GMCmdAck(GMCmdAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Cmd_ = p1.Cmd_;
		outputs_ = p1.outputs_.Clone();
		SuccessCmd_ = p1.SuccessCmd_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GMCmdAck Clone()
	{
		return new GMCmdAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GMCmdAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GMCmdAck p1)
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
		if (Cmd != p1.Cmd)
		{
			return false;
		}
		if (!outputs_.Equals(p1.outputs_))
		{
			return false;
		}
		if (!SuccessCmd_.Equals(p1.SuccessCmd_))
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
		if (Cmd.Length != 0)
		{
			num ^= Cmd.GetHashCode();
		}
		num ^= outputs_.GetHashCode();
		num ^= SuccessCmd_.GetHashCode();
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
		if (Cmd.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Cmd);
		}
		outputs_.WriteTo(p1, _repeated_outputs_codec);
		SuccessCmd_.WriteTo(p1, _repeated_SuccessCmd_codec);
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
		if (Cmd.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Cmd);
		}
		num += outputs_.CalculateSize(_repeated_outputs_codec);
		num += SuccessCmd_.CalculateSize(_repeated_SuccessCmd_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GMCmdAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Cmd.Length != 0)
			{
				Cmd = p1.Cmd;
			}
			outputs_.Add(p1.outputs_);
			SuccessCmd_.Add(p1.SuccessCmd_);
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
				Cmd = p1.ReadString();
				break;
			case 26u:
				outputs_.AddEntriesFrom(p1, _repeated_outputs_codec);
				break;
			case 34u:
				SuccessCmd_.AddEntriesFrom(p1, _repeated_SuccessCmd_codec);
				break;
			}
		}
	}
}
