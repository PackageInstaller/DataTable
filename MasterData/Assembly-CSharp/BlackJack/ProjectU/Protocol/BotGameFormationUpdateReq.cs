using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameFormationUpdateReq : IMessage<BotGameFormationUpdateReq>, IMessage, IEquatable<BotGameFormationUpdateReq>, IDeepCloneable<BotGameFormationUpdateReq>
{
	private static readonly MessageParser<BotGameFormationUpdateReq> _parser = new MessageParser<BotGameFormationUpdateReq>(() => new BotGameFormationUpdateReq());

	private UnknownFieldSet _unknownFields;

	public const int FormationIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FormationIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FormationIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameFormationUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationIds => FormationIds_;

	[DebuggerNonUserCode]
	public BotGameFormationUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateReq(BotGameFormationUpdateReq _1)
		: this()
	{
		FormationIds_ = _1.FormationIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateReq Clone()
	{
		return new BotGameFormationUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameFormationUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameFormationUpdateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!FormationIds_.Equals(_1.FormationIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FormationIds_.GetHashCode();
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
		FormationIds_.WriteTo(_1, _repeated_FormationIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FormationIds_.CalculateSize(_repeated_FormationIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameFormationUpdateReq _1)
	{
		if (_1 != null)
		{
			FormationIds_.Add(_1.FormationIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 16 && num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				FormationIds_.AddEntriesFrom(_1, _repeated_FormationIds_codec);
			}
		}
	}
}
