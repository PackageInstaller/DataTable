using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaDataSectionNtf : IMessage<ArenaDataSectionNtf>, IMessage, IEquatable<ArenaDataSectionNtf>, IDeepCloneable<ArenaDataSectionNtf>
{
	private static readonly MessageParser<ArenaDataSectionNtf> _parser = new MessageParser<ArenaDataSectionNtf>(() => new ArenaDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ArenaPlayerDataFieldNumber = 2;

	private ProArenaPlayerInfo ArenaPlayerData_;

	public const int CurBattleInfoFieldNumber = 3;

	private ProArenaBattleInfo CurBattleInfo_;

	public const int ArenaReportsFieldNumber = 4;

	private static readonly FieldCodec<ProArenaBattleReportInfo> _repeated_ArenaReports_codec = FieldCodec.ForMessage(34u, ProArenaBattleReportInfo.Parser);

	private readonly RepeatedField<ProArenaBattleReportInfo> ArenaReports_ = new RepeatedField<ProArenaBattleReportInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ArenaDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(12);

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
	public ProArenaPlayerInfo ArenaPlayerData
	{
		get
		{
			return ArenaPlayerData_;
		}
		set
		{
			ArenaPlayerData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaBattleInfo CurBattleInfo
	{
		get
		{
			return CurBattleInfo_;
		}
		set
		{
			CurBattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProArenaBattleReportInfo> ArenaReports => ArenaReports_;

	[DebuggerNonUserCode]
	public ArenaDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ArenaDataSectionNtf(ArenaDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		ArenaPlayerData_ = ((_1.ArenaPlayerData_ != null) ? _1.ArenaPlayerData_.Clone() : null);
		CurBattleInfo_ = ((_1.CurBattleInfo_ != null) ? _1.CurBattleInfo_.Clone() : null);
		ArenaReports_ = _1.ArenaReports_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaDataSectionNtf Clone()
	{
		return new ArenaDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaDataSectionNtf _1)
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
		if (!object.Equals(ArenaPlayerData, _1.ArenaPlayerData))
		{
			return false;
		}
		if (!object.Equals(CurBattleInfo, _1.CurBattleInfo))
		{
			return false;
		}
		if (!ArenaReports_.Equals(_1.ArenaReports_))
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
		if (ArenaPlayerData_ != null)
		{
			num ^= ArenaPlayerData.GetHashCode();
		}
		if (CurBattleInfo_ != null)
		{
			num ^= CurBattleInfo.GetHashCode();
		}
		num ^= ArenaReports_.GetHashCode();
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
		if (ArenaPlayerData_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(ArenaPlayerData);
		}
		if (CurBattleInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(CurBattleInfo);
		}
		ArenaReports_.WriteTo(_1, _repeated_ArenaReports_codec);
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
		if (ArenaPlayerData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ArenaPlayerData);
		}
		if (CurBattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurBattleInfo);
		}
		num += ArenaReports_.CalculateSize(_repeated_ArenaReports_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.ArenaPlayerData_ != null)
		{
			if (ArenaPlayerData_ == null)
			{
				ArenaPlayerData_ = new ProArenaPlayerInfo();
			}
			ArenaPlayerData.MergeFrom(_1.ArenaPlayerData);
		}
		if (_1.CurBattleInfo_ != null)
		{
			if (CurBattleInfo_ == null)
			{
				CurBattleInfo_ = new ProArenaBattleInfo();
			}
			CurBattleInfo.MergeFrom(_1.CurBattleInfo);
		}
		ArenaReports_.Add(_1.ArenaReports_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 18u:
				if (ArenaPlayerData_ == null)
				{
					ArenaPlayerData_ = new ProArenaPlayerInfo();
				}
				_1.ReadMessage(ArenaPlayerData_);
				break;
			case 26u:
				if (CurBattleInfo_ == null)
				{
					CurBattleInfo_ = new ProArenaBattleInfo();
				}
				_1.ReadMessage(CurBattleInfo_);
				break;
			case 34u:
				ArenaReports_.AddEntriesFrom(_1, _repeated_ArenaReports_codec);
				break;
			}
		}
	}
}
