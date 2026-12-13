using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaDataSectionNtf : IMessage<UnrealSeaDataSectionNtf>, IMessage, IEquatable<UnrealSeaDataSectionNtf>, IDeepCloneable<UnrealSeaDataSectionNtf>
{
	private static readonly MessageParser<UnrealSeaDataSectionNtf> _parser = new MessageParser<UnrealSeaDataSectionNtf>(() => new UnrealSeaDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int CompletedLevelIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_CompletedLevelIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> CompletedLevelIds_ = new RepeatedField<int>();

	public const int CompletedDialogSectionIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedDialogSectionIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedDialogSectionIds_ = new RepeatedField<int>();

	public const int ReceivedStarRewardIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ReceivedStarRewardIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ReceivedStarRewardIds_ = new RepeatedField<int>();

	public const int CompletedTreasureBoxSectionIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CompletedTreasureBoxSectionIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CompletedTreasureBoxSectionIds_ = new RepeatedField<int>();

	public const int CompletedNewsIdsFieldNumber = 5;

	private static readonly MapField<int, bool>.Codec _map_CompletedNewsIds_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 42u);

	private readonly MapField<int, bool> CompletedNewsIds_ = new MapField<int, bool>();

	public const int CompletedActionIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_CompletedActionIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> CompletedActionIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(34);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedLevelIds => CompletedLevelIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedDialogSectionIds => CompletedDialogSectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedStarRewardIds => ReceivedStarRewardIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedTreasureBoxSectionIds => CompletedTreasureBoxSectionIds_;

	[DebuggerNonUserCode]
	public MapField<int, bool> CompletedNewsIds => CompletedNewsIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedActionIds => CompletedActionIds_;

	[DebuggerNonUserCode]
	public UnrealSeaDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaDataSectionNtf(UnrealSeaDataSectionNtf _1)
		: this()
	{
		CompletedLevelIds_ = _1.CompletedLevelIds_.Clone();
		CompletedDialogSectionIds_ = _1.CompletedDialogSectionIds_.Clone();
		ReceivedStarRewardIds_ = _1.ReceivedStarRewardIds_.Clone();
		CompletedTreasureBoxSectionIds_ = _1.CompletedTreasureBoxSectionIds_.Clone();
		CompletedNewsIds_ = _1.CompletedNewsIds_.Clone();
		CompletedActionIds_ = _1.CompletedActionIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaDataSectionNtf Clone()
	{
		return new UnrealSeaDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CompletedLevelIds_.Equals(_1.CompletedLevelIds_))
		{
			return false;
		}
		if (!CompletedDialogSectionIds_.Equals(_1.CompletedDialogSectionIds_))
		{
			return false;
		}
		if (!ReceivedStarRewardIds_.Equals(_1.ReceivedStarRewardIds_))
		{
			return false;
		}
		if (!CompletedTreasureBoxSectionIds_.Equals(_1.CompletedTreasureBoxSectionIds_))
		{
			return false;
		}
		if (!CompletedNewsIds.Equals(_1.CompletedNewsIds))
		{
			return false;
		}
		if (!CompletedActionIds_.Equals(_1.CompletedActionIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CompletedLevelIds_.GetHashCode();
		num ^= CompletedDialogSectionIds_.GetHashCode();
		num ^= ReceivedStarRewardIds_.GetHashCode();
		num ^= CompletedTreasureBoxSectionIds_.GetHashCode();
		num ^= CompletedNewsIds.GetHashCode();
		num ^= CompletedActionIds_.GetHashCode();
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
		CompletedLevelIds_.WriteTo(_1, _repeated_CompletedLevelIds_codec);
		CompletedDialogSectionIds_.WriteTo(_1, _repeated_CompletedDialogSectionIds_codec);
		ReceivedStarRewardIds_.WriteTo(_1, _repeated_ReceivedStarRewardIds_codec);
		CompletedTreasureBoxSectionIds_.WriteTo(_1, _repeated_CompletedTreasureBoxSectionIds_codec);
		CompletedNewsIds_.WriteTo(_1, _map_CompletedNewsIds_codec);
		CompletedActionIds_.WriteTo(_1, _repeated_CompletedActionIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CompletedLevelIds_.CalculateSize(_repeated_CompletedLevelIds_codec);
		num += CompletedDialogSectionIds_.CalculateSize(_repeated_CompletedDialogSectionIds_codec);
		num += ReceivedStarRewardIds_.CalculateSize(_repeated_ReceivedStarRewardIds_codec);
		num += CompletedTreasureBoxSectionIds_.CalculateSize(_repeated_CompletedTreasureBoxSectionIds_codec);
		num += CompletedNewsIds_.CalculateSize(_map_CompletedNewsIds_codec);
		num += CompletedActionIds_.CalculateSize(_repeated_CompletedActionIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaDataSectionNtf _1)
	{
		if (_1 != null)
		{
			CompletedLevelIds_.Add(_1.CompletedLevelIds_);
			CompletedDialogSectionIds_.Add(_1.CompletedDialogSectionIds_);
			ReceivedStarRewardIds_.Add(_1.ReceivedStarRewardIds_);
			CompletedTreasureBoxSectionIds_.Add(_1.CompletedTreasureBoxSectionIds_);
			CompletedNewsIds_.Add(_1.CompletedNewsIds_);
			CompletedActionIds_.Add(_1.CompletedActionIds_);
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
				CompletedLevelIds_.AddEntriesFrom(_1, _repeated_CompletedLevelIds_codec);
				break;
			case 16u:
			case 18u:
				CompletedDialogSectionIds_.AddEntriesFrom(_1, _repeated_CompletedDialogSectionIds_codec);
				break;
			case 24u:
			case 26u:
				ReceivedStarRewardIds_.AddEntriesFrom(_1, _repeated_ReceivedStarRewardIds_codec);
				break;
			case 32u:
			case 34u:
				CompletedTreasureBoxSectionIds_.AddEntriesFrom(_1, _repeated_CompletedTreasureBoxSectionIds_codec);
				break;
			case 42u:
				CompletedNewsIds_.AddEntriesFrom(_1, _map_CompletedNewsIds_codec);
				break;
			case 48u:
			case 50u:
				CompletedActionIds_.AddEntriesFrom(_1, _repeated_CompletedActionIds_codec);
				break;
			}
		}
	}
}
