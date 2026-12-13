using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouChooseEventInfo : IMessage<ProXiyouChooseEventInfo>, IMessage, IEquatable<ProXiyouChooseEventInfo>, IDeepCloneable<ProXiyouChooseEventInfo>
{
	private static readonly MessageParser<ProXiyouChooseEventInfo> _parser = new MessageParser<ProXiyouChooseEventInfo>(() => new ProXiyouChooseEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int BaseInfoFieldNumber = 1;

	private ProXiyouEventInfo BaseInfo_;

	public const int EffectExtraInfosFieldNumber = 2;

	private static readonly FieldCodec<ProXiyouChooseEffectExtraInfo> _repeated_EffectExtraInfos_codec = FieldCodec.ForMessage(18u, ProXiyouChooseEffectExtraInfo.Parser);

	private readonly RepeatedField<ProXiyouChooseEffectExtraInfo> EffectExtraInfos_ = new RepeatedField<ProXiyouChooseEffectExtraInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouChooseEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(361);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProXiyouEventInfo BaseInfo
	{
		get
		{
			return BaseInfo_;
		}
		set
		{
			BaseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouChooseEffectExtraInfo> EffectExtraInfos => EffectExtraInfos_;

	[DebuggerNonUserCode]
	public ProXiyouChooseEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEventInfo(ProXiyouChooseEventInfo _1)
		: this()
	{
		BaseInfo_ = ((_1.BaseInfo_ != null) ? _1.BaseInfo_.Clone() : null);
		EffectExtraInfos_ = _1.EffectExtraInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEventInfo Clone()
	{
		return new ProXiyouChooseEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouChooseEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouChooseEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, _1.BaseInfo))
		{
			return false;
		}
		if (!EffectExtraInfos_.Equals(_1.EffectExtraInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BaseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
		}
		num ^= EffectExtraInfos_.GetHashCode();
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
		if (BaseInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BaseInfo);
		}
		EffectExtraInfos_.WriteTo(_1, _repeated_EffectExtraInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BaseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		num += EffectExtraInfos_.CalculateSize(_repeated_EffectExtraInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouChooseEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProXiyouEventInfo();
			}
			BaseInfo.MergeFrom(_1.BaseInfo);
		}
		EffectExtraInfos_.Add(_1.EffectExtraInfos_);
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
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProXiyouEventInfo();
				}
				_1.ReadMessage(BaseInfo_);
				break;
			case 18u:
				EffectExtraInfos_.AddEntriesFrom(_1, _repeated_EffectExtraInfos_codec);
				break;
			}
		}
	}
}
