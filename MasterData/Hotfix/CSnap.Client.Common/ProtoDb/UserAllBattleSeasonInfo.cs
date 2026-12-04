using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserAllBattleSeasonInfo : IMessage<UserAllBattleSeasonInfo>, IMessage, IEquatable<UserAllBattleSeasonInfo>, IDeepCloneable<UserAllBattleSeasonInfo>
{
	private static readonly MessageParser<UserAllBattleSeasonInfo> _parser = new MessageParser<UserAllBattleSeasonInfo>(() => new UserAllBattleSeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonModeInfosFieldNumber = 1;

	private static readonly FieldCodec<SeasonModeInfo> _repeated_seasonModeInfos_codec = FieldCodec.ForMessage(10u, SeasonModeInfo.Parser);

	private readonly RepeatedField<SeasonModeInfo> seasonModeInfos_ = new RepeatedField<SeasonModeInfo>();

	public const int SeasonSettleInfosFieldNumber = 2;

	private static readonly FieldCodec<SeasonSettleInfo> _repeated_seasonSettleInfos_codec = FieldCodec.ForMessage(18u, SeasonSettleInfo.Parser);

	private readonly RepeatedField<SeasonSettleInfo> seasonSettleInfos_ = new RepeatedField<SeasonSettleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UserAllBattleSeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<SeasonModeInfo> SeasonModeInfos => seasonModeInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<SeasonSettleInfo> SeasonSettleInfos => seasonSettleInfos_;

	[DebuggerNonUserCode]
	public UserAllBattleSeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserAllBattleSeasonInfo(UserAllBattleSeasonInfo other)
		: this()
	{
		seasonModeInfos_ = other.seasonModeInfos_.Clone();
		seasonSettleInfos_ = other.seasonSettleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserAllBattleSeasonInfo Clone()
	{
		return new UserAllBattleSeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserAllBattleSeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserAllBattleSeasonInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!seasonModeInfos_.Equals(other.seasonModeInfos_))
		{
			return false;
		}
		if (!seasonSettleInfos_.Equals(other.seasonSettleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= seasonModeInfos_.GetHashCode();
		num ^= seasonSettleInfos_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		seasonModeInfos_.WriteTo(output, _repeated_seasonModeInfos_codec);
		seasonSettleInfos_.WriteTo(output, _repeated_seasonSettleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += seasonModeInfos_.CalculateSize(_repeated_seasonModeInfos_codec);
		num += seasonSettleInfos_.CalculateSize(_repeated_seasonSettleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserAllBattleSeasonInfo other)
	{
		if (other != null)
		{
			seasonModeInfos_.Add(other.seasonModeInfos_);
			seasonSettleInfos_.Add(other.seasonSettleInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				seasonModeInfos_.AddEntriesFrom(input, _repeated_seasonModeInfos_codec);
				break;
			case 18u:
				seasonSettleInfos_.AddEntriesFrom(input, _repeated_seasonSettleInfos_codec);
				break;
			}
		}
	}
}
