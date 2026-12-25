using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordBanPickExtraInfo : IMessage<ProBattleRecordBanPickExtraInfo>, IMessage, IEquatable<ProBattleRecordBanPickExtraInfo>, IDeepCloneable<ProBattleRecordBanPickExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordBanPickExtraInfo> _parser = new MessageParser<ProBattleRecordBanPickExtraInfo>(() => new ProBattleRecordBanPickExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlayerCharInfoListFieldNumber = 1;

	private static readonly FieldCodec<ProPlayerBanPickCharInfo> _repeated_PlayerCharInfoList_codec = FieldCodec.ForMessage(10u, ProPlayerBanPickCharInfo.Parser);

	private readonly RepeatedField<ProPlayerBanPickCharInfo> PlayerCharInfoList_ = new RepeatedField<ProPlayerBanPickCharInfo>();

	public const int BanPickCmdListFieldNumber = 2;

	private static readonly FieldCodec<ProBanPickCmd> _repeated_BanPickCmdList_codec = FieldCodec.ForMessage(18u, ProBanPickCmd.Parser);

	private readonly RepeatedField<ProBanPickCmd> BanPickCmdList_ = new RepeatedField<ProBanPickCmd>();

	public const int GradeInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBiPVPGradeInfo> _repeated_GradeInfos_codec = FieldCodec.ForMessage(26u, ProBiPVPGradeInfo.Parser);

	private readonly RepeatedField<ProBiPVPGradeInfo> GradeInfos_ = new RepeatedField<ProBiPVPGradeInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordBanPickExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(50);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerBanPickCharInfo> PlayerCharInfoList => PlayerCharInfoList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBanPickCmd> BanPickCmdList => BanPickCmdList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBiPVPGradeInfo> GradeInfos => GradeInfos_;

	[DebuggerNonUserCode]
	public ProBattleRecordBanPickExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordBanPickExtraInfo(ProBattleRecordBanPickExtraInfo p1)
		: this()
	{
		PlayerCharInfoList_ = p1.PlayerCharInfoList_.Clone();
		BanPickCmdList_ = p1.BanPickCmdList_.Clone();
		GradeInfos_ = p1.GradeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordBanPickExtraInfo Clone()
	{
		return new ProBattleRecordBanPickExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleRecordBanPickExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordBanPickExtraInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PlayerCharInfoList_.Equals(p1.PlayerCharInfoList_))
		{
			return false;
		}
		if (!BanPickCmdList_.Equals(p1.BanPickCmdList_))
		{
			return false;
		}
		if (!GradeInfos_.Equals(p1.GradeInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PlayerCharInfoList_.GetHashCode();
		num ^= BanPickCmdList_.GetHashCode();
		num ^= GradeInfos_.GetHashCode();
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
		PlayerCharInfoList_.WriteTo(p1, _repeated_PlayerCharInfoList_codec);
		BanPickCmdList_.WriteTo(p1, _repeated_BanPickCmdList_codec);
		GradeInfos_.WriteTo(p1, _repeated_GradeInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PlayerCharInfoList_.CalculateSize(_repeated_PlayerCharInfoList_codec);
		num += BanPickCmdList_.CalculateSize(_repeated_BanPickCmdList_codec);
		num += GradeInfos_.CalculateSize(_repeated_GradeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordBanPickExtraInfo p1)
	{
		if (p1 != null)
		{
			PlayerCharInfoList_.Add(p1.PlayerCharInfoList_);
			BanPickCmdList_.Add(p1.BanPickCmdList_);
			GradeInfos_.Add(p1.GradeInfos_);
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
				PlayerCharInfoList_.AddEntriesFrom(p1, _repeated_PlayerCharInfoList_codec);
				break;
			case 18u:
				BanPickCmdList_.AddEntriesFrom(p1, _repeated_BanPickCmdList_codec);
				break;
			case 26u:
				GradeInfos_.AddEntriesFrom(p1, _repeated_GradeInfos_codec);
				break;
			}
		}
	}
}
