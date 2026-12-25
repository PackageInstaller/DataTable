using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordSixXuanXuExtraInfo : IMessage<ProBattleRecordSixXuanXuExtraInfo>, IMessage, IEquatable<ProBattleRecordSixXuanXuExtraInfo>, IDeepCloneable<ProBattleRecordSixXuanXuExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordSixXuanXuExtraInfo> _parser = new MessageParser<ProBattleRecordSixXuanXuExtraInfo>(() => new ProBattleRecordSixXuanXuExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int TalismanIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_TalismanIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> TalismanIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordSixXuanXuExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(58);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TalismanIds => TalismanIds_;

	[DebuggerNonUserCode]
	public ProBattleRecordSixXuanXuExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSixXuanXuExtraInfo(ProBattleRecordSixXuanXuExtraInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		LevelId_ = p1.LevelId_;
		TalismanIds_ = p1.TalismanIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordSixXuanXuExtraInfo Clone()
	{
		return new ProBattleRecordSixXuanXuExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleRecordSixXuanXuExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordSixXuanXuExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!TalismanIds_.Equals(p1.TalismanIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= TalismanIds_.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		TalismanIds_.WriteTo(p1, _repeated_TalismanIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += TalismanIds_.CalculateSize(_repeated_TalismanIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordSixXuanXuExtraInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			TalismanIds_.Add(p1.TalismanIds_);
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				LevelId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				TalismanIds_.AddEntriesFrom(p1, _repeated_TalismanIds_codec);
				break;
			}
		}
	}
}
