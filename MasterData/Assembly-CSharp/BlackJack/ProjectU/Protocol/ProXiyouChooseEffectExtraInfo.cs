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
	public ProXiyouChooseEffectExtraInfo(ProXiyouChooseEffectExtraInfo _1)
		: this()
	{
		Index_ = _1.Index_;
		EffectIndex_ = _1.EffectIndex_;
		IntParams_ = _1.IntParams_.Clone();
		Relic_ = ((_1.Relic_ != null) ? _1.Relic_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouChooseEffectExtraInfo Clone()
	{
		return new ProXiyouChooseEffectExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProXiyouChooseEffectExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouChooseEffectExtraInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (EffectIndex != _1.EffectIndex)
		{
			return false;
		}
		if (!IntParams_.Equals(_1.IntParams_))
		{
			return false;
		}
		if (!object.Equals(Relic, _1.Relic))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
		}
		if (EffectIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EffectIndex);
		}
		IntParams_.WriteTo(_1, _repeated_IntParams_codec);
		if (Relic_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(Relic);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProXiyouChooseEffectExtraInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Index != 0)
		{
			Index = _1.Index;
		}
		if (_1.EffectIndex != 0)
		{
			EffectIndex = _1.EffectIndex;
		}
		IntParams_.Add(_1.IntParams_);
		if (_1.Relic_ != null)
		{
			if (Relic_ == null)
			{
				Relic_ = new ProXiyouRelicInfo();
			}
			Relic.MergeFrom(_1.Relic);
		}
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
			case 8u:
				Index = _1.ReadInt32();
				break;
			case 16u:
				EffectIndex = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				IntParams_.AddEntriesFrom(_1, _repeated_IntParams_codec);
				break;
			case 34u:
				if (Relic_ == null)
				{
					Relic_ = new ProXiyouRelicInfo();
				}
				_1.ReadMessage(Relic_);
				break;
			}
		}
	}
}
