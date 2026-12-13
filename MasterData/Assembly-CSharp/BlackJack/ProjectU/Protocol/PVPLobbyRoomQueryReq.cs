using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyRoomQueryReq : IMessage<PVPLobbyRoomQueryReq>, IMessage, IEquatable<PVPLobbyRoomQueryReq>, IDeepCloneable<PVPLobbyRoomQueryReq>
{
	private static readonly MessageParser<PVPLobbyRoomQueryReq> _parser = new MessageParser<PVPLobbyRoomQueryReq>(() => new PVPLobbyRoomQueryReq());

	private UnknownFieldSet _unknownFields;

	public const int RoomIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RoomIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> RoomIds_ = new RepeatedField<int>();

	public const int BattleModesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BattleModes_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> BattleModes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyRoomQueryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoomIds => RoomIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleModes => BattleModes_;

	[DebuggerNonUserCode]
	public PVPLobbyRoomQueryReq()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomQueryReq(PVPLobbyRoomQueryReq _1)
		: this()
	{
		RoomIds_ = _1.RoomIds_.Clone();
		BattleModes_ = _1.BattleModes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyRoomQueryReq Clone()
	{
		return new PVPLobbyRoomQueryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyRoomQueryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyRoomQueryReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!RoomIds_.Equals(_1.RoomIds_))
		{
			return false;
		}
		if (!BattleModes_.Equals(_1.BattleModes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= RoomIds_.GetHashCode();
		num ^= BattleModes_.GetHashCode();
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
		RoomIds_.WriteTo(_1, _repeated_RoomIds_codec);
		BattleModes_.WriteTo(_1, _repeated_BattleModes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += RoomIds_.CalculateSize(_repeated_RoomIds_codec);
		num += BattleModes_.CalculateSize(_repeated_BattleModes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyRoomQueryReq _1)
	{
		if (_1 != null)
		{
			RoomIds_.Add(_1.RoomIds_);
			BattleModes_.Add(_1.BattleModes_);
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
			case 32u:
			case 34u:
				RoomIds_.AddEntriesFrom(_1, _repeated_RoomIds_codec);
				break;
			case 40u:
			case 42u:
				BattleModes_.AddEntriesFrom(_1, _repeated_BattleModes_codec);
				break;
			}
		}
	}
}
