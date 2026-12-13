using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PVPLobbyTeamBoxSetAck : IMessage<PVPLobbyTeamBoxSetAck>, IMessage, IEquatable<PVPLobbyTeamBoxSetAck>, IDeepCloneable<PVPLobbyTeamBoxSetAck>
{
	private static readonly MessageParser<PVPLobbyTeamBoxSetAck> _parser = new MessageParser<PVPLobbyTeamBoxSetAck>(() => new PVPLobbyTeamBoxSetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TeamIdFieldNumber = 2;

	private int TeamId_;

	public const int CharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	public const int SelectedReInforceIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SelectedReInforceIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> SelectedReInforceIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PVPLobbyTeamBoxSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PVPLobbyReflection.Descriptor.MessageTypes.get_Item(15);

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
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SelectedReInforceIds => SelectedReInforceIds_;

	[DebuggerNonUserCode]
	public PVPLobbyTeamBoxSetAck()
	{
	}

	[DebuggerNonUserCode]
	public PVPLobbyTeamBoxSetAck(PVPLobbyTeamBoxSetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TeamId_ = _1.TeamId_;
		CharIds_ = _1.CharIds_.Clone();
		SelectedReInforceIds_ = _1.SelectedReInforceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyTeamBoxSetAck Clone()
	{
		return new PVPLobbyTeamBoxSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PVPLobbyTeamBoxSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyTeamBoxSetAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (TeamId != _1.TeamId)
		{
			return false;
		}
		if (!CharIds_.Equals(_1.CharIds_))
		{
			return false;
		}
		if (!SelectedReInforceIds_.Equals(_1.SelectedReInforceIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		num ^= CharIds_.GetHashCode();
		num ^= SelectedReInforceIds_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TeamId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TeamId);
		}
		CharIds_.WriteTo(_1, _repeated_CharIds_codec);
		SelectedReInforceIds_.WriteTo(_1, _repeated_SelectedReInforceIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		num += SelectedReInforceIds_.CalculateSize(_repeated_SelectedReInforceIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PVPLobbyTeamBoxSetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.TeamId != 0)
			{
				TeamId = _1.TeamId;
			}
			CharIds_.Add(_1.CharIds_);
			SelectedReInforceIds_.Add(_1.SelectedReInforceIds_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				TeamId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CharIds_.AddEntriesFrom(_1, _repeated_CharIds_codec);
				break;
			case 32u:
			case 34u:
				SelectedReInforceIds_.AddEntriesFrom(_1, _repeated_SelectedReInforceIds_codec);
				break;
			}
		}
	}
}
