using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameBottedInfo : IMessage<ProBotGameBottedInfo>, IMessage, IEquatable<ProBotGameBottedInfo>, IDeepCloneable<ProBotGameBottedInfo>
{
	private static readonly MessageParser<ProBotGameBottedInfo> _parser = new MessageParser<ProBotGameBottedInfo>(() => new ProBotGameBottedInfo());

	private UnknownFieldSet _unknownFields;

	public const int BotUserInfosFieldNumber = 1;

	private static readonly MapField<string, int>.Codec _map_BotUserInfos_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<string, int> BotUserInfos_ = new MapField<string, int>();

	public const int BottedUserInfosFieldNumber = 2;

	private static readonly MapField<string, int>.Codec _map_BottedUserInfos_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<string, int> BottedUserInfos_ = new MapField<string, int>();

	public const int BeBottedPointTotalFieldNumber = 3;

	private int BeBottedPointTotal_;

	public const int BeBottedScoreMaxUserIdFieldNumber = 4;

	private string BeBottedScoreMaxUserId_ = "";

	public const int BeBottedScoreMaxFieldNumber = 5;

	private int BeBottedScoreMax_;

	public const int MyReportIdFieldNumber = 6;

	private ulong MyReportId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameBottedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<string, int> BotUserInfos => BotUserInfos_;

	[DebuggerNonUserCode]
	public MapField<string, int> BottedUserInfos => BottedUserInfos_;

	[DebuggerNonUserCode]
	public int BeBottedPointTotal
	{
		get
		{
			return BeBottedPointTotal_;
		}
		set
		{
			BeBottedPointTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BeBottedScoreMaxUserId
	{
		get
		{
			return BeBottedScoreMaxUserId_;
		}
		set
		{
			BeBottedScoreMaxUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BeBottedScoreMax
	{
		get
		{
			return BeBottedScoreMax_;
		}
		set
		{
			BeBottedScoreMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong MyReportId
	{
		get
		{
			return MyReportId_;
		}
		set
		{
			MyReportId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameBottedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameBottedInfo(ProBotGameBottedInfo _1)
		: this()
	{
		BotUserInfos_ = _1.BotUserInfos_.Clone();
		BottedUserInfos_ = _1.BottedUserInfos_.Clone();
		BeBottedPointTotal_ = _1.BeBottedPointTotal_;
		BeBottedScoreMaxUserId_ = _1.BeBottedScoreMaxUserId_;
		BeBottedScoreMax_ = _1.BeBottedScoreMax_;
		MyReportId_ = _1.MyReportId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameBottedInfo Clone()
	{
		return new ProBotGameBottedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameBottedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameBottedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!BotUserInfos.Equals(_1.BotUserInfos))
		{
			return false;
		}
		if (!BottedUserInfos.Equals(_1.BottedUserInfos))
		{
			return false;
		}
		if (BeBottedPointTotal != _1.BeBottedPointTotal)
		{
			return false;
		}
		if (BeBottedScoreMaxUserId != _1.BeBottedScoreMaxUserId)
		{
			return false;
		}
		if (BeBottedScoreMax != _1.BeBottedScoreMax)
		{
			return false;
		}
		if (MyReportId != _1.MyReportId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BotUserInfos.GetHashCode();
		num ^= BottedUserInfos.GetHashCode();
		if (BeBottedPointTotal != 0)
		{
			num ^= BeBottedPointTotal.GetHashCode();
		}
		if (BeBottedScoreMaxUserId.Length != 0)
		{
			num ^= BeBottedScoreMaxUserId.GetHashCode();
		}
		if (BeBottedScoreMax != 0)
		{
			num ^= BeBottedScoreMax.GetHashCode();
		}
		if (MyReportId != 0L)
		{
			num ^= MyReportId.GetHashCode();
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
		BotUserInfos_.WriteTo(_1, _map_BotUserInfos_codec);
		BottedUserInfos_.WriteTo(_1, _map_BottedUserInfos_codec);
		if (BeBottedPointTotal != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BeBottedPointTotal);
		}
		if (BeBottedScoreMaxUserId.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(BeBottedScoreMaxUserId);
		}
		if (BeBottedScoreMax != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BeBottedScoreMax);
		}
		if (MyReportId != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteUInt64(MyReportId);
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
		num += BotUserInfos_.CalculateSize(_map_BotUserInfos_codec);
		num += BottedUserInfos_.CalculateSize(_map_BottedUserInfos_codec);
		if (BeBottedPointTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeBottedPointTotal);
		}
		if (BeBottedScoreMaxUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BeBottedScoreMaxUserId);
		}
		if (BeBottedScoreMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeBottedScoreMax);
		}
		if (MyReportId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MyReportId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameBottedInfo _1)
	{
		if (_1 != null)
		{
			BotUserInfos_.Add(_1.BotUserInfos_);
			BottedUserInfos_.Add(_1.BottedUserInfos_);
			if (_1.BeBottedPointTotal != 0)
			{
				BeBottedPointTotal = _1.BeBottedPointTotal;
			}
			if (_1.BeBottedScoreMaxUserId.Length != 0)
			{
				BeBottedScoreMaxUserId = _1.BeBottedScoreMaxUserId;
			}
			if (_1.BeBottedScoreMax != 0)
			{
				BeBottedScoreMax = _1.BeBottedScoreMax;
			}
			if (_1.MyReportId != 0L)
			{
				MyReportId = _1.MyReportId;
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
				BotUserInfos_.AddEntriesFrom(_1, _map_BotUserInfos_codec);
				break;
			case 18u:
				BottedUserInfos_.AddEntriesFrom(_1, _map_BottedUserInfos_codec);
				break;
			case 24u:
				BeBottedPointTotal = _1.ReadInt32();
				break;
			case 34u:
				BeBottedScoreMaxUserId = _1.ReadString();
				break;
			case 40u:
				BeBottedScoreMax = _1.ReadInt32();
				break;
			case 48u:
				MyReportId = _1.ReadUInt64();
				break;
			}
		}
	}
}
