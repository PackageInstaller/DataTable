using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaPlayOffPlayerInfo : IMessage<ProPeakArenaPlayOffPlayerInfo>, IMessage, IEquatable<ProPeakArenaPlayOffPlayerInfo>, IDeepCloneable<ProPeakArenaPlayOffPlayerInfo>
{
	private static readonly MessageParser<ProPeakArenaPlayOffPlayerInfo> _parser = new MessageParser<ProPeakArenaPlayOffPlayerInfo>(() => new ProPeakArenaPlayOffPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattleTeamFieldNumber = 1;

	private ProPeakArenaBattleTeam BattleTeam_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int JettonFieldNumber = 3;

	private long Jetton_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaPlayOffPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(235);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleTeam BattleTeam
	{
		get
		{
			return BattleTeam_;
		}
		set
		{
			BattleTeam_ = value;
		}
	}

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
	public long Jetton
	{
		get
		{
			return Jetton_;
		}
		set
		{
			Jetton_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffPlayerInfo(ProPeakArenaPlayOffPlayerInfo _1)
		: this()
	{
		BattleTeam_ = ((_1.BattleTeam_ != null) ? _1.BattleTeam_.Clone() : null);
		UserId_ = _1.UserId_;
		Jetton_ = _1.Jetton_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffPlayerInfo Clone()
	{
		return new ProPeakArenaPlayOffPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaPlayOffPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayOffPlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BattleTeam, _1.BattleTeam))
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Jetton != _1.Jetton)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleTeam_ != null)
		{
			num ^= BattleTeam.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Jetton != 0L)
		{
			num ^= Jetton.GetHashCode();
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
		if (BattleTeam_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BattleTeam);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (Jetton != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(Jetton);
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
		if (BattleTeam_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleTeam);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Jetton != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Jetton);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaPlayOffPlayerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BattleTeam_ != null)
		{
			if (BattleTeam_ == null)
			{
				BattleTeam_ = new ProPeakArenaBattleTeam();
			}
			BattleTeam.MergeFrom(_1.BattleTeam);
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.Jetton != 0L)
		{
			Jetton = _1.Jetton;
		}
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
			case 10u:
				if (BattleTeam_ == null)
				{
					BattleTeam_ = new ProPeakArenaBattleTeam();
				}
				_1.ReadMessage(BattleTeam_);
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 24u:
				Jetton = _1.ReadInt64();
				break;
			}
		}
	}
}
