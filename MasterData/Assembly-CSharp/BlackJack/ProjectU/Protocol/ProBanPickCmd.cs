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
	public ProBanPickCmd(ProBanPickCmd p1)
		: this()
	{
		CmdType_ = p1.CmdType_;
		ControllerId_ = p1.ControllerId_;
		ParamList_ = p1.ParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBanPickCmd Clone()
	{
		return new ProBanPickCmd(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBanPickCmd);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBanPickCmd p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CmdType != p1.CmdType)
		{
			return false;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (!ParamList_.Equals(p1.ParamList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CmdType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CmdType);
		}
		if (ControllerId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ControllerId);
		}
		ParamList_.WriteTo(p1, _repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBanPickCmd p1)
	{
		if (p1 != null)
		{
			if (p1.CmdType != 0)
			{
				CmdType = p1.CmdType;
			}
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			ParamList_.Add(p1.ParamList_);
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
				CmdType = p1.ReadInt32();
				break;
			case 16u:
				ControllerId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
				break;
			}
		}
	}
}
