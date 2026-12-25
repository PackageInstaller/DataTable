using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomQueryAck : IMessage<PVPLobbyRoomQueryAck>, IMessage, IEquatable<PVPLobbyRoomQueryAck>, IDeepCloneable<PVPLobbyRoomQueryAck>
{
	private static readonly MessageParser<PVPLobbyRoomQueryAck> _parser = new MessageParser<PVPLobbyRoomQueryAck>(() => new PVPLobbyRoomQueryAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoomIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RoomIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> RoomIds_ = new RepeatedField<int>();

	public const int BattleModesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BattleModes_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> BattleModes_ = new RepeatedField<int>();

	public const int RoomInfosFieldNumber = 6;

	private static readonly FieldCodec<ProPVPLobbyRoomBaseInfo> _repeated_RoomInfos_codec = FieldCodec.ForMessage(50u, ProPVPLobbyRoomBaseInfo.Parser);

	private readonly RepeatedField<ProPVPLobbyRoomBaseInfo> RoomInfos_ = new RepeatedField<ProPVPLobbyRoomBaseInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomQueryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(17);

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
	public RepeatedField<int> RoomIds => RoomIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleModes => BattleModes_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPVPLobbyRoomBaseInfo> RoomInfos => RoomInfos_;

	[DebuggerNonUserCode]
	public PVPLobbyRoomQueryAck()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomQueryAck(PVPLobbyRoomQueryAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RoomIds_ = p1.RoomIds_.Clone();
		BattleModes_ = p1.BattleModes_.Clone();
		RoomInfos_ = p1.RoomInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomQueryAck Clone()
	{
		return new PVPLobbyRoomQueryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyRoomQueryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomQueryAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!RoomIds_.Equals(p1.RoomIds_))
		{
			return false;
		}
		if (!BattleModes_.Equals(p1.BattleModes_))
		{
			return false;
		}
		if (!RoomInfos_.Equals(p1.RoomInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= RoomIds_.GetHashCode();
		num ^= BattleModes_.GetHashCode();
		num ^= RoomInfos_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		RoomIds_.WriteTo(p1, _repeated_RoomIds_codec);
		BattleModes_.WriteTo(p1, _repeated_BattleModes_codec);
		RoomInfos_.WriteTo(p1, _repeated_RoomInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += RoomIds_.CalculateSize(_repeated_RoomIds_codec);
		num += BattleModes_.CalculateSize(_repeated_BattleModes_codec);
		num += RoomInfos_.CalculateSize(_repeated_RoomInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomQueryAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			RoomIds_.Add(p1.RoomIds_);
			BattleModes_.Add(p1.BattleModes_);
			RoomInfos_.Add(p1.RoomInfos_);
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
				Result = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				RoomIds_.AddEntriesFrom(p1, _repeated_RoomIds_codec);
				break;
			case 40u:
			case 42u:
				BattleModes_.AddEntriesFrom(p1, _repeated_BattleModes_codec);
				break;
			case 50u:
				RoomInfos_.AddEntriesFrom(p1, _repeated_RoomInfos_codec);
				break;
			}
		}
	}
}
