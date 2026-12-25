using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProEnchantmentScrollSelectActivityInfo : IMessage<ProEnchantmentScrollSelectActivityInfo>, IMessage, IEquatable<ProEnchantmentScrollSelectActivityInfo>, IDeepCloneable<ProEnchantmentScrollSelectActivityInfo>
{
	private static readonly MessageParser<ProEnchantmentScrollSelectActivityInfo> _parser = new MessageParser<ProEnchantmentScrollSelectActivityInfo>(() => new ProEnchantmentScrollSelectActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int SelectTimesFieldNumber = 1;

	private int SelectTimes_;

	public const int SelectTimesRewardIndexesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelectTimesRewardIndexes_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelectTimesRewardIndexes_ = new RepeatedField<int>();

	public const int FreeTimesFieldNumber = 3;

	private int FreeTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProEnchantmentScrollSelectActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(161);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SelectTimes
	{
		get
		{
			return SelectTimes_;
		}
		set
		{
			SelectTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectTimesRewardIndexes => SelectTimesRewardIndexes_;

	[DebuggerNonUserCode]
	public int FreeTimes
	{
		get
		{
			return FreeTimes_;
		}
		set
		{
			FreeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProEnchantmentScrollSelectActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProEnchantmentScrollSelectActivityInfo(ProEnchantmentScrollSelectActivityInfo p1)
		: this()
	{
		SelectTimes_ = p1.SelectTimes_;
		SelectTimesRewardIndexes_ = p1.SelectTimesRewardIndexes_.Clone();
		FreeTimes_ = p1.FreeTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEnchantmentScrollSelectActivityInfo Clone()
	{
		return new ProEnchantmentScrollSelectActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProEnchantmentScrollSelectActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEnchantmentScrollSelectActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SelectTimes != p1.SelectTimes)
		{
			return false;
		}
		if (!SelectTimesRewardIndexes_.Equals(p1.SelectTimesRewardIndexes_))
		{
			return false;
		}
		if (FreeTimes != p1.FreeTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SelectTimes != 0)
		{
			num ^= SelectTimes.GetHashCode();
		}
		num ^= SelectTimesRewardIndexes_.GetHashCode();
		if (FreeTimes != 0)
		{
			num ^= FreeTimes.GetHashCode();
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
		if (SelectTimes != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SelectTimes);
		}
		SelectTimesRewardIndexes_.WriteTo(p1, _repeated_SelectTimesRewardIndexes_codec);
		if (FreeTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FreeTimes);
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
		if (SelectTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectTimes);
		}
		num += SelectTimesRewardIndexes_.CalculateSize(_repeated_SelectTimesRewardIndexes_codec);
		if (FreeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FreeTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProEnchantmentScrollSelectActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SelectTimes != 0)
			{
				SelectTimes = p1.SelectTimes;
			}
			SelectTimesRewardIndexes_.Add(p1.SelectTimesRewardIndexes_);
			if (p1.FreeTimes != 0)
			{
				FreeTimes = p1.FreeTimes;
			}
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
				SelectTimes = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SelectTimesRewardIndexes_.AddEntriesFrom(p1, _repeated_SelectTimesRewardIndexes_codec);
				break;
			case 24u:
				FreeTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
