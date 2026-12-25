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
	public ProXiyouChooseEventInfo(ProXiyouChooseEventInfo p1)
		: this()
	{
		BaseInfo_ = ((p1.BaseInfo_ != null) ? p1.BaseInfo_.Clone() : null);
		EffectExtraInfos_ = p1.EffectExtraInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEventInfo Clone()
	{
		return new ProXiyouChooseEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouChooseEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouChooseEventInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, p1.BaseInfo))
		{
			return false;
		}
		if (!EffectExtraInfos_.Equals(p1.EffectExtraInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BaseInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BaseInfo);
		}
		EffectExtraInfos_.WriteTo(p1, _repeated_EffectExtraInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProXiyouChooseEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BaseInfo_ != null)
		{
			if (BaseInfo_ == null)
			{
				BaseInfo_ = new ProXiyouEventInfo();
			}
			BaseInfo.MergeFrom(p1.BaseInfo);
		}
		EffectExtraInfos_.Add(p1.EffectExtraInfos_);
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
				if (BaseInfo_ == null)
				{
					BaseInfo_ = new ProXiyouEventInfo();
				}
				p1.ReadMessage(BaseInfo_);
				break;
			case 18u:
				EffectExtraInfos_.AddEntriesFrom(p1, _repeated_EffectExtraInfos_codec);
				break;
			}
		}
	}
}
