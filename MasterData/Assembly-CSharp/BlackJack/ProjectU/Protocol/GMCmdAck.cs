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
	public GMCmdAck(GMCmdAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Cmd_ = _1.Cmd_;
		outputs_ = _1.outputs_.Clone();
		SuccessCmd_ = _1.SuccessCmd_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GMCmdAck Clone()
	{
		return new GMCmdAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GMCmdAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GMCmdAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (Cmd != _1.Cmd)
		{
			return false;
		}
		if (!outputs_.Equals(_1.outputs_))
		{
			return false;
		}
		if (!SuccessCmd_.Equals(_1.SuccessCmd_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Cmd.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Cmd);
		}
		outputs_.WriteTo(_1, _repeated_outputs_codec);
		SuccessCmd_.WriteTo(_1, _repeated_SuccessCmd_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(GMCmdAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Cmd.Length != 0)
			{
				Cmd = _1.Cmd;
			}
			outputs_.Add(_1.outputs_);
			SuccessCmd_.Add(_1.SuccessCmd_);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				Cmd = _1.ReadString();
				break;
			case 26u:
				outputs_.AddEntriesFrom(_1, _repeated_outputs_codec);
				break;
			case 34u:
				SuccessCmd_.AddEntriesFrom(_1, _repeated_SuccessCmd_codec);
				break;
			}
		}
	}
}
