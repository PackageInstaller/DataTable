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
	public ProPeakArenaPlayOffPlayerInfo(ProPeakArenaPlayOffPlayerInfo p1)
		: this()
	{
		BattleTeam_ = ((p1.BattleTeam_ != null) ? p1.BattleTeam_.Clone() : null);
		UserId_ = p1.UserId_;
		Jetton_ = p1.Jetton_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaPlayOffPlayerInfo Clone()
	{
		return new ProPeakArenaPlayOffPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaPlayOffPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaPlayOffPlayerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BattleTeam, p1.BattleTeam))
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (Jetton != p1.Jetton)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BattleTeam_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BattleTeam);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (Jetton != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(Jetton);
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
	public void MergeFrom(ProPeakArenaPlayOffPlayerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BattleTeam_ != null)
		{
			if (BattleTeam_ == null)
			{
				BattleTeam_ = new ProPeakArenaBattleTeam();
			}
			BattleTeam.MergeFrom(p1.BattleTeam);
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.Jetton != 0L)
		{
			Jetton = p1.Jetton;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (BattleTeam_ == null)
				{
					BattleTeam_ = new ProPeakArenaBattleTeam();
				}
				p1.ReadMessage(BattleTeam_);
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				Jetton = p1.ReadInt64();
				break;
			}
		}
	}
}
