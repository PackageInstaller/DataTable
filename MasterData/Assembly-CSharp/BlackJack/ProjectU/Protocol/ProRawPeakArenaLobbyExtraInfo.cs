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
	public ProRawPeakArenaLobbyExtraInfo(ProRawPeakArenaLobbyExtraInfo _1)
		: this()
	{
		SelfPlayerBox_ = _1.SelfPlayerBox_.Clone();
		AchieveTagIds_ = _1.AchieveTagIds_.Clone();
		Grade_ = _1.Grade_;
		IgnoreCharIds_ = _1.IgnoreCharIds_.Clone();
		Score_ = _1.Score_;
		Star_ = _1.Star_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawPeakArenaLobbyExtraInfo Clone()
	{
		return new ProRawPeakArenaLobbyExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawPeakArenaLobbyExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawPeakArenaLobbyExtraInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SelfPlayerBox_.Equals(_1.SelfPlayerBox_))
		{
			return false;
		}
		if (!AchieveTagIds_.Equals(_1.AchieveTagIds_))
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (!IgnoreCharIds_.Equals(_1.IgnoreCharIds_))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (Star != _1.Star)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		SelfPlayerBox_.WriteTo(_1, _repeated_SelfPlayerBox_codec);
		AchieveTagIds_.WriteTo(_1, _repeated_AchieveTagIds_codec);
		if (Grade != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Grade);
		}
		IgnoreCharIds_.WriteTo(_1, _repeated_IgnoreCharIds_codec);
		if (Score != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Score);
		}
		if (Star != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Star);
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
	public void MergeFrom(ProRawPeakArenaLobbyExtraInfo _1)
	{
		if (_1 != null)
		{
			SelfPlayerBox_.Add(_1.SelfPlayerBox_);
			AchieveTagIds_.Add(_1.AchieveTagIds_);
			if (_1.Grade != 0)
			{
				Grade = _1.Grade;
			}
			IgnoreCharIds_.Add(_1.IgnoreCharIds_);
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			if (_1.Star != 0)
			{
				Star = _1.Star;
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
				SelfPlayerBox_.AddEntriesFrom(_1, _repeated_SelfPlayerBox_codec);
				break;
			case 16u:
			case 18u:
				AchieveTagIds_.AddEntriesFrom(_1, _repeated_AchieveTagIds_codec);
				break;
			case 24u:
				Grade = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				IgnoreCharIds_.AddEntriesFrom(_1, _repeated_IgnoreCharIds_codec);
				break;
			case 40u:
				Score = _1.ReadInt32();
				break;
			case 48u:
				Star = _1.ReadInt32();
				break;
			}
		}
	}
}
