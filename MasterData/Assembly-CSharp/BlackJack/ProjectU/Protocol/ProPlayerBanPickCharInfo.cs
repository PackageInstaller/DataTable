using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerBanPickCharInfo : IMessage<ProPlayerBanPickCharInfo>, IMessage, IEquatable<ProPlayerBanPickCharInfo>, IDeepCloneable<ProPlayerBanPickCharInfo>
{
	private static readonly MessageParser<ProPlayerBanPickCharInfo> _parser = new MessageParser<ProPlayerBanPickCharInfo>(() => new ProPlayerBanPickCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int CharInfoListFieldNumber = 2;

	private static readonly FieldCodec<ProBanPickSimpleCharInfo> _repeated_CharInfoList_codec = FieldCodec.ForMessage(18u, ProBanPickSimpleCharInfo.Parser);

	private readonly RepeatedField<ProBanPickSimpleCharInfo> CharInfoList_ = new RepeatedField<ProBanPickSimpleCharInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerBanPickCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<ProBanPickSimpleCharInfo> CharInfoList => CharInfoList_;

	[DebuggerNonUserCode]
	public ProPlayerBanPickCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerBanPickCharInfo(ProPlayerBanPickCharInfo p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		CharInfoList_ = p1.CharInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerBanPickCharInfo Clone()
	{
		return new ProPlayerBanPickCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerBanPickCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerBanPickCharInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (!CharInfoList_.Equals(p1.CharInfoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		num ^= CharInfoList_.GetHashCode();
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
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		CharInfoList_.WriteTo(p1, _repeated_CharInfoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		num += CharInfoList_.CalculateSize(_repeated_CharInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerBanPickCharInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			CharInfoList_.Add(p1.CharInfoList_);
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
				ControllerId = p1.ReadInt32();
				break;
			case 18u:
				CharInfoList_.AddEntriesFrom(p1, _repeated_CharInfoList_codec);
				break;
			}
		}
	}
}
