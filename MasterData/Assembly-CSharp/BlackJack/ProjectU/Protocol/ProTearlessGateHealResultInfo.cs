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
	public ProTearlessGateHealResultInfo(ProTearlessGateHealResultInfo _1)
		: this()
	{
		BasicResultInfo_ = ((_1.BasicResultInfo_ != null) ? _1.BasicResultInfo_.Clone() : null);
		HealViewInfos_ = _1.HealViewInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateHealResultInfo Clone()
	{
		return new ProTearlessGateHealResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateHealResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateHealResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicResultInfo, _1.BasicResultInfo))
		{
			return false;
		}
		if (!HealViewInfos_.Equals(_1.HealViewInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BasicResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicResultInfo);
		}
		HealViewInfos_.WriteTo(_1, _repeated_HealViewInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTearlessGateHealResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicResultInfo_ != null)
		{
			if (BasicResultInfo_ == null)
			{
				BasicResultInfo_ = new ProTearlessGateResultInfo();
			}
			BasicResultInfo.MergeFrom(_1.BasicResultInfo);
		}
		HealViewInfos_.Add(_1.HealViewInfos_);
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
				if (BasicResultInfo_ == null)
				{
					BasicResultInfo_ = new ProTearlessGateResultInfo();
				}
				_1.ReadMessage(BasicResultInfo_);
				break;
			case 18u:
				HealViewInfos_.AddEntriesFrom(_1, _repeated_HealViewInfos_codec);
				break;
			}
		}
	}
}
