using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProJiuRuProBattleCompletedInfo : IMessage<ProJiuRuProBattleCompletedInfo>, IMessage, IEquatable<ProJiuRuProBattleCompletedInfo>, IDeepCloneable<ProJiuRuProBattleCompletedInfo>
{
	private static readonly MessageParser<ProJiuRuProBattleCompletedInfo> _parser = new MessageParser<ProJiuRuProBattleCompletedInfo>(() => new ProJiuRuProBattleCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharInfosFieldNumber = 1;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(10u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProJiuRuProBattleCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuRuProReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CharInfos => CharInfos_;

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
	public ProJiuRuProBattleCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProJiuRuProBattleCompletedInfo(ProJiuRuProBattleCompletedInfo p1)
		: this()
	{
		CharInfos_ = p1.CharInfos_.Clone();
		EntryId_ = p1.EntryId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJiuRuProBattleCompletedInfo Clone()
	{
		return new ProJiuRuProBattleCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProJiuRuProBattleCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJiuRuProBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CharInfos_.Equals(p1.CharInfos_))
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharInfos_.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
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
		CharInfos_.WriteTo(p1, _repeated_CharInfos_codec);
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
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
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProJiuRuProBattleCompletedInfo p1)
	{
		if (p1 != null)
		{
			CharInfos_.Add(p1.CharInfos_);
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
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
			case 10u:
				CharInfos_.AddEntriesFrom(p1, _repeated_CharInfos_codec);
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			}
		}
	}
}
