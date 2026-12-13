using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateDamageUnitResultInfo : IMessage<ProTearlessGateDamageUnitResultInfo>, IMessage, IEquatable<ProTearlessGateDamageUnitResultInfo>, IDeepCloneable<ProTearlessGateDamageUnitResultInfo>
{
	private static readonly MessageParser<ProTearlessGateDamageUnitResultInfo> _parser = new MessageParser<ProTearlessGateDamageUnitResultInfo>(() => new ProTearlessGateDamageUnitResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicResultInfoFieldNumber = 1;

	private ProTearlessGateResultInfo BasicResultInfo_;

	public const int DamageIdFieldNumber = 2;

	private int DamageId_;

	public const int DamageViewInfosFieldNumber = 3;

	private static readonly FieldCodec<ProTearlessGateDamageViewInfo> _repeated_DamageViewInfos_codec = FieldCodec.ForMessage(26u, ProTearlessGateDamageViewInfo.Parser);

	private readonly RepeatedField<ProTearlessGateDamageViewInfo> DamageViewInfos_ = new RepeatedField<ProTearlessGateDamageViewInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateDamageUnitResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(30);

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
	public int DamageId
	{
		get
		{
			return DamageId_;
		}
		set
		{
			DamageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTearlessGateDamageViewInfo> DamageViewInfos => DamageViewInfos_;

	[DebuggerNonUserCode]
	public ProTearlessGateDamageUnitResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageUnitResultInfo(ProTearlessGateDamageUnitResultInfo _1)
		: this()
	{
		BasicResultInfo_ = ((_1.BasicResultInfo_ != null) ? _1.BasicResultInfo_.Clone() : null);
		DamageId_ = _1.DamageId_;
		DamageViewInfos_ = _1.DamageViewInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDamageUnitResultInfo Clone()
	{
		return new ProTearlessGateDamageUnitResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateDamageUnitResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateDamageUnitResultInfo _1)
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
		if (DamageId != _1.DamageId)
		{
			return false;
		}
		if (!DamageViewInfos_.Equals(_1.DamageViewInfos_))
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
		if (DamageId != 0)
		{
			num ^= DamageId.GetHashCode();
		}
		num ^= DamageViewInfos_.GetHashCode();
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
		if (DamageId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DamageId);
		}
		DamageViewInfos_.WriteTo(_1, _repeated_DamageViewInfos_codec);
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
		if (DamageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DamageId);
		}
		num += DamageViewInfos_.CalculateSize(_repeated_DamageViewInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateDamageUnitResultInfo _1)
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
		if (_1.DamageId != 0)
		{
			DamageId = _1.DamageId;
		}
		DamageViewInfos_.Add(_1.DamageViewInfos_);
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
			case 16u:
				DamageId = _1.ReadInt32();
				break;
			case 26u:
				DamageViewInfos_.AddEntriesFrom(_1, _repeated_DamageViewInfos_codec);
				break;
			}
		}
	}
}
