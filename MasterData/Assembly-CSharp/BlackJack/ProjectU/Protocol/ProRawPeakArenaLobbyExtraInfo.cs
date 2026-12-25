using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawPeakArenaLobbyExtraInfo : IMessage<ProRawPeakArenaLobbyExtraInfo>, IMessage, IEquatable<ProRawPeakArenaLobbyExtraInfo>, IDeepCloneable<ProRawPeakArenaLobbyExtraInfo>
{
	private static readonly MessageParser<ProRawPeakArenaLobbyExtraInfo> _parser = new MessageParser<ProRawPeakArenaLobbyExtraInfo>(() => new ProRawPeakArenaLobbyExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int SelfPlayerBoxFieldNumber = 1;

	private static readonly FieldCodec<ProCharInstanceInfo> _repeated_SelfPlayerBox_codec = FieldCodec.ForMessage(10u, ProCharInstanceInfo.Parser);

	private readonly RepeatedField<ProCharInstanceInfo> SelfPlayerBox_ = new RepeatedField<ProCharInstanceInfo>();

	public const int AchieveTagIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_AchieveTagIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> AchieveTagIds_ = new RepeatedField<int>();

	public const int GradeFieldNumber = 3;

	private int Grade_;

	public const int IgnoreCharIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_IgnoreCharIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> IgnoreCharIds_ = new RepeatedField<int>();

	public const int ScoreFieldNumber = 5;

	private int Score_;

	public const int StarFieldNumber = 6;

	private int Star_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawPeakArenaLobbyExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(126);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharInstanceInfo> SelfPlayerBox => SelfPlayerBox_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchieveTagIds => AchieveTagIds_;

	[DebuggerNonUserCode]
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> IgnoreCharIds => IgnoreCharIds_;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawPeakArenaLobbyExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRawPeakArenaLobbyExtraInfo(ProRawPeakArenaLobbyExtraInfo p1)
		: this()
	{
		SelfPlayerBox_ = p1.SelfPlayerBox_.Clone();
		AchieveTagIds_ = p1.AchieveTagIds_.Clone();
		Grade_ = p1.Grade_;
		IgnoreCharIds_ = p1.IgnoreCharIds_.Clone();
		Score_ = p1.Score_;
		Star_ = p1.Star_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawPeakArenaLobbyExtraInfo Clone()
	{
		return new ProRawPeakArenaLobbyExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawPeakArenaLobbyExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawPeakArenaLobbyExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!SelfPlayerBox_.Equals(p1.SelfPlayerBox_))
		{
			return false;
		}
		if (!AchieveTagIds_.Equals(p1.AchieveTagIds_))
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (!IgnoreCharIds_.Equals(p1.IgnoreCharIds_))
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SelfPlayerBox_.GetHashCode();
		num ^= AchieveTagIds_.GetHashCode();
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		num ^= IgnoreCharIds_.GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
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
		SelfPlayerBox_.WriteTo(p1, _repeated_SelfPlayerBox_codec);
		AchieveTagIds_.WriteTo(p1, _repeated_AchieveTagIds_codec);
		if (Grade != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Grade);
		}
		IgnoreCharIds_.WriteTo(p1, _repeated_IgnoreCharIds_codec);
		if (Score != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Score);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Star);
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
		num += SelfPlayerBox_.CalculateSize(_repeated_SelfPlayerBox_codec);
		num += AchieveTagIds_.CalculateSize(_repeated_AchieveTagIds_codec);
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		num += IgnoreCharIds_.CalculateSize(_repeated_IgnoreCharIds_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawPeakArenaLobbyExtraInfo p1)
	{
		if (p1 != null)
		{
			SelfPlayerBox_.Add(p1.SelfPlayerBox_);
			AchieveTagIds_.Add(p1.AchieveTagIds_);
			if (p1.Grade != 0)
			{
				Grade = p1.Grade;
			}
			IgnoreCharIds_.Add(p1.IgnoreCharIds_);
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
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
				SelfPlayerBox_.AddEntriesFrom(p1, _repeated_SelfPlayerBox_codec);
				break;
			case 16u:
			case 18u:
				AchieveTagIds_.AddEntriesFrom(p1, _repeated_AchieveTagIds_codec);
				break;
			case 24u:
				Grade = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				IgnoreCharIds_.AddEntriesFrom(p1, _repeated_IgnoreCharIds_codec);
				break;
			case 40u:
				Score = p1.ReadInt32();
				break;
			case 48u:
				Star = p1.ReadInt32();
				break;
			}
		}
	}
}
