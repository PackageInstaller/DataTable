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
	public PVPLobbyTeamBoxSetAck(PVPLobbyTeamBoxSetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TeamId_ = p1.TeamId_;
		CharIds_ = p1.CharIds_.Clone();
		SelectedReInforceIds_ = p1.SelectedReInforceIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PVPLobbyTeamBoxSetAck Clone()
	{
		return new PVPLobbyTeamBoxSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PVPLobbyTeamBoxSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PVPLobbyTeamBoxSetAck p1)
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
		if (TeamId != p1.TeamId)
		{
			return false;
		}
		if (!CharIds_.Equals(p1.CharIds_))
		{
			return false;
		}
		if (!SelectedReInforceIds_.Equals(p1.SelectedReInforceIds_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TeamId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamId);
		}
		CharIds_.WriteTo(p1, _repeated_CharIds_codec);
		SelectedReInforceIds_.WriteTo(p1, _repeated_SelectedReInforceIds_codec);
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
	public void MergeFrom(PVPLobbyTeamBoxSetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.TeamId != 0)
			{
				TeamId = p1.TeamId;
			}
			CharIds_.Add(p1.CharIds_);
			SelectedReInforceIds_.Add(p1.SelectedReInforceIds_);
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
			case 16u:
				TeamId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
				break;
			case 32u:
			case 34u:
				SelectedReInforceIds_.AddEntriesFrom(p1, _repeated_SelectedReInforceIds_codec);
				break;
			}
		}
	}
}
