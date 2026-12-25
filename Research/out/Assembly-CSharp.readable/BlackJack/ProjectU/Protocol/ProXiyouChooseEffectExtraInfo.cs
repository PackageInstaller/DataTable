using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouChooseEffectExtraInfo : IMessage<ProXiyouChooseEffectExtraInfo>, IMessage, IEquatable<ProXiyouChooseEffectExtraInfo>, IDeepCloneable<ProXiyouChooseEffectExtraInfo>
{
	private static readonly MessageParser<ProXiyouChooseEffectExtraInfo> _parser = new MessageParser<ProXiyouChooseEffectExtraInfo>(() => new ProXiyouChooseEffectExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int EffectIndexFieldNumber = 2;

	private int EffectIndex_;

	public const int IntParamsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_IntParams_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> IntParams_ = new RepeatedField<int>();

	public const int RelicFieldNumber = 4;

	private ProXiyouRelicInfo Relic_;

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouChooseEffectExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(360);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EffectIndex
	{
		get
		{
			return EffectIndex_;
		}
		set
		{
			EffectIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> IntParams => IntParams_;

	[DebuggerNonUserCode]
	public ProXiyouRelicInfo Relic
	{
		get
		{
			return Relic_;
		}
		set
		{
			Relic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEffectExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEffectExtraInfo(ProXiyouChooseEffectExtraInfo p1)
		: this()
	{
		Index_ = p1.Index_;
		EffectIndex_ = p1.EffectIndex_;
		IntParams_ = p1.IntParams_.Clone();
		Relic_ = ((p1.Relic_ != null) ? p1.Relic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEffectExtraInfo Clone()
	{
		return new ProXiyouChooseEffectExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouChooseEffectExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouChooseEffectExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (EffectIndex != p1.EffectIndex)
		{
			return false;
		}
		if (!IntParams_.Equals(p1.IntParams_))
		{
			return false;
		}
		if (!object.Equals(Relic, p1.Relic))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (EffectIndex != 0)
		{
			num ^= EffectIndex.GetHashCode();
		}
		num ^= IntParams_.GetHashCode();
		if (Relic_ != null)
		{
			num ^= Relic.GetHashCode();
		}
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
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (EffectIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EffectIndex);
		}
		IntParams_.WriteTo(p1, _repeated_IntParams_codec);
		if (Relic_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(Relic);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (EffectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectIndex);
		}
		num += IntParams_.CalculateSize(_repeated_IntParams_codec);
		if (Relic_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Relic);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouChooseEffectExtraInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Index != 0)
		{
			Index = p1.Index;
		}
		if (p1.EffectIndex != 0)
		{
			EffectIndex = p1.EffectIndex;
		}
		IntParams_.Add(p1.IntParams_);
		if (p1.Relic_ != null)
		{
			if (Relic_ == null)
			{
				Relic_ = new ProXiyouRelicInfo();
			}
			Relic.MergeFrom(p1.Relic);
		}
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
			case 8u:
				Index = p1.ReadInt32();
				break;
			case 16u:
				EffectIndex = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				IntParams_.AddEntriesFrom(p1, _repeated_IntParams_codec);
				break;
			case 34u:
				if (Relic_ == null)
				{
					Relic_ = new ProXiyouRelicInfo();
				}
				p1.ReadMessage(Relic_);
				break;
			}
		}
	}
}
