using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBanPickCmd : IMessage<ProBanPickCmd>, IMessage, IEquatable<ProBanPickCmd>, IDeepCloneable<ProBanPickCmd>
{
	private static readonly MessageParser<ProBanPickCmd> _parser = new MessageParser<ProBanPickCmd>(() => new ProBanPickCmd());

	private UnknownFieldSet _unknownFields;

	public const int CmdTypeFieldNumber = 1;

	private int CmdType_;

	public const int ControllerIdFieldNumber = 2;

	private int ControllerId_;

	public const int ParamListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ParamList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ParamList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBanPickCmd> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CmdType
	{
		get
		{
			return CmdType_;
		}
		set
		{
			CmdType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ParamList => ParamList_;

	[DebuggerNonUserCode]
	public ProBanPickCmd()
	{
	}

	[DebuggerNonUserCode]
	public ProBanPickCmd(ProBanPickCmd _1)
		: this()
	{
		CmdType_ = _1.CmdType_;
		ControllerId_ = _1.ControllerId_;
		ParamList_ = _1.ParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBanPickCmd Clone()
	{
		return new ProBanPickCmd(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBanPickCmd);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBanPickCmd _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CmdType != _1.CmdType)
		{
			return false;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (!ParamList_.Equals(_1.ParamList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CmdType != 0)
		{
			num ^= CmdType.GetHashCode();
		}
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		num ^= ParamList_.GetHashCode();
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
		if (CmdType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CmdType);
		}
		if (ControllerId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ControllerId);
		}
		ParamList_.WriteTo(_1, _repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CmdType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CmdType);
		}
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBanPickCmd _1)
	{
		if (_1 != null)
		{
			if (_1.CmdType != 0)
			{
				CmdType = _1.CmdType;
			}
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			ParamList_.Add(_1.ParamList_);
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
				CmdType = _1.ReadInt32();
				break;
			case 16u:
				ControllerId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
				break;
			}
		}
	}
}
