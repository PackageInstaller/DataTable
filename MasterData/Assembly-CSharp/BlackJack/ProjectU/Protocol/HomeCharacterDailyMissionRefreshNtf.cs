using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeCharacterDailyMissionRefreshNtf : IMessage<HomeCharacterDailyMissionRefreshNtf>, IMessage, IEquatable<HomeCharacterDailyMissionRefreshNtf>, IDeepCloneable<HomeCharacterDailyMissionRefreshNtf>
{
	private static readonly MessageParser<HomeCharacterDailyMissionRefreshNtf> _parser = new MessageParser<HomeCharacterDailyMissionRefreshNtf>(() => new HomeCharacterDailyMissionRefreshNtf());

	private UnknownFieldSet _unknownFields;

	public const int RefreshInfosFieldNumber = 1;

	private static readonly FieldCodec<ProHomeCharacterDailyMissionRefreshInfo> _repeated_RefreshInfos_codec = FieldCodec.ForMessage(10u, ProHomeCharacterDailyMissionRefreshInfo.Parser);

	private readonly RepeatedField<ProHomeCharacterDailyMissionRefreshInfo> RefreshInfos_ = new RepeatedField<ProHomeCharacterDailyMissionRefreshInfo>();

	public const int ForceUpdateInfosFieldNumber = 2;

	private static readonly FieldCodec<ProHomeCharacterDailyMissionUpdateInfo> _repeated_ForceUpdateInfos_codec = FieldCodec.ForMessage(18u, ProHomeCharacterDailyMissionUpdateInfo.Parser);

	private readonly RepeatedField<ProHomeCharacterDailyMissionUpdateInfo> ForceUpdateInfos_ = new RepeatedField<ProHomeCharacterDailyMissionUpdateInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeCharacterDailyMissionRefreshNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(66);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeCharacterDailyMissionRefreshInfo> RefreshInfos => RefreshInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHomeCharacterDailyMissionUpdateInfo> ForceUpdateInfos => ForceUpdateInfos_;

	[DebuggerNonUserCode]
	public HomeCharacterDailyMissionRefreshNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeCharacterDailyMissionRefreshNtf(HomeCharacterDailyMissionRefreshNtf _1)
		: this()
	{
		RefreshInfos_ = _1.RefreshInfos_.Clone();
		ForceUpdateInfos_ = _1.ForceUpdateInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeCharacterDailyMissionRefreshNtf Clone()
	{
		return new HomeCharacterDailyMissionRefreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeCharacterDailyMissionRefreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeCharacterDailyMissionRefreshNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!RefreshInfos_.Equals(_1.RefreshInfos_))
		{
			return false;
		}
		if (!ForceUpdateInfos_.Equals(_1.ForceUpdateInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= RefreshInfos_.GetHashCode();
		num ^= ForceUpdateInfos_.GetHashCode();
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
		RefreshInfos_.WriteTo(_1, _repeated_RefreshInfos_codec);
		ForceUpdateInfos_.WriteTo(_1, _repeated_ForceUpdateInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += RefreshInfos_.CalculateSize(_repeated_RefreshInfos_codec);
		num += ForceUpdateInfos_.CalculateSize(_repeated_ForceUpdateInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeCharacterDailyMissionRefreshNtf _1)
	{
		if (_1 != null)
		{
			RefreshInfos_.Add(_1.RefreshInfos_);
			ForceUpdateInfos_.Add(_1.ForceUpdateInfos_);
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
				RefreshInfos_.AddEntriesFrom(_1, _repeated_RefreshInfos_codec);
				break;
			case 18u:
				ForceUpdateInfos_.AddEntriesFrom(_1, _repeated_ForceUpdateInfos_codec);
				break;
			}
		}
	}
}
