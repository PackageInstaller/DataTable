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
	public BotGameFormationUpdateAck()
	{
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateAck(BotGameFormationUpdateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		FormationIds_ = _1.FormationIds_.Clone();
		CharInfs_ = _1.CharInfs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateAck Clone()
	{
		return new BotGameFormationUpdateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameFormationUpdateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameFormationUpdateAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!FormationIds_.Equals(_1.FormationIds_))
		{
			return false;
		}
		if (!CharInfs_.Equals(_1.CharInfs_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		FormationIds_.WriteTo(_1, _repeated_FormationIds_codec);
		CharInfs_.WriteTo(_1, _repeated_CharInfs_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameFormationUpdateAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			FormationIds_.Add(_1.FormationIds_);
			CharInfs_.Add(_1.CharInfs_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				FormationIds_.AddEntriesFrom(_1, _repeated_FormationIds_codec);
				break;
			case 26u:
				CharInfs_.AddEntriesFrom(_1, _repeated_CharInfs_codec);
				break;
			}
		}
	}
}
