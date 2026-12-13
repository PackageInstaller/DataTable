using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointGetRewardReq : IMessage<XiyouWayPointGetRewardReq>, IMessage, IEquatable<XiyouWayPointGetRewardReq>, IDeepCloneable<XiyouWayPointGetRewardReq>
{
	private static readonly MessageParser<XiyouWayPointGetRewardReq> _parser = new MessageParser<XiyouWayPointGetRewardReq>(() => new XiyouWayPointGetRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int ParamListFieldNumber = 1;

	private static readonly FieldCodec<ProXiyouGetRewardParam> _repeated_ParamList_codec = FieldCodec.ForMessage(10u, ProXiyouGetRewardParam.Parser);

	private readonly RepeatedField<ProXiyouGetRewardParam> ParamList_ = new RepeatedField<ProXiyouGetRewardParam>();

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointGetRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouGetRewardParam> ParamList => ParamList_;

	[DebuggerNonUserCode]
	public XiyouWayPointGetRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointGetRewardReq(XiyouWayPointGetRewardReq _1)
		: this()
	{
		ParamList_ = _1.ParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointGetRewardReq Clone()
	{
		return new XiyouWayPointGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouWayPointGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointGetRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouWayPointGetRewardReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
			}
		}
	}
}
