using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruCompanionDataSectionNtf : IMessage<JiuruCompanionDataSectionNtf>, IMessage, IEquatable<JiuruCompanionDataSectionNtf>, IDeepCloneable<JiuruCompanionDataSectionNtf>
{
	private static readonly MessageParser<JiuruCompanionDataSectionNtf> _parser = new MessageParser<JiuruCompanionDataSectionNtf>(() => new JiuruCompanionDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int LastDifficultyLevelFieldNumber = 2;

	private int LastDifficultyLevel_;

	public const int FinishedGradesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_FinishedGrades_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> FinishedGrades_ = new RepeatedField<int>();

	public const int UsedEnterInfosFieldNumber = 4;

	private static readonly FieldCodec<ProJiuruCompanionEnterInfo> _repeated_UsedEnterInfos_codec = FieldCodec.ForMessage(34u, ProJiuruCompanionEnterInfo.Parser);

	private readonly RepeatedField<ProJiuruCompanionEnterInfo> UsedEnterInfos_ = new RepeatedField<ProJiuruCompanionEnterInfo>();

	public const int RewardedDifficultiesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RewardedDifficulties_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> RewardedDifficulties_ = new RepeatedField<int>();

	public const int PassedEnterInfosFieldNumber = 6;

	private static readonly FieldCodec<ProJiuruCompanionEnterInfo> _repeated_PassedEnterInfos_codec = FieldCodec.ForMessage(50u, ProJiuruCompanionEnterInfo.Parser);

	private readonly RepeatedField<ProJiuruCompanionEnterInfo> PassedEnterInfos_ = new RepeatedField<ProJiuruCompanionEnterInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<JiuruCompanionDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(80);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LastDifficultyLevel
	{
		get
		{
			return LastDifficultyLevel_;
		}
		set
		{
			LastDifficultyLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedGrades => FinishedGrades_;

	[DebuggerNonUserCode]
	public RepeatedField<ProJiuruCompanionEnterInfo> UsedEnterInfos => UsedEnterInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardedDifficulties => RewardedDifficulties_;

	[DebuggerNonUserCode]
	public RepeatedField<ProJiuruCompanionEnterInfo> PassedEnterInfos => PassedEnterInfos_;

	[DebuggerNonUserCode]
	public JiuruCompanionDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public JiuruCompanionDataSectionNtf(JiuruCompanionDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		LastDifficultyLevel_ = _1.LastDifficultyLevel_;
		FinishedGrades_ = _1.FinishedGrades_.Clone();
		UsedEnterInfos_ = _1.UsedEnterInfos_.Clone();
		RewardedDifficulties_ = _1.RewardedDifficulties_.Clone();
		PassedEnterInfos_ = _1.PassedEnterInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruCompanionDataSectionNtf Clone()
	{
		return new JiuruCompanionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JiuruCompanionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruCompanionDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (LastDifficultyLevel != _1.LastDifficultyLevel)
		{
			return false;
		}
		if (!FinishedGrades_.Equals(_1.FinishedGrades_))
		{
			return false;
		}
		if (!UsedEnterInfos_.Equals(_1.UsedEnterInfos_))
		{
			return false;
		}
		if (!RewardedDifficulties_.Equals(_1.RewardedDifficulties_))
		{
			return false;
		}
		if (!PassedEnterInfos_.Equals(_1.PassedEnterInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (LastDifficultyLevel != 0)
		{
			num ^= LastDifficultyLevel.GetHashCode();
		}
		num ^= FinishedGrades_.GetHashCode();
		num ^= UsedEnterInfos_.GetHashCode();
		num ^= RewardedDifficulties_.GetHashCode();
		num ^= PassedEnterInfos_.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (LastDifficultyLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LastDifficultyLevel);
		}
		FinishedGrades_.WriteTo(_1, _repeated_FinishedGrades_codec);
		UsedEnterInfos_.WriteTo(_1, _repeated_UsedEnterInfos_codec);
		RewardedDifficulties_.WriteTo(_1, _repeated_RewardedDifficulties_codec);
		PassedEnterInfos_.WriteTo(_1, _repeated_PassedEnterInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (LastDifficultyLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastDifficultyLevel);
		}
		num += FinishedGrades_.CalculateSize(_repeated_FinishedGrades_codec);
		num += UsedEnterInfos_.CalculateSize(_repeated_UsedEnterInfos_codec);
		num += RewardedDifficulties_.CalculateSize(_repeated_RewardedDifficulties_codec);
		num += PassedEnterInfos_.CalculateSize(_repeated_PassedEnterInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruCompanionDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.LastDifficultyLevel != 0)
			{
				LastDifficultyLevel = _1.LastDifficultyLevel;
			}
			FinishedGrades_.Add(_1.FinishedGrades_);
			UsedEnterInfos_.Add(_1.UsedEnterInfos_);
			RewardedDifficulties_.Add(_1.RewardedDifficulties_);
			PassedEnterInfos_.Add(_1.PassedEnterInfos_);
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
				Version = _1.ReadUInt32();
				break;
			case 16u:
				LastDifficultyLevel = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				FinishedGrades_.AddEntriesFrom(_1, _repeated_FinishedGrades_codec);
				break;
			case 34u:
				UsedEnterInfos_.AddEntriesFrom(_1, _repeated_UsedEnterInfos_codec);
				break;
			case 40u:
			case 42u:
				RewardedDifficulties_.AddEntriesFrom(_1, _repeated_RewardedDifficulties_codec);
				break;
			case 50u:
				PassedEnterInfos_.AddEntriesFrom(_1, _repeated_PassedEnterInfos_codec);
				break;
			}
		}
	}
}
