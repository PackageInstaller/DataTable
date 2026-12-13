using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProStorySummaryItemOfClientInfo : IMessage<ProStorySummaryItemOfClientInfo>, IMessage, IEquatable<ProStorySummaryItemOfClientInfo>, IDeepCloneable<ProStorySummaryItemOfClientInfo>
{
	private static readonly MessageParser<ProStorySummaryItemOfClientInfo> _parser = new MessageParser<ProStorySummaryItemOfClientInfo>(() => new ProStorySummaryItemOfClientInfo());

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int ItemId_;

	public const int SpecialItemInfosFieldNumber = 2;

	private static readonly FieldCodec<ProStorySummarySpecialItemInfo> _repeated_SpecialItemInfos_codec = FieldCodec.ForMessage(18u, ProStorySummarySpecialItemInfo.Parser);

	private readonly RepeatedField<ProStorySummarySpecialItemInfo> SpecialItemInfos_ = new RepeatedField<ProStorySummarySpecialItemInfo>();

	public const int LevelTotalsFieldNumber = 3;

	private int LevelTotals_;

	public const int CompleteLevelsFieldNumber = 4;

	private int CompleteLevels_;

	[DebuggerNonUserCode]
	public static MessageParser<ProStorySummaryItemOfClientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => StorySummaryReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ItemId
	{
		get
		{
			return ItemId_;
		}
		set
		{
			ItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProStorySummarySpecialItemInfo> SpecialItemInfos => SpecialItemInfos_;

	[DebuggerNonUserCode]
	public int LevelTotals
	{
		get
		{
			return LevelTotals_;
		}
		set
		{
			LevelTotals_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteLevels
	{
		get
		{
			return CompleteLevels_;
		}
		set
		{
			CompleteLevels_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProStorySummaryItemOfClientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProStorySummaryItemOfClientInfo(ProStorySummaryItemOfClientInfo _1)
		: this()
	{
		ItemId_ = _1.ItemId_;
		SpecialItemInfos_ = _1.SpecialItemInfos_.Clone();
		LevelTotals_ = _1.LevelTotals_;
		CompleteLevels_ = _1.CompleteLevels_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProStorySummaryItemOfClientInfo Clone()
	{
		return new ProStorySummaryItemOfClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProStorySummaryItemOfClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProStorySummaryItemOfClientInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ItemId != _1.ItemId)
		{
			return false;
		}
		if (!SpecialItemInfos_.Equals(_1.SpecialItemInfos_))
		{
			return false;
		}
		if (LevelTotals != _1.LevelTotals)
		{
			return false;
		}
		if (CompleteLevels != _1.CompleteLevels)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		num ^= SpecialItemInfos_.GetHashCode();
		if (LevelTotals != 0)
		{
			num ^= LevelTotals.GetHashCode();
		}
		if (CompleteLevels != 0)
		{
			num ^= CompleteLevels.GetHashCode();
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
		if (ItemId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ItemId);
		}
		SpecialItemInfos_.WriteTo(_1, _repeated_SpecialItemInfos_codec);
		if (LevelTotals != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelTotals);
		}
		if (CompleteLevels != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CompleteLevels);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		num += SpecialItemInfos_.CalculateSize(_repeated_SpecialItemInfos_codec);
		if (LevelTotals != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelTotals);
		}
		if (CompleteLevels != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteLevels);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProStorySummaryItemOfClientInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ItemId != 0)
			{
				ItemId = _1.ItemId;
			}
			SpecialItemInfos_.Add(_1.SpecialItemInfos_);
			if (_1.LevelTotals != 0)
			{
				LevelTotals = _1.LevelTotals;
			}
			if (_1.CompleteLevels != 0)
			{
				CompleteLevels = _1.CompleteLevels;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				ItemId = _1.ReadInt32();
				break;
			case 18u:
				SpecialItemInfos_.AddEntriesFrom(_1, _repeated_SpecialItemInfos_codec);
				break;
			case 24u:
				LevelTotals = _1.ReadInt32();
				break;
			case 32u:
				CompleteLevels = _1.ReadInt32();
				break;
			}
		}
	}
}
