using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaAchieveInfo : IMessage<ProPeakArenaAchieveInfo>, IMessage, IEquatable<ProPeakArenaAchieveInfo>, IDeepCloneable<ProPeakArenaAchieveInfo>
{
	private static readonly MessageParser<ProPeakArenaAchieveInfo> _parser = new MessageParser<ProPeakArenaAchieveInfo>(() => new ProPeakArenaAchieveInfo());

	private UnknownFieldSet _unknownFields;

	public const int UnlockAchIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_UnlockAchIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> UnlockAchIds_ = new RepeatedField<int>();

	public const int AchieveTagIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_AchieveTagIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> AchieveTagIds_ = new RepeatedField<int>();

	public const int GradeDatInfosFieldNumber = 3;

	private static readonly MapField<int, ProPeakArenaAchieveGradeDataInfo>.Codec _map_GradeDatInfos_codec = new MapField<int, ProPeakArenaAchieveGradeDataInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProPeakArenaAchieveGradeDataInfo.Parser), 26u);

	private readonly MapField<int, ProPeakArenaAchieveGradeDataInfo> GradeDatInfos_ = new MapField<int, ProPeakArenaAchieveGradeDataInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaAchieveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(76);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockAchIds => UnlockAchIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchieveTagIds => AchieveTagIds_;

	[DebuggerNonUserCode]
	public MapField<int, ProPeakArenaAchieveGradeDataInfo> GradeDatInfos => GradeDatInfos_;

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveInfo(ProPeakArenaAchieveInfo p1)
		: this()
	{
		UnlockAchIds_ = p1.UnlockAchIds_.Clone();
		AchieveTagIds_ = p1.AchieveTagIds_.Clone();
		GradeDatInfos_ = p1.GradeDatInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaAchieveInfo Clone()
	{
		return new ProPeakArenaAchieveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaAchieveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaAchieveInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!UnlockAchIds_.Equals(p1.UnlockAchIds_))
		{
			return false;
		}
		if (!AchieveTagIds_.Equals(p1.AchieveTagIds_))
		{
			return false;
		}
		if (!GradeDatInfos.Equals(p1.GradeDatInfos))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UnlockAchIds_.GetHashCode();
		num ^= AchieveTagIds_.GetHashCode();
		num ^= GradeDatInfos.GetHashCode();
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
		UnlockAchIds_.WriteTo(p1, _repeated_UnlockAchIds_codec);
		AchieveTagIds_.WriteTo(p1, _repeated_AchieveTagIds_codec);
		GradeDatInfos_.WriteTo(p1, _map_GradeDatInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += UnlockAchIds_.CalculateSize(_repeated_UnlockAchIds_codec);
		num += AchieveTagIds_.CalculateSize(_repeated_AchieveTagIds_codec);
		num += GradeDatInfos_.CalculateSize(_map_GradeDatInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaAchieveInfo p1)
	{
		if (p1 != null)
		{
			UnlockAchIds_.Add(p1.UnlockAchIds_);
			AchieveTagIds_.Add(p1.AchieveTagIds_);
			GradeDatInfos_.Add(p1.GradeDatInfos_);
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
				UnlockAchIds_.AddEntriesFrom(p1, _repeated_UnlockAchIds_codec);
				break;
			case 16u:
			case 18u:
				AchieveTagIds_.AddEntriesFrom(p1, _repeated_AchieveTagIds_codec);
				break;
			case 26u:
				GradeDatInfos_.AddEntriesFrom(p1, _map_GradeDatInfos_codec);
				break;
			}
		}
	}
}
