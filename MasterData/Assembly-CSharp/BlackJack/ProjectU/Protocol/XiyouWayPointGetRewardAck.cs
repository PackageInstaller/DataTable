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
	public XiyouWayPointGetRewardAck(XiyouWayPointGetRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ParamList_ = p1.ParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointGetRewardAck Clone()
	{
		return new XiyouWayPointGetRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouWayPointGetRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointGetRewardAck p1)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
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
	public void MergeFrom(XiyouWayPointGetRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
				break;
			}
		}
	}
}
