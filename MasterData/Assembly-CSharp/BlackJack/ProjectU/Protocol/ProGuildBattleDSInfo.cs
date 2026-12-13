using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleDSInfo : IMessage<ProGuildBattleDSInfo>, IMessage, IEquatable<ProGuildBattleDSInfo>, IDeepCloneable<ProGuildBattleDSInfo>
{
	private static readonly MessageParser<ProGuildBattleDSInfo> _parser = new MessageParser<ProGuildBattleDSInfo>(() => new ProGuildBattleDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattleReportsFieldNumber = 1;

	private static readonly FieldCodec<ProGuildBattleReportInfo> _repeated_BattleReports_codec = FieldCodec.ForMessage(10u, ProGuildBattleReportInfo.Parser);

	private readonly RepeatedField<ProGuildBattleReportInfo> BattleReports_ = new RepeatedField<ProGuildBattleReportInfo>();

	public const int VersionFieldNumber = 2;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildBattleReportInfo> BattleReports => BattleReports_;

	[DebuggerNonUserCode]
	public int Version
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
	public ProGuildBattleDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDSInfo(ProGuildBattleDSInfo _1)
		: this()
	{
		BattleReports_ = _1.BattleReports_.Clone();
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleDSInfo Clone()
	{
		return new ProGuildBattleDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleDSInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!BattleReports_.Equals(_1.BattleReports_))
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BattleReports_.GetHashCode();
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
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
		BattleReports_.WriteTo(_1, _repeated_BattleReports_codec);
		if (Version != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Version);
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
		num += BattleReports_.CalculateSize(_repeated_BattleReports_codec);
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleDSInfo _1)
	{
		if (_1 != null)
		{
			BattleReports_.Add(_1.BattleReports_);
			if (_1.Version != 0)
			{
				Version = _1.Version;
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
				BattleReports_.AddEntriesFrom(_1, _repeated_BattleReports_codec);
				break;
			case 16u:
				Version = _1.ReadInt32();
				break;
			}
		}
	}
}
