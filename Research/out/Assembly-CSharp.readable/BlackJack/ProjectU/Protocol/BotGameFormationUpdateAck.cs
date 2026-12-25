using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameFormationUpdateAck : IMessage<BotGameFormationUpdateAck>, IMessage, IEquatable<BotGameFormationUpdateAck>, IDeepCloneable<BotGameFormationUpdateAck>
{
	private static readonly MessageParser<BotGameFormationUpdateAck> _parser = new MessageParser<BotGameFormationUpdateAck>(() => new BotGameFormationUpdateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int FormationIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FormationIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FormationIds_ = new RepeatedField<int>();

	public const int CharInfsFieldNumber = 3;

	private static readonly FieldCodec<ProCharSimplestInfo> _repeated_CharInfs_codec = FieldCodec.ForMessage(26u, ProCharSimplestInfo.Parser);

	private readonly RepeatedField<ProCharSimplestInfo> CharInfs_ = new RepeatedField<ProCharSimplestInfo>();

	public const int HiddenCharIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_HiddenCharIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> HiddenCharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameFormationUpdateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationIds => FormationIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimplestInfo> CharInfs => CharInfs_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HiddenCharIds => HiddenCharIds_;

	[DebuggerNonUserCode]
	public BotGameFormationUpdateAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateAck(BotGameFormationUpdateAck p1)
		: this()
	{
		Result_ = p1.Result_;
		FormationIds_ = p1.FormationIds_.Clone();
		CharInfs_ = p1.CharInfs_.Clone();
		HiddenCharIds_ = p1.HiddenCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateAck Clone()
	{
		return new BotGameFormationUpdateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameFormationUpdateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameFormationUpdateAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!FormationIds_.Equals(p1.FormationIds_))
		{
			return false;
		}
		if (!CharInfs_.Equals(p1.CharInfs_))
		{
			return false;
		}
		if (!HiddenCharIds_.Equals(p1.HiddenCharIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= FormationIds_.GetHashCode();
		num ^= CharInfs_.GetHashCode();
		num ^= HiddenCharIds_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		FormationIds_.WriteTo(p1, _repeated_FormationIds_codec);
		CharInfs_.WriteTo(p1, _repeated_CharInfs_codec);
		HiddenCharIds_.WriteTo(p1, _repeated_HiddenCharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		num += FormationIds_.CalculateSize(_repeated_FormationIds_codec);
		num += CharInfs_.CalculateSize(_repeated_CharInfs_codec);
		num += HiddenCharIds_.CalculateSize(_repeated_HiddenCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameFormationUpdateAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			FormationIds_.Add(p1.FormationIds_);
			CharInfs_.Add(p1.CharInfs_);
			HiddenCharIds_.Add(p1.HiddenCharIds_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				FormationIds_.AddEntriesFrom(p1, _repeated_FormationIds_codec);
				break;
			case 26u:
				CharInfs_.AddEntriesFrom(p1, _repeated_CharInfs_codec);
				break;
			case 32u:
			case 34u:
				HiddenCharIds_.AddEntriesFrom(p1, _repeated_HiddenCharIds_codec);
				break;
			}
		}
	}
}
