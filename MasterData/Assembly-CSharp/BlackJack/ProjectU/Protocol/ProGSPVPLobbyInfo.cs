using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGSPVPLobbyInfo : IMessage<ProGSPVPLobbyInfo>, IMessage, IEquatable<ProGSPVPLobbyInfo>, IDeepCloneable<ProGSPVPLobbyInfo>
{
	private static readonly MessageParser<ProGSPVPLobbyInfo> _parser = new MessageParser<ProGSPVPLobbyInfo>(() => new ProGSPVPLobbyInfo());

	private UnknownFieldSet _unknownFields;

	public const int CurRoomInfoFieldNumber = 1;

	private ProPVPLobbyRoomBaseInfo CurRoomInfo_;

	public const int TeamBoxInfosFieldNumber = 2;

	private static readonly MapField<int, ProInt32List>.Codec _map_TeamBoxInfos_codec = new MapField<int, ProInt32List>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProInt32List.Parser), 18u);

	private readonly MapField<int, ProInt32List> TeamBoxInfos_ = new MapField<int, ProInt32List>();

	public const int TeamBoxReInforceInfosFieldNumber = 3;

	private static readonly MapField<int, ProInt32List>.Codec _map_TeamBoxReInforceInfos_codec = new MapField<int, ProInt32List>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProInt32List.Parser), 26u);

	private readonly MapField<int, ProInt32List> TeamBoxReInforceInfos_ = new MapField<int, ProInt32List>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGSPVPLobbyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPVPLobbyRoomBaseInfo CurRoomInfo
	{
		get
		{
			return CurRoomInfo_;
		}
		set
		{
			CurRoomInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProInt32List> TeamBoxInfos => TeamBoxInfos_;

	[DebuggerNonUserCode]
	public MapField<int, ProInt32List> TeamBoxReInforceInfos => TeamBoxReInforceInfos_;

	[DebuggerNonUserCode]
	public ProGSPVPLobbyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGSPVPLobbyInfo(ProGSPVPLobbyInfo _1)
		: this()
	{
		CurRoomInfo_ = ((_1.CurRoomInfo_ != null) ? _1.CurRoomInfo_.Clone() : null);
		TeamBoxInfos_ = _1.TeamBoxInfos_.Clone();
		TeamBoxReInforceInfos_ = _1.TeamBoxReInforceInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGSPVPLobbyInfo Clone()
	{
		return new ProGSPVPLobbyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGSPVPLobbyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGSPVPLobbyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(CurRoomInfo, _1.CurRoomInfo))
		{
			return false;
		}
		if (!TeamBoxInfos.Equals(_1.TeamBoxInfos))
		{
			return false;
		}
		if (!TeamBoxReInforceInfos.Equals(_1.TeamBoxReInforceInfos))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CurRoomInfo_ != null)
		{
			num ^= CurRoomInfo.GetHashCode();
		}
		num ^= TeamBoxInfos.GetHashCode();
		num ^= TeamBoxReInforceInfos.GetHashCode();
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
		if (CurRoomInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(CurRoomInfo);
		}
		TeamBoxInfos_.WriteTo(_1, _map_TeamBoxInfos_codec);
		TeamBoxReInforceInfos_.WriteTo(_1, _map_TeamBoxReInforceInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CurRoomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurRoomInfo);
		}
		num += TeamBoxInfos_.CalculateSize(_map_TeamBoxInfos_codec);
		num += TeamBoxReInforceInfos_.CalculateSize(_map_TeamBoxReInforceInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGSPVPLobbyInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.CurRoomInfo_ != null)
		{
			if (CurRoomInfo_ == null)
			{
				CurRoomInfo_ = new ProPVPLobbyRoomBaseInfo();
			}
			CurRoomInfo.MergeFrom(_1.CurRoomInfo);
		}
		TeamBoxInfos_.Add(_1.TeamBoxInfos_);
		TeamBoxReInforceInfos_.Add(_1.TeamBoxReInforceInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (CurRoomInfo_ == null)
				{
					CurRoomInfo_ = new ProPVPLobbyRoomBaseInfo();
				}
				_1.ReadMessage(CurRoomInfo_);
				break;
			case 18u:
				TeamBoxInfos_.AddEntriesFrom(_1, _map_TeamBoxInfos_codec);
				break;
			case 26u:
				TeamBoxReInforceInfos_.AddEntriesFrom(_1, _map_TeamBoxReInforceInfos_codec);
				break;
			}
		}
	}
}
