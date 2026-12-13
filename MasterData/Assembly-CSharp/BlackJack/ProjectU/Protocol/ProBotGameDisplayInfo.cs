using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameDisplayInfo : IMessage<ProBotGameDisplayInfo>, IMessage, IEquatable<ProBotGameDisplayInfo>, IDeepCloneable<ProBotGameDisplayInfo>
{
	private static readonly MessageParser<ProBotGameDisplayInfo> _parser = new MessageParser<ProBotGameDisplayInfo>(() => new ProBotGameDisplayInfo());

	private UnknownFieldSet _unknownFields;

	public const int MissionTitlesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_MissionTitles_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> MissionTitles_ = new RepeatedField<int>();

	public const int JoinModeInfosFieldNumber = 2;

	private static readonly MapField<int, ProBotGameJoinModeInfo>.Codec _map_JoinModeInfos_codec = new MapField<int, ProBotGameJoinModeInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProBotGameJoinModeInfo.Parser), 18u);

	private readonly MapField<int, ProBotGameJoinModeInfo> JoinModeInfos_ = new MapField<int, ProBotGameJoinModeInfo>();

	public const int FormationPosInfosFieldNumber = 3;

	private static readonly FieldCodec<ProCharSimplestInfo> _repeated_FormationPosInfos_codec = FieldCodec.ForMessage(26u, ProCharSimplestInfo.Parser);

	private readonly RepeatedField<ProCharSimplestInfo> FormationPosInfos_ = new RepeatedField<ProCharSimplestInfo>();

	public const int UserIdFieldNumber = 4;

	private string UserId_ = "";

	public const int JoinModeWeightFieldNumber = 5;

	private int JoinModeWeight_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameDisplayInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionTitles => MissionTitles_;

	[DebuggerNonUserCode]
	public MapField<int, ProBotGameJoinModeInfo> JoinModeInfos => JoinModeInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimplestInfo> FormationPosInfos => FormationPosInfos_;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int JoinModeWeight
	{
		get
		{
			return JoinModeWeight_;
		}
		set
		{
			JoinModeWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo(ProBotGameDisplayInfo _1)
		: this()
	{
		MissionTitles_ = _1.MissionTitles_.Clone();
		JoinModeInfos_ = _1.JoinModeInfos_.Clone();
		FormationPosInfos_ = _1.FormationPosInfos_.Clone();
		UserId_ = _1.UserId_;
		JoinModeWeight_ = _1.JoinModeWeight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo Clone()
	{
		return new ProBotGameDisplayInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameDisplayInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameDisplayInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!MissionTitles_.Equals(_1.MissionTitles_))
		{
			return false;
		}
		if (!JoinModeInfos.Equals(_1.JoinModeInfos))
		{
			return false;
		}
		if (!FormationPosInfos_.Equals(_1.FormationPosInfos_))
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (JoinModeWeight != _1.JoinModeWeight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MissionTitles_.GetHashCode();
		num ^= JoinModeInfos.GetHashCode();
		num ^= FormationPosInfos_.GetHashCode();
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (JoinModeWeight != 0)
		{
			num ^= JoinModeWeight.GetHashCode();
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
		MissionTitles_.WriteTo(_1, _repeated_MissionTitles_codec);
		JoinModeInfos_.WriteTo(_1, _map_JoinModeInfos_codec);
		FormationPosInfos_.WriteTo(_1, _repeated_FormationPosInfos_codec);
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(UserId);
		}
		if (JoinModeWeight != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(JoinModeWeight);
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
		num += MissionTitles_.CalculateSize(_repeated_MissionTitles_codec);
		num += JoinModeInfos_.CalculateSize(_map_JoinModeInfos_codec);
		num += FormationPosInfos_.CalculateSize(_repeated_FormationPosInfos_codec);
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (JoinModeWeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinModeWeight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameDisplayInfo _1)
	{
		if (_1 != null)
		{
			MissionTitles_.Add(_1.MissionTitles_);
			JoinModeInfos_.Add(_1.JoinModeInfos_);
			FormationPosInfos_.Add(_1.FormationPosInfos_);
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.JoinModeWeight != 0)
			{
				JoinModeWeight = _1.JoinModeWeight;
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
			case 8u:
			case 10u:
				MissionTitles_.AddEntriesFrom(_1, _repeated_MissionTitles_codec);
				break;
			case 18u:
				JoinModeInfos_.AddEntriesFrom(_1, _map_JoinModeInfos_codec);
				break;
			case 26u:
				FormationPosInfos_.AddEntriesFrom(_1, _repeated_FormationPosInfos_codec);
				break;
			case 34u:
				UserId = _1.ReadString();
				break;
			case 40u:
				JoinModeWeight = _1.ReadInt32();
				break;
			}
		}
	}
}
