using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyBattleStartNtf : IMessage<PVPLobbyBattleStartNtf>, IMessage, IEquatable<PVPLobbyBattleStartNtf>, IDeepCloneable<PVPLobbyBattleStartNtf>
{
	private static readonly MessageParser<PVPLobbyBattleStartNtf> _parser = new MessageParser<PVPLobbyBattleStartNtf>(() => new PVPLobbyBattleStartNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int BattleParamExtsFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_BattleParamExts_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> BattleParamExts_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyBattleStartNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> BattleParamExts => BattleParamExts_;

	[DebuggerNonUserCode]
	public PVPLobbyBattleStartNtf()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyBattleStartNtf(PVPLobbyBattleStartNtf p1)
		: this()
	{
		GameSessionId_ = p1.GameSessionId_;
		BattleParamExts_ = p1.BattleParamExts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyBattleStartNtf Clone()
	{
		return new PVPLobbyBattleStartNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyBattleStartNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyBattleStartNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameSessionId != p1.GameSessionId)
		{
			return false;
		}
		if (!BattleParamExts.Equals(p1.BattleParamExts))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		num ^= BattleParamExts.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(GameSessionId);
		}
		BattleParamExts_.WriteTo(p1, _map_BattleParamExts_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		num += BattleParamExts_.CalculateSize(_map_BattleParamExts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyBattleStartNtf p1)
	{
		if (p1 != null)
		{
			if (p1.GameSessionId != 0L)
			{
				GameSessionId = p1.GameSessionId;
			}
			BattleParamExts_.Add(p1.BattleParamExts_);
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
				GameSessionId = p1.ReadUInt64();
				break;
			case 18u:
				BattleParamExts_.AddEntriesFrom(p1, _map_BattleParamExts_codec);
				break;
			}
		}
	}
}
