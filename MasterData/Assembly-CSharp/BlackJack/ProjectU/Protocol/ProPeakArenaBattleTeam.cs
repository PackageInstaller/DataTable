using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBattleTeam : IMessage<ProPeakArenaBattleTeam>, IMessage, IEquatable<ProPeakArenaBattleTeam>, IDeepCloneable<ProPeakArenaBattleTeam>
{
	private static readonly MessageParser<ProPeakArenaBattleTeam> _parser = new MessageParser<ProPeakArenaBattleTeam>(() => new ProPeakArenaBattleTeam());

	private UnknownFieldSet _unknownFields;

	public const int SelfCharIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_SelfCharIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> SelfCharIds_ = new RepeatedField<int>();

	public const int SelfPreparedCharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_SelfPreparedCharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> SelfPreparedCharIds_ = new RepeatedField<int>();

	public const int PublicBoxCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PublicBoxCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PublicBoxCharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBattleTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(234);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelfCharIds => SelfCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelfPreparedCharIds => SelfPreparedCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PublicBoxCharIds => PublicBoxCharIds_;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleTeam()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleTeam(ProPeakArenaBattleTeam _1)
		: this()
	{
		SelfCharIds_ = _1.SelfCharIds_.Clone();
		SelfPreparedCharIds_ = _1.SelfPreparedCharIds_.Clone();
		PublicBoxCharIds_ = _1.PublicBoxCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleTeam Clone()
	{
		return new ProPeakArenaBattleTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBattleTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleTeam _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SelfCharIds_.Equals(_1.SelfCharIds_))
		{
			return false;
		}
		if (!SelfPreparedCharIds_.Equals(_1.SelfPreparedCharIds_))
		{
			return false;
		}
		if (!PublicBoxCharIds_.Equals(_1.PublicBoxCharIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SelfCharIds_.GetHashCode();
		num ^= SelfPreparedCharIds_.GetHashCode();
		num ^= PublicBoxCharIds_.GetHashCode();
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
		SelfCharIds_.WriteTo(_1, _repeated_SelfCharIds_codec);
		SelfPreparedCharIds_.WriteTo(_1, _repeated_SelfPreparedCharIds_codec);
		PublicBoxCharIds_.WriteTo(_1, _repeated_PublicBoxCharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += SelfCharIds_.CalculateSize(_repeated_SelfCharIds_codec);
		num += SelfPreparedCharIds_.CalculateSize(_repeated_SelfPreparedCharIds_codec);
		num += PublicBoxCharIds_.CalculateSize(_repeated_PublicBoxCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBattleTeam _1)
	{
		if (_1 != null)
		{
			SelfCharIds_.Add(_1.SelfCharIds_);
			SelfPreparedCharIds_.Add(_1.SelfPreparedCharIds_);
			PublicBoxCharIds_.Add(_1.PublicBoxCharIds_);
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
			case 10u:
				SelfCharIds_.AddEntriesFrom(_1, _repeated_SelfCharIds_codec);
				break;
			case 16u:
			case 18u:
				SelfPreparedCharIds_.AddEntriesFrom(_1, _repeated_SelfPreparedCharIds_codec);
				break;
			case 24u:
			case 26u:
				PublicBoxCharIds_.AddEntriesFrom(_1, _repeated_PublicBoxCharIds_codec);
				break;
			}
		}
	}
}
