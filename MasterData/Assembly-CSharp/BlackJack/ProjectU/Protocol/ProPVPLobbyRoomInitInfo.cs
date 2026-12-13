using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPVPLobbyRoomInitInfo : IMessage<ProPVPLobbyRoomInitInfo>, IMessage, IEquatable<ProPVPLobbyRoomInitInfo>, IDeepCloneable<ProPVPLobbyRoomInitInfo>
{
	private static readonly MessageParser<ProPVPLobbyRoomInitInfo> _parser = new MessageParser<ProPVPLobbyRoomInitInfo>(() => new ProPVPLobbyRoomInitInfo());

	private UnknownFieldSet _unknownFields;

	public const int GameInitParamsFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_GameInitParams_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> GameInitParams_ = new MapField<int, int>();

	public const int IgnoreCharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_IgnoreCharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> IgnoreCharIds_ = new RepeatedField<int>();

	public const int RoomNameFieldNumber = 3;

	private string RoomName_ = "";

	public const int RoomTypeFieldNumber = 4;

	private int RoomType_;

	public const int RoomPwdFieldNumber = 5;

	private string RoomPwd_ = "";

	public const int DanAtLeastFieldNumber = 6;

	private int DanAtLeast_;

	public const int BattleSceneIdFieldNumber = 7;

	private int BattleSceneId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPVPLobbyRoomInitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> GameInitParams => GameInitParams_;

	[DebuggerNonUserCode]
	public RepeatedField<int> IgnoreCharIds => IgnoreCharIds_;

	[DebuggerNonUserCode]
	public string RoomName
	{
		get
		{
			return RoomName_;
		}
		set
		{
			RoomName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int RoomType
	{
		get
		{
			return RoomType_;
		}
		set
		{
			RoomType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string RoomPwd
	{
		get
		{
			return RoomPwd_;
		}
		set
		{
			RoomPwd_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DanAtLeast
	{
		get
		{
			return DanAtLeast_;
		}
		set
		{
			DanAtLeast_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomInitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomInitInfo(ProPVPLobbyRoomInitInfo _1)
		: this()
	{
		GameInitParams_ = _1.GameInitParams_.Clone();
		IgnoreCharIds_ = _1.IgnoreCharIds_.Clone();
		RoomName_ = _1.RoomName_;
		RoomType_ = _1.RoomType_;
		RoomPwd_ = _1.RoomPwd_;
		DanAtLeast_ = _1.DanAtLeast_;
		BattleSceneId_ = _1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomInitInfo Clone()
	{
		return new ProPVPLobbyRoomInitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPVPLobbyRoomInitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomInitInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!GameInitParams.Equals(_1.GameInitParams))
		{
			return false;
		}
		if (!IgnoreCharIds_.Equals(_1.IgnoreCharIds_))
		{
			return false;
		}
		if (RoomName != _1.RoomName)
		{
			return false;
		}
		if (RoomType != _1.RoomType)
		{
			return false;
		}
		if (RoomPwd != _1.RoomPwd)
		{
			return false;
		}
		if (DanAtLeast != _1.DanAtLeast)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GameInitParams.GetHashCode();
		num ^= IgnoreCharIds_.GetHashCode();
		if (RoomName.Length != 0)
		{
			num ^= RoomName.GetHashCode();
		}
		if (RoomType != 0)
		{
			num ^= RoomType.GetHashCode();
		}
		if (RoomPwd.Length != 0)
		{
			num ^= RoomPwd.GetHashCode();
		}
		if (DanAtLeast != 0)
		{
			num ^= DanAtLeast.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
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
		GameInitParams_.WriteTo(_1, _map_GameInitParams_codec);
		IgnoreCharIds_.WriteTo(_1, _repeated_IgnoreCharIds_codec);
		if (RoomName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(RoomName);
		}
		if (RoomType != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoomType);
		}
		if (RoomPwd.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(RoomPwd);
		}
		if (DanAtLeast != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DanAtLeast);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattleSceneId);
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
		num += GameInitParams_.CalculateSize(_map_GameInitParams_codec);
		num += IgnoreCharIds_.CalculateSize(_repeated_IgnoreCharIds_codec);
		if (RoomName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoomName);
		}
		if (RoomType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomType);
		}
		if (RoomPwd.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RoomPwd);
		}
		if (DanAtLeast != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DanAtLeast);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPVPLobbyRoomInitInfo _1)
	{
		if (_1 != null)
		{
			GameInitParams_.Add(_1.GameInitParams_);
			IgnoreCharIds_.Add(_1.IgnoreCharIds_);
			if (_1.RoomName.Length != 0)
			{
				RoomName = _1.RoomName;
			}
			if (_1.RoomType != 0)
			{
				RoomType = _1.RoomType;
			}
			if (_1.RoomPwd.Length != 0)
			{
				RoomPwd = _1.RoomPwd;
			}
			if (_1.DanAtLeast != 0)
			{
				DanAtLeast = _1.DanAtLeast;
			}
			if (_1.BattleSceneId != 0)
			{
				BattleSceneId = _1.BattleSceneId;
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
				GameInitParams_.AddEntriesFrom(_1, _map_GameInitParams_codec);
				break;
			case 16u:
			case 18u:
				IgnoreCharIds_.AddEntriesFrom(_1, _repeated_IgnoreCharIds_codec);
				break;
			case 26u:
				RoomName = _1.ReadString();
				break;
			case 32u:
				RoomType = _1.ReadInt32();
				break;
			case 42u:
				RoomPwd = _1.ReadString();
				break;
			case 48u:
				DanAtLeast = _1.ReadInt32();
				break;
			case 56u:
				BattleSceneId = _1.ReadInt32();
				break;
			}
		}
	}
}
