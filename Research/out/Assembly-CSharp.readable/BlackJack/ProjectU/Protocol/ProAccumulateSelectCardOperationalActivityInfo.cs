using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAccumulateSelectCardOperationalActivityInfo : IMessage<ProAccumulateSelectCardOperationalActivityInfo>, IMessage, IEquatable<ProAccumulateSelectCardOperationalActivityInfo>, IDeepCloneable<ProAccumulateSelectCardOperationalActivityInfo>
{
	private static readonly MessageParser<ProAccumulateSelectCardOperationalActivityInfo> _parser = new MessageParser<ProAccumulateSelectCardOperationalActivityInfo>(() => new ProAccumulateSelectCardOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivePhaseIdFieldNumber = 1;

	private int ActivePhaseId_;

	public const int PhaseInfosFieldNumber = 2;

	private static readonly FieldCodec<ProAccumulateSelectCardPhaseInfo> _repeated_PhaseInfos_codec = FieldCodec.ForMessage(18u, ProAccumulateSelectCardPhaseInfo.Parser);

	private readonly RepeatedField<ProAccumulateSelectCardPhaseInfo> PhaseInfos_ = new RepeatedField<ProAccumulateSelectCardPhaseInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProAccumulateSelectCardOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(169);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivePhaseId
	{
		get
		{
			return ActivePhaseId_;
		}
		set
		{
			ActivePhaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProAccumulateSelectCardPhaseInfo> PhaseInfos => PhaseInfos_;

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardOperationalActivityInfo(ProAccumulateSelectCardOperationalActivityInfo p1)
		: this()
	{
		ActivePhaseId_ = p1.ActivePhaseId_;
		PhaseInfos_ = p1.PhaseInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAccumulateSelectCardOperationalActivityInfo Clone()
	{
		return new ProAccumulateSelectCardOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAccumulateSelectCardOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAccumulateSelectCardOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivePhaseId != p1.ActivePhaseId)
		{
			return false;
		}
		if (!PhaseInfos_.Equals(p1.PhaseInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivePhaseId != 0)
		{
			num ^= ActivePhaseId.GetHashCode();
		}
		num ^= PhaseInfos_.GetHashCode();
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
		if (ActivePhaseId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivePhaseId);
		}
		PhaseInfos_.WriteTo(p1, _repeated_PhaseInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActivePhaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivePhaseId);
		}
		num += PhaseInfos_.CalculateSize(_repeated_PhaseInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAccumulateSelectCardOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ActivePhaseId != 0)
			{
				ActivePhaseId = p1.ActivePhaseId;
			}
			PhaseInfos_.Add(p1.PhaseInfos_);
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
				ActivePhaseId = p1.ReadInt32();
				break;
			case 18u:
				PhaseInfos_.AddEntriesFrom(p1, _repeated_PhaseInfos_codec);
				break;
			}
		}
	}
}
