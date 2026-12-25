using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateReviveCharacterEventResultInfo : IMessage<ProTearlessGateReviveCharacterEventResultInfo>, IMessage, IEquatable<ProTearlessGateReviveCharacterEventResultInfo>, IDeepCloneable<ProTearlessGateReviveCharacterEventResultInfo>
{
	private static readonly MessageParser<ProTearlessGateReviveCharacterEventResultInfo> _parser = new MessageParser<ProTearlessGateReviveCharacterEventResultInfo>(() => new ProTearlessGateReviveCharacterEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicEventResultInfoFieldNumber = 1;

	private ProTearlessGateEventResultInfo BasicEventResultInfo_;

	public const int ReviveCharIdListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ReviveCharIdList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ReviveCharIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateReviveCharacterEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateEventResultInfo BasicEventResultInfo
	{
		get
		{
			return BasicEventResultInfo_;
		}
		set
		{
			BasicEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReviveCharIdList => ReviveCharIdList_;

	[DebuggerNonUserCode]
	public ProTearlessGateReviveCharacterEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReviveCharacterEventResultInfo(ProTearlessGateReviveCharacterEventResultInfo p1)
		: this()
	{
		BasicEventResultInfo_ = ((p1.BasicEventResultInfo_ != null) ? p1.BasicEventResultInfo_.Clone() : null);
		ReviveCharIdList_ = p1.ReviveCharIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReviveCharacterEventResultInfo Clone()
	{
		return new ProTearlessGateReviveCharacterEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateReviveCharacterEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateReviveCharacterEventResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicEventResultInfo, p1.BasicEventResultInfo))
		{
			return false;
		}
		if (!ReviveCharIdList_.Equals(p1.ReviveCharIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicEventResultInfo_ != null)
		{
			num ^= BasicEventResultInfo.GetHashCode();
		}
		num ^= ReviveCharIdList_.GetHashCode();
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
		if (BasicEventResultInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicEventResultInfo);
		}
		ReviveCharIdList_.WriteTo(p1, _repeated_ReviveCharIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BasicEventResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicEventResultInfo);
		}
		num += ReviveCharIdList_.CalculateSize(_repeated_ReviveCharIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateReviveCharacterEventResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicEventResultInfo_ != null)
		{
			if (BasicEventResultInfo_ == null)
			{
				BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			BasicEventResultInfo.MergeFrom(p1.BasicEventResultInfo);
		}
		ReviveCharIdList_.Add(p1.ReviveCharIdList_);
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
			case 10u:
				if (BasicEventResultInfo_ == null)
				{
					BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				p1.ReadMessage(BasicEventResultInfo_);
				break;
			case 16u:
			case 18u:
				ReviveCharIdList_.AddEntriesFrom(p1, _repeated_ReviveCharIdList_codec);
				break;
			}
		}
	}
}
