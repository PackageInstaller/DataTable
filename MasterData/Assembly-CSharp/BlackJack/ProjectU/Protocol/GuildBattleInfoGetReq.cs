using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleInfoGetReq : IMessage<GuildBattleInfoGetReq>, IMessage, IEquatable<GuildBattleInfoGetReq>, IDeepCloneable<GuildBattleInfoGetReq>
{
	private static readonly MessageParser<GuildBattleInfoGetReq> _parser = new MessageParser<GuildBattleInfoGetReq>(() => new GuildBattleInfoGetReq());

	private UnknownFieldSet _unknownFields;

	public const int InfoTypesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_InfoTypes_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> InfoTypes_ = new RepeatedField<int>();

	public const int VersionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_Versions_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> Versions_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleInfoGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> InfoTypes => InfoTypes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Versions => Versions_;

	[DebuggerNonUserCode]
	public GuildBattleInfoGetReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleInfoGetReq(GuildBattleInfoGetReq _1)
		: this()
	{
		InfoTypes_ = _1.InfoTypes_.Clone();
		Versions_ = _1.Versions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleInfoGetReq Clone()
	{
		return new GuildBattleInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleInfoGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!InfoTypes_.Equals(_1.InfoTypes_))
		{
			return false;
		}
		if (!Versions_.Equals(_1.Versions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= InfoTypes_.GetHashCode();
		num ^= Versions_.GetHashCode();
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
		InfoTypes_.WriteTo(_1, _repeated_InfoTypes_codec);
		Versions_.WriteTo(_1, _repeated_Versions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += InfoTypes_.CalculateSize(_repeated_InfoTypes_codec);
		num += Versions_.CalculateSize(_repeated_Versions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleInfoGetReq _1)
	{
		if (_1 != null)
		{
			InfoTypes_.Add(_1.InfoTypes_);
			Versions_.Add(_1.Versions_);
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
				InfoTypes_.AddEntriesFrom(_1, _repeated_InfoTypes_codec);
				break;
			case 16u:
			case 18u:
				Versions_.AddEntriesFrom(_1, _repeated_Versions_codec);
				break;
			}
		}
	}
}
