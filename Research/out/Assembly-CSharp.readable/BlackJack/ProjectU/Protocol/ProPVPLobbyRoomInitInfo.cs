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
	public ProPVPLobbyRoomInitInfo(ProPVPLobbyRoomInitInfo p1)
		: this()
	{
		GameInitParams_ = p1.GameInitParams_.Clone();
		IgnoreCharIds_ = p1.IgnoreCharIds_.Clone();
		RoomName_ = p1.RoomName_;
		RoomType_ = p1.RoomType_;
		RoomPwd_ = p1.RoomPwd_;
		DanAtLeast_ = p1.DanAtLeast_;
		BattleSceneId_ = p1.BattleSceneId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomInitInfo Clone()
	{
		return new ProPVPLobbyRoomInitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPVPLobbyRoomInitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPVPLobbyRoomInitInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!GameInitParams.Equals(p1.GameInitParams))
		{
			return false;
		}
		if (!IgnoreCharIds_.Equals(p1.IgnoreCharIds_))
		{
			return false;
		}
		if (RoomName != p1.RoomName)
		{
			return false;
		}
		if (RoomType != p1.RoomType)
		{
			return false;
		}
		if (RoomPwd != p1.RoomPwd)
		{
			return false;
		}
		if (DanAtLeast != p1.DanAtLeast)
		{
			return false;
		}
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		GameInitParams_.WriteTo(p1, _map_GameInitParams_codec);
		IgnoreCharIds_.WriteTo(p1, _repeated_IgnoreCharIds_codec);
		if (RoomName.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(RoomName);
		}
		if (RoomType != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RoomType);
		}
		if (RoomPwd.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(RoomPwd);
		}
		if (DanAtLeast != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DanAtLeast);
		}
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleSceneId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPVPLobbyRoomInitInfo p1)
	{
		if (p1 != null)
		{
			GameInitParams_.Add(p1.GameInitParams_);
			IgnoreCharIds_.Add(p1.IgnoreCharIds_);
			if (p1.RoomName.Length != 0)
			{
				RoomName = p1.RoomName;
			}
			if (p1.RoomType != 0)
			{
				RoomType = p1.RoomType;
			}
			if (p1.RoomPwd.Length != 0)
			{
				RoomPwd = p1.RoomPwd;
			}
			if (p1.DanAtLeast != 0)
			{
				DanAtLeast = p1.DanAtLeast;
			}
			if (p1.BattleSceneId != 0)
			{
				BattleSceneId = p1.BattleSceneId;
			}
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
			case 10u:
				GameInitParams_.AddEntriesFrom(p1, _map_GameInitParams_codec);
				break;
			case 16u:
			case 18u:
				IgnoreCharIds_.AddEntriesFrom(p1, _repeated_IgnoreCharIds_codec);
				break;
			case 26u:
				RoomName = p1.ReadString();
				break;
			case 32u:
				RoomType = p1.ReadInt32();
				break;
			case 42u:
				RoomPwd = p1.ReadString();
				break;
			case 48u:
				DanAtLeast = p1.ReadInt32();
				break;
			case 56u:
				BattleSceneId = p1.ReadInt32();
				break;
			}
		}
	}
}
