using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateHealResultInfo : IMessage<ProTearlessGateHealResultInfo>, IMessage, IEquatable<ProTearlessGateHealResultInfo>, IDeepCloneable<ProTearlessGateHealResultInfo>
{
	private static readonly MessageParser<ProTearlessGateHealResultInfo> _parser = new MessageParser<ProTearlessGateHealResultInfo>(() => new ProTearlessGateHealResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo BasicResultInfo_;

	public const int HealViewInfosFieldNumber = 2;

	private static readonly FieldCodec<ProTearlessGateHealViewInfo> _repeated_HealViewInfos_codec = FieldCodec.ForMessage(18u, ProTearlessGateHealViewInfo.Parser);

	private readonly RepeatedField<ProTearlessGateHealViewInfo> HealViewInfos_ = new RepeatedField<ProTearlessGateHealViewInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateHealResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateResultInfo BasicResultInfo
	{
		get
		{
			return BasicResultInfo_;
		}
		set
		{
			BasicResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTearlessGateHealViewInfo> HealViewInfos => HealViewInfos_;

	[DebuggerNonUserCode]
	public ProTearlessGateHealResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealResultInfo(ProTearlessGateHealResultInfo p1)
		: this()
	{
		BasicResultInfo_ = ((p1.BasicResultInfo_ != null) ? p1.BasicResultInfo_.Clone() : null);
		HealViewInfos_ = p1.HealViewInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealResultInfo Clone()
	{
		return new ProTearlessGateHealResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateHealResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateHealResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicResultInfo, p1.BasicResultInfo))
		{
			return false;
		}
		if (!HealViewInfos_.Equals(p1.HealViewInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicResultInfo_ != null)
		{
			num ^= BasicResultInfo.GetHashCode();
		}
		num ^= HealViewInfos_.GetHashCode();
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
		if (BasicResultInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BasicResultInfo);
		}
		HealViewInfos_.WriteTo(p1, _repeated_HealViewInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BasicResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicResultInfo);
		}
		num += HealViewInfos_.CalculateSize(_repeated_HealViewInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateHealResultInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BasicResultInfo_ != null)
		{
			if (BasicResultInfo_ == null)
			{
				BasicResultInfo_ = new ProTearlessGateResultInfo();
			}
			BasicResultInfo.MergeFrom(p1.BasicResultInfo);
		}
		HealViewInfos_.Add(p1.HealViewInfos_);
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
				if (BasicResultInfo_ == null)
				{
					BasicResultInfo_ = new ProTearlessGateResultInfo();
				}
				p1.ReadMessage(BasicResultInfo_);
				break;
			case 18u:
				HealViewInfos_.AddEntriesFrom(p1, _repeated_HealViewInfos_codec);
				break;
			}
		}
	}
}
