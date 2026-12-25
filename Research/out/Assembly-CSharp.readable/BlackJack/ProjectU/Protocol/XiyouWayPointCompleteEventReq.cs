using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointCompleteEventReq : IMessage<XiyouWayPointCompleteEventReq>, IMessage, IEquatable<XiyouWayPointCompleteEventReq>, IDeepCloneable<XiyouWayPointCompleteEventReq>
{
	private static readonly MessageParser<XiyouWayPointCompleteEventReq> _parser = new MessageParser<XiyouWayPointCompleteEventReq>(() => new XiyouWayPointCompleteEventReq());

	private UnknownFieldSet _unknownFields;

	public const int ChooseIndexFieldNumber = 1;

	private int ChooseIndex_;

	public const int ParamsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Params_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointCompleteEventReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public XiyouWayPointCompleteEventReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointCompleteEventReq(XiyouWayPointCompleteEventReq p1)
		: this()
	{
		ChooseIndex_ = p1.ChooseIndex_;
		Params_ = p1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointCompleteEventReq Clone()
	{
		return new XiyouWayPointCompleteEventReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouWayPointCompleteEventReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointCompleteEventReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChooseIndex != p1.ChooseIndex)
		{
			return false;
		}
		if (!Params_.Equals(p1.Params_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChooseIndex != 0)
		{
			num ^= ChooseIndex.GetHashCode();
		}
		num ^= Params_.GetHashCode();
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
		if (ChooseIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChooseIndex);
		}
		Params_.WriteTo(p1, _repeated_Params_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ChooseIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChooseIndex);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouWayPointCompleteEventReq p1)
	{
		if (p1 != null)
		{
			if (p1.ChooseIndex != 0)
			{
				ChooseIndex = p1.ChooseIndex;
			}
			Params_.Add(p1.Params_);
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
				ChooseIndex = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				Params_.AddEntriesFrom(p1, _repeated_Params_codec);
				break;
			}
		}
	}
}
