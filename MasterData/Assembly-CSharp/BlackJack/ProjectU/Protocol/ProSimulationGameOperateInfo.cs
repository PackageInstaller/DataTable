using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSimulationGameOperateInfo : IMessage<ProSimulationGameOperateInfo>, IMessage, IEquatable<ProSimulationGameOperateInfo>, IDeepCloneable<ProSimulationGameOperateInfo>
{
	private static readonly MessageParser<ProSimulationGameOperateInfo> _parser = new MessageParser<ProSimulationGameOperateInfo>(() => new ProSimulationGameOperateInfo());

	private UnknownFieldSet _unknownFields;

	public const int ToFameInfoFieldNumber = 1;

	private int ToFameInfo_;

	public const int IncFamePointsFieldNumber = 2;

	private int IncFamePoints_;

	public const int InComeFromFameFieldNumber = 3;

	private int InComeFromFame_;

	public const int GiftInComesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_GiftInComes_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> GiftInComes_ = new RepeatedField<int>();

	public const int NewUnlockActorIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_NewUnlockActorIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> NewUnlockActorIds_ = new RepeatedField<int>();

	public const int NewTuneTitlesFieldNumber = 6;

	private static readonly MapField<int, ProSimulationGameTuneTitleInfo>.Codec _map_NewTuneTitles_codec = new MapField<int, ProSimulationGameTuneTitleInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProSimulationGameTuneTitleInfo.Parser), 50u);

	private readonly MapField<int, ProSimulationGameTuneTitleInfo> NewTuneTitles_ = new MapField<int, ProSimulationGameTuneTitleInfo>();

	public const int CurDaysFieldNumber = 7;

	private int CurDays_;

	public const int NewUnlockCommentIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_NewUnlockCommentIds_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> NewUnlockCommentIds_ = new RepeatedField<int>();

	public const int PlayedTuneTitleIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_PlayedTuneTitleIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> PlayedTuneTitleIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSimulationGameOperateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ToFameInfo
	{
		get
		{
			return ToFameInfo_;
		}
		set
		{
			ToFameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int IncFamePoints
	{
		get
		{
			return IncFamePoints_;
		}
		set
		{
			IncFamePoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InComeFromFame
	{
		get
		{
			return InComeFromFame_;
		}
		set
		{
			InComeFromFame_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GiftInComes => GiftInComes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NewUnlockActorIds => NewUnlockActorIds_;

	[DebuggerNonUserCode]
	public MapField<int, ProSimulationGameTuneTitleInfo> NewTuneTitles => NewTuneTitles_;

	[DebuggerNonUserCode]
	public int CurDays
	{
		get
		{
			return CurDays_;
		}
		set
		{
			CurDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NewUnlockCommentIds => NewUnlockCommentIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PlayedTuneTitleIds => PlayedTuneTitleIds_;

	[DebuggerNonUserCode]
	public ProSimulationGameOperateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSimulationGameOperateInfo(ProSimulationGameOperateInfo _1)
		: this()
	{
		ToFameInfo_ = _1.ToFameInfo_;
		IncFamePoints_ = _1.IncFamePoints_;
		InComeFromFame_ = _1.InComeFromFame_;
		GiftInComes_ = _1.GiftInComes_.Clone();
		NewUnlockActorIds_ = _1.NewUnlockActorIds_.Clone();
		NewTuneTitles_ = _1.NewTuneTitles_.Clone();
		CurDays_ = _1.CurDays_;
		NewUnlockCommentIds_ = _1.NewUnlockCommentIds_.Clone();
		PlayedTuneTitleIds_ = _1.PlayedTuneTitleIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSimulationGameOperateInfo Clone()
	{
		return new ProSimulationGameOperateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSimulationGameOperateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSimulationGameOperateInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ToFameInfo != _1.ToFameInfo)
		{
			return false;
		}
		if (IncFamePoints != _1.IncFamePoints)
		{
			return false;
		}
		if (InComeFromFame != _1.InComeFromFame)
		{
			return false;
		}
		if (!GiftInComes_.Equals(_1.GiftInComes_))
		{
			return false;
		}
		if (!NewUnlockActorIds_.Equals(_1.NewUnlockActorIds_))
		{
			return false;
		}
		if (!NewTuneTitles.Equals(_1.NewTuneTitles))
		{
			return false;
		}
		if (CurDays != _1.CurDays)
		{
			return false;
		}
		if (!NewUnlockCommentIds_.Equals(_1.NewUnlockCommentIds_))
		{
			return false;
		}
		if (!PlayedTuneTitleIds_.Equals(_1.PlayedTuneTitleIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ToFameInfo != 0)
		{
			num ^= ToFameInfo.GetHashCode();
		}
		if (IncFamePoints != 0)
		{
			num ^= IncFamePoints.GetHashCode();
		}
		if (InComeFromFame != 0)
		{
			num ^= InComeFromFame.GetHashCode();
		}
		num ^= GiftInComes_.GetHashCode();
		num ^= NewUnlockActorIds_.GetHashCode();
		num ^= NewTuneTitles.GetHashCode();
		if (CurDays != 0)
		{
			num ^= CurDays.GetHashCode();
		}
		num ^= NewUnlockCommentIds_.GetHashCode();
		num ^= PlayedTuneTitleIds_.GetHashCode();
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
		if (ToFameInfo != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ToFameInfo);
		}
		if (IncFamePoints != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(IncFamePoints);
		}
		if (InComeFromFame != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InComeFromFame);
		}
		GiftInComes_.WriteTo(_1, _repeated_GiftInComes_codec);
		NewUnlockActorIds_.WriteTo(_1, _repeated_NewUnlockActorIds_codec);
		NewTuneTitles_.WriteTo(_1, _map_NewTuneTitles_codec);
		if (CurDays != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CurDays);
		}
		NewUnlockCommentIds_.WriteTo(_1, _repeated_NewUnlockCommentIds_codec);
		PlayedTuneTitleIds_.WriteTo(_1, _repeated_PlayedTuneTitleIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ToFameInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToFameInfo);
		}
		if (IncFamePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncFamePoints);
		}
		if (InComeFromFame != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InComeFromFame);
		}
		num += GiftInComes_.CalculateSize(_repeated_GiftInComes_codec);
		num += NewUnlockActorIds_.CalculateSize(_repeated_NewUnlockActorIds_codec);
		num += NewTuneTitles_.CalculateSize(_map_NewTuneTitles_codec);
		if (CurDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurDays);
		}
		num += NewUnlockCommentIds_.CalculateSize(_repeated_NewUnlockCommentIds_codec);
		num += PlayedTuneTitleIds_.CalculateSize(_repeated_PlayedTuneTitleIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSimulationGameOperateInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ToFameInfo != 0)
			{
				ToFameInfo = _1.ToFameInfo;
			}
			if (_1.IncFamePoints != 0)
			{
				IncFamePoints = _1.IncFamePoints;
			}
			if (_1.InComeFromFame != 0)
			{
				InComeFromFame = _1.InComeFromFame;
			}
			GiftInComes_.Add(_1.GiftInComes_);
			NewUnlockActorIds_.Add(_1.NewUnlockActorIds_);
			NewTuneTitles_.Add(_1.NewTuneTitles_);
			if (_1.CurDays != 0)
			{
				CurDays = _1.CurDays;
			}
			NewUnlockCommentIds_.Add(_1.NewUnlockCommentIds_);
			PlayedTuneTitleIds_.Add(_1.PlayedTuneTitleIds_);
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
				ToFameInfo = _1.ReadInt32();
				break;
			case 16u:
				IncFamePoints = _1.ReadInt32();
				break;
			case 24u:
				InComeFromFame = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				GiftInComes_.AddEntriesFrom(_1, _repeated_GiftInComes_codec);
				break;
			case 40u:
			case 42u:
				NewUnlockActorIds_.AddEntriesFrom(_1, _repeated_NewUnlockActorIds_codec);
				break;
			case 50u:
				NewTuneTitles_.AddEntriesFrom(_1, _map_NewTuneTitles_codec);
				break;
			case 56u:
				CurDays = _1.ReadInt32();
				break;
			case 64u:
			case 66u:
				NewUnlockCommentIds_.AddEntriesFrom(_1, _repeated_NewUnlockCommentIds_codec);
				break;
			case 72u:
			case 74u:
				PlayedTuneTitleIds_.AddEntriesFrom(_1, _repeated_PlayedTuneTitleIds_codec);
				break;
			}
		}
	}
}
