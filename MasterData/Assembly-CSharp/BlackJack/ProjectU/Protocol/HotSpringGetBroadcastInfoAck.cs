using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HotSpringGetBroadcastInfoAck : IMessage<HotSpringGetBroadcastInfoAck>, IMessage, IEquatable<HotSpringGetBroadcastInfoAck>, IDeepCloneable<HotSpringGetBroadcastInfoAck>
{
	private static readonly MessageParser<HotSpringGetBroadcastInfoAck> _parser = new MessageParser<HotSpringGetBroadcastInfoAck>(() => new HotSpringGetBroadcastInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InfosFieldNumber = 2;

	private static readonly FieldCodec<ProHotSpringBroadcastInfo> _repeated_Infos_codec = FieldCodec.ForMessage(18u, ProHotSpringBroadcastInfo.Parser);

	private readonly RepeatedField<ProHotSpringBroadcastInfo> Infos_ = new RepeatedField<ProHotSpringBroadcastInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HotSpringGetBroadcastInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HotSpringReflection.Descriptor.MessageTypes.get_Item(12);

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
	public RepeatedField<ProHotSpringBroadcastInfo> Infos => Infos_;

	[DebuggerNonUserCode]
	public HotSpringGetBroadcastInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public HotSpringGetBroadcastInfoAck(HotSpringGetBroadcastInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Infos_ = _1.Infos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringGetBroadcastInfoAck Clone()
	{
		return new HotSpringGetBroadcastInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HotSpringGetBroadcastInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringGetBroadcastInfoAck _1)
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
		if (!Infos_.Equals(_1.Infos_))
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
		num ^= Infos_.GetHashCode();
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
		Infos_.WriteTo(_1, _repeated_Infos_codec);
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
		num += Infos_.CalculateSize(_repeated_Infos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HotSpringGetBroadcastInfoAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			Infos_.Add(_1.Infos_);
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
				Infos_.AddEntriesFrom(_1, _repeated_Infos_codec);
				break;
			}
		}
	}
}
