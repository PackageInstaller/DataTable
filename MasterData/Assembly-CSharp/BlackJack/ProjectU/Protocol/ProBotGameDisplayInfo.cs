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

	public const int HiddenCharIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_HiddenCharIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> HiddenCharIds_ = new RepeatedField<int>();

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
	public RepeatedField<int> HiddenCharIds => HiddenCharIds_;

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo(ProBotGameDisplayInfo p1)
		: this()
	{
		MissionTitles_ = p1.MissionTitles_.Clone();
		JoinModeInfos_ = p1.JoinModeInfos_.Clone();
		FormationPosInfos_ = p1.FormationPosInfos_.Clone();
		UserId_ = p1.UserId_;
		JoinModeWeight_ = p1.JoinModeWeight_;
		HiddenCharIds_ = p1.HiddenCharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo Clone()
	{
		return new ProBotGameDisplayInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBotGameDisplayInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameDisplayInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!MissionTitles_.Equals(p1.MissionTitles_))
		{
			return false;
		}
		if (!JoinModeInfos.Equals(p1.JoinModeInfos))
		{
			return false;
		}
		if (!FormationPosInfos_.Equals(p1.FormationPosInfos_))
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (JoinModeWeight != p1.JoinModeWeight)
		{
			return false;
		}
		if (!HiddenCharIds_.Equals(p1.HiddenCharIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		num ^= HiddenCharIds_.GetHashCode();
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
		MissionTitles_.WriteTo(p1, _repeated_MissionTitles_codec);
		JoinModeInfos_.WriteTo(p1, _map_JoinModeInfos_codec);
		FormationPosInfos_.WriteTo(p1, _repeated_FormationPosInfos_codec);
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(UserId);
		}
		if (JoinModeWeight != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(JoinModeWeight);
		}
		HiddenCharIds_.WriteTo(p1, _repeated_HiddenCharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += HiddenCharIds_.CalculateSize(_repeated_HiddenCharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameDisplayInfo p1)
	{
		if (p1 != null)
		{
			MissionTitles_.Add(p1.MissionTitles_);
			JoinModeInfos_.Add(p1.JoinModeInfos_);
			FormationPosInfos_.Add(p1.FormationPosInfos_);
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.JoinModeWeight != 0)
			{
				JoinModeWeight = p1.JoinModeWeight;
			}
			HiddenCharIds_.Add(p1.HiddenCharIds_);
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
			case 10u:
				MissionTitles_.AddEntriesFrom(p1, _repeated_MissionTitles_codec);
				break;
			case 18u:
				JoinModeInfos_.AddEntriesFrom(p1, _map_JoinModeInfos_codec);
				break;
			case 26u:
				FormationPosInfos_.AddEntriesFrom(p1, _repeated_FormationPosInfos_codec);
				break;
			case 34u:
				UserId = p1.ReadString();
				break;
			case 40u:
				JoinModeWeight = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				HiddenCharIds_.AddEntriesFrom(p1, _repeated_HiddenCharIds_codec);
				break;
			}
		}
	}
}
