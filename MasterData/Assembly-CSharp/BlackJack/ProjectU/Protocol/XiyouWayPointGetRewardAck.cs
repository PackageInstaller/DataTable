using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointGetRewardAck : IMessage<XiyouWayPointGetRewardAck>, IMessage, IEquatable<XiyouWayPointGetRewardAck>, IDeepCloneable<XiyouWayPointGetRewardAck>
{
	private static readonly MessageParser<XiyouWayPointGetRewardAck> _parser = new MessageParser<XiyouWayPointGetRewardAck>(() => new XiyouWayPointGetRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ParamListFieldNumber = 2;

	private static readonly FieldCodec<ProXiyouGetRewardParam> _repeated_ParamList_codec = FieldCodec.ForMessage(18u, ProXiyouGetRewardParam.Parser);

	private readonly RepeatedField<ProXiyouGetRewardParam> ParamList_ = new RepeatedField<ProXiyouGetRewardParam>();

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointGetRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(17);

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
	public RepeatedField<ProXiyouGetRewardParam> ParamList => ParamList_;

	[DebuggerNonUserCode]
	public XiyouWayPointGetRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointGetRewardAck(XiyouWayPointGetRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ParamList_ = _1.ParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointGetRewardAck Clone()
	{
		return new XiyouWayPointGetRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouWayPointGetRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointGetRewardAck _1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouWayPointGetRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
				break;
			}
		}
	}
}
