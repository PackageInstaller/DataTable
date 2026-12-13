using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRechargeSignOperationalActivityInfo : IMessage<ProRechargeSignOperationalActivityInfo>, IMessage, IEquatable<ProRechargeSignOperationalActivityInfo>, IDeepCloneable<ProRechargeSignOperationalActivityInfo>
{
	private static readonly MessageParser<ProRechargeSignOperationalActivityInfo> _parser = new MessageParser<ProRechargeSignOperationalActivityInfo>(() => new ProRechargeSignOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int SignInfosFieldNumber = 1;

	private static readonly FieldCodec<ProRechargeSignActivityInfo> _repeated_SignInfos_codec = FieldCodec.ForMessage(10u, ProRechargeSignActivityInfo.Parser);

	private readonly RepeatedField<ProRechargeSignActivityInfo> SignInfos_ = new RepeatedField<ProRechargeSignActivityInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRechargeSignOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(165);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProRechargeSignActivityInfo> SignInfos => SignInfos_;

	[DebuggerNonUserCode]
	public ProRechargeSignOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRechargeSignOperationalActivityInfo(ProRechargeSignOperationalActivityInfo _1)
		: this()
	{
		SignInfos_ = _1.SignInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRechargeSignOperationalActivityInfo Clone()
	{
		return new ProRechargeSignOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRechargeSignOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRechargeSignOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SignInfos_.Equals(_1.SignInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SignInfos_.GetHashCode();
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
		SignInfos_.WriteTo(_1, _repeated_SignInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += SignInfos_.CalculateSize(_repeated_SignInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRechargeSignOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			SignInfos_.Add(_1.SignInfos_);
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
				SignInfos_.AddEntriesFrom(_1, _repeated_SignInfos_codec);
			}
		}
	}
}
