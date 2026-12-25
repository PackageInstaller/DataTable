using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateRevealGridEventResultInfo : IMessage<ProTearlessGateRevealGridEventResultInfo>, IMessage, IEquatable<ProTearlessGateRevealGridEventResultInfo>, IDeepCloneable<ProTearlessGateRevealGridEventResultInfo>
{
	private static readonly MessageParser<ProTearlessGateRevealGridEventResultInfo> _parser = new MessageParser<ProTearlessGateRevealGridEventResultInfo>(() => new ProTearlessGateRevealGridEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicEventResultInfoFieldNumber = 1;

	private ProTearlessGateEventResultInfo BasicEventResultInfo_;

	public const int RevealedGridInfosFieldNumber = 2;

	private static readonly FieldCodec<ProTearlessGateGridInfo> _repeated_RevealedGridInfos_codec = FieldCodec.ForMessage(18u, ProTearlessGateGridInfo.Parser);

	private readonly RepeatedField<ProTearlessGateGridInfo> RevealedGridInfos_ = new RepeatedField<ProTearlessGateGridInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateRevealGridEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(21);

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
	public RepeatedField<ProTearlessGateGridInfo> RevealedGridInfos => RevealedGridInfos_;

	[DebuggerNonUserCode]
	public ProTearlessGateRevealGridEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateRevealGridEventResultInfo(ProTearlessGateRevealGridEventResultInfo p1)
		: this()
	{
		BasicEventResultInfo_ = ((p1.BasicEventResultInfo_ != null) ? p1.BasicEventResultInfo_.Clone() : null);
		RevealedGridInfos_ = p1.RevealedGridInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateRevealGridEventResultInfo Clone()
	{
		return new ProTearlessGateRevealGridEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateRevealGridEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateRevealGridEventResultInfo p1)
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
		if (!RevealedGridInfos_.Equals(p1.RevealedGridInfos_))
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
		num ^= RevealedGridInfos_.GetHashCode();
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
		RevealedGridInfos_.WriteTo(p1, _repeated_RevealedGridInfos_codec);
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
		num += RevealedGridInfos_.CalculateSize(_repeated_RevealedGridInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateRevealGridEventResultInfo p1)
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
		RevealedGridInfos_.Add(p1.RevealedGridInfos_);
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
			case 18u:
				RevealedGridInfos_.AddEntriesFrom(p1, _repeated_RevealedGridInfos_codec);
				break;
			}
		}
	}
}
