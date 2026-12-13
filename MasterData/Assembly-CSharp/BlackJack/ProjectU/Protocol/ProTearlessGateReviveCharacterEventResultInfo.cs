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
	public ProTearlessGateReviveCharacterEventResultInfo(ProTearlessGateReviveCharacterEventResultInfo _1)
		: this()
	{
		BasicEventResultInfo_ = ((_1.BasicEventResultInfo_ != null) ? _1.BasicEventResultInfo_.Clone() : null);
		ReviveCharIdList_ = _1.ReviveCharIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateReviveCharacterEventResultInfo Clone()
	{
		return new ProTearlessGateReviveCharacterEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateReviveCharacterEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateReviveCharacterEventResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicEventResultInfo, _1.BasicEventResultInfo))
		{
			return false;
		}
		if (!ReviveCharIdList_.Equals(_1.ReviveCharIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicEventResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicEventResultInfo);
		}
		ReviveCharIdList_.WriteTo(_1, _repeated_ReviveCharIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTearlessGateReviveCharacterEventResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicEventResultInfo_ != null)
		{
			if (BasicEventResultInfo_ == null)
			{
				BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			BasicEventResultInfo.MergeFrom(_1.BasicEventResultInfo);
		}
		ReviveCharIdList_.Add(_1.ReviveCharIdList_);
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
			case 10u:
				if (BasicEventResultInfo_ == null)
				{
					BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				_1.ReadMessage(BasicEventResultInfo_);
				break;
			case 16u:
			case 18u:
				ReviveCharIdList_.AddEntriesFrom(_1, _repeated_ReviveCharIdList_codec);
				break;
			}
		}
	}
}
