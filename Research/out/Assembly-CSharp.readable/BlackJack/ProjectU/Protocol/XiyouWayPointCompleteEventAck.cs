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
	public XiyouWayPointCompleteEventAck(XiyouWayPointCompleteEventAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ChooseIndex_ = p1.ChooseIndex_;
		Params_ = p1.Params_.Clone();
		NextEventInfo_ = ((p1.NextEventInfo_ != null) ? p1.NextEventInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointCompleteEventAck Clone()
	{
		return new XiyouWayPointCompleteEventAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouWayPointCompleteEventAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointCompleteEventAck p1)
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
		if (ChooseIndex != p1.ChooseIndex)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		if (!object.Equals(NextEventInfo, p1.NextEventInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ChooseIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ChooseIndex);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (NextEventInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(NextEventInfo);
		}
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
	public void MergeFrom(XiyouWayPointCompleteEventAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ChooseIndex != 0)
		{
			ChooseIndex = p1.ChooseIndex;
		}
		Params_.Add(p1.Params_);
		if (p1.NextEventInfo_ != null)
		{
			if (NextEventInfo_ == null)
			{
				NextEventInfo_ = new ProXiyouCommonEventInfo();
			}
			NextEventInfo.MergeFrom(p1.NextEventInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ChooseIndex = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				break;
			case 34u:
				if (NextEventInfo_ == null)
				{
					NextEventInfo_ = new ProXiyouCommonEventInfo();
				}
				p1.ReadMessage(NextEventInfo_);
				break;
			}
		}
	}
}
