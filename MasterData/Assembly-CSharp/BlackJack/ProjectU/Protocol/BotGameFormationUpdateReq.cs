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

	public const int HiddenCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_HiddenCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> HiddenCharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGameFormationUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationIds => FormationIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HiddenCharIds => HiddenCharIds_;

	[DebuggerNonUserCode]
	public BotGameFormationUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateReq(BotGameFormationUpdateReq p1)
		: this()
	{
		FormationIds_ = p1.FormationIds_.Clone();
		HiddenCharIds_ = p1.HiddenCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameFormationUpdateReq Clone()
	{
		return new BotGameFormationUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameFormationUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameFormationUpdateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!FormationIds_.Equals(p1.FormationIds_))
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
		num ^= FormationIds_.GetHashCode();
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
		FormationIds_.WriteTo(p1, _repeated_FormationIds_codec);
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
		num += FormationIds_.CalculateSize(_repeated_FormationIds_codec);
		num += HiddenCharIds_.CalculateSize(_repeated_HiddenCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameFormationUpdateReq p1)
	{
		if (p1 != null)
		{
			FormationIds_.Add(p1.FormationIds_);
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
			case 16u:
			case 18u:
				FormationIds_.AddEntriesFrom(p1, _repeated_FormationIds_codec);
				break;
			case 24u:
			case 26u:
				HiddenCharIds_.AddEntriesFrom(p1, _repeated_HiddenCharIds_codec);
				break;
			}
		}
	}
}
