using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointCompleteEventAck : IMessage<XiyouWayPointCompleteEventAck>, IMessage, IEquatable<XiyouWayPointCompleteEventAck>, IDeepCloneable<XiyouWayPointCompleteEventAck>
{
	private static readonly MessageParser<XiyouWayPointCompleteEventAck> _parser = new MessageParser<XiyouWayPointCompleteEventAck>(() => new XiyouWayPointCompleteEventAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChooseIndexFieldNumber = 2;

	private int ChooseIndex_;

	public const int ParamsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> Params_ = new RepeatedField<int>();

	public const int NextEventInfoFieldNumber = 4;

	private ProXiyouCommonEventInfo NextEventInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointCompleteEventAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(14);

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
	public int ChooseIndex
	{
		get
		{
			return ChooseIndex_;
		}
		set
		{
			ChooseIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public ProXiyouCommonEventInfo NextEventInfo
	{
		get
		{
			return NextEventInfo_;
		}
		set
		{
			NextEventInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouWayPointCompleteEventAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointCompleteEventAck(XiyouWayPointCompleteEventAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChooseIndex_ = _1.ChooseIndex_;
		Params_ = _1.Params_.Clone();
		NextEventInfo_ = ((_1.NextEventInfo_ != null) ? _1.NextEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointCompleteEventAck Clone()
	{
		return new XiyouWayPointCompleteEventAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouWayPointCompleteEventAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointCompleteEventAck _1)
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
		if (ChooseIndex != _1.ChooseIndex)
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		if (!object.Equals(NextEventInfo, _1.NextEventInfo))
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
		if (ChooseIndex != 0)
		{
			num ^= ChooseIndex.GetHashCode();
		}
		num ^= Params_.GetHashCode();
		if (NextEventInfo_ != null)
		{
			num ^= NextEventInfo.GetHashCode();
		}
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
		if (ChooseIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ChooseIndex);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		if (NextEventInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(NextEventInfo);
		}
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
		if (ChooseIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChooseIndex);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (NextEventInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NextEventInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouWayPointCompleteEventAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ChooseIndex != 0)
		{
			ChooseIndex = _1.ChooseIndex;
		}
		Params_.Add(_1.Params_);
		if (_1.NextEventInfo_ != null)
		{
			if (NextEventInfo_ == null)
			{
				NextEventInfo_ = new ProXiyouCommonEventInfo();
			}
			NextEventInfo.MergeFrom(_1.NextEventInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ChooseIndex = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				break;
			case 34u:
				if (NextEventInfo_ == null)
				{
					NextEventInfo_ = new ProXiyouCommonEventInfo();
				}
				_1.ReadMessage(NextEventInfo_);
				break;
			}
		}
	}
}
