using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameSeasonRedisInfo : IMessage<ProBotGameSeasonRedisInfo>, IMessage, IEquatable<ProBotGameSeasonRedisInfo>, IDeepCloneable<ProBotGameSeasonRedisInfo>
{
	private static readonly MessageParser<ProBotGameSeasonRedisInfo> _parser = new MessageParser<ProBotGameSeasonRedisInfo>(() => new ProBotGameSeasonRedisInfo());

	private UnknownFieldSet _unknownFields;

	public const int GlobalMissionInfsFieldNumber = 1;

	private static readonly MapField<int, ProBotGameMissionRedisInfo>.Codec _map_GlobalMissionInfs_codec = new MapField<int, ProBotGameMissionRedisInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProBotGameMissionRedisInfo.Parser), 10u);

	private readonly MapField<int, ProBotGameMissionRedisInfo> GlobalMissionInfs_ = new MapField<int, ProBotGameMissionRedisInfo>();

	public const int BattleMissionInfosFieldNumber = 2;

	private static readonly MapField<int, ProBotGameBattleMissionRedisInfo>.Codec _map_BattleMissionInfos_codec = new MapField<int, ProBotGameBattleMissionRedisInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProBotGameBattleMissionRedisInfo.Parser), 18u);

	private readonly MapField<int, ProBotGameBattleMissionRedisInfo> BattleMissionInfos_ = new MapField<int, ProBotGameBattleMissionRedisInfo>();

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int TotalBotPointsFieldNumber = 4;

	private int TotalBotPoints_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameSeasonRedisInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ProBotGameMissionRedisInfo> GlobalMissionInfs => GlobalMissionInfs_;

	[DebuggerNonUserCode]
	public MapField<int, ProBotGameBattleMissionRedisInfo> BattleMissionInfos => BattleMissionInfos_;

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
	public int TotalBotPoints
	{
		get
		{
			return TotalBotPoints_;
		}
		set
		{
			TotalBotPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameSeasonRedisInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameSeasonRedisInfo(ProBotGameSeasonRedisInfo _1)
		: this()
	{
		GlobalMissionInfs_ = _1.GlobalMissionInfs_.Clone();
		BattleMissionInfos_ = _1.BattleMissionInfos_.Clone();
		EntryId_ = _1.EntryId_;
		TotalBotPoints_ = _1.TotalBotPoints_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameSeasonRedisInfo Clone()
	{
		return new ProBotGameSeasonRedisInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameSeasonRedisInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameSeasonRedisInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!GlobalMissionInfs.Equals(_1.GlobalMissionInfs))
		{
			return false;
		}
		if (!BattleMissionInfos.Equals(_1.BattleMissionInfos))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (TotalBotPoints != _1.TotalBotPoints)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GlobalMissionInfs.GetHashCode();
		num ^= BattleMissionInfos.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (TotalBotPoints != 0)
		{
			num ^= TotalBotPoints.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		GlobalMissionInfs_.WriteTo(_1, _map_GlobalMissionInfs_codec);
		BattleMissionInfos_.WriteTo(_1, _map_BattleMissionInfos_codec);
		if (EntryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EntryId);
		}
		if (TotalBotPoints != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TotalBotPoints);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GlobalMissionInfs_.CalculateSize(_map_GlobalMissionInfs_codec);
		num += BattleMissionInfos_.CalculateSize(_map_BattleMissionInfos_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (TotalBotPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalBotPoints);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameSeasonRedisInfo _1)
	{
		if (_1 != null)
		{
			GlobalMissionInfs_.Add(_1.GlobalMissionInfs_);
			BattleMissionInfos_.Add(_1.BattleMissionInfos_);
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.TotalBotPoints != 0)
			{
				TotalBotPoints = _1.TotalBotPoints;
			}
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
			case 10u:
				GlobalMissionInfs_.AddEntriesFrom(_1, _map_GlobalMissionInfs_codec);
				break;
			case 18u:
				BattleMissionInfos_.AddEntriesFrom(_1, _map_BattleMissionInfos_codec);
				break;
			case 24u:
				EntryId = _1.ReadInt32();
				break;
			case 32u:
				TotalBotPoints = _1.ReadInt32();
				break;
			}
		}
	}
}
