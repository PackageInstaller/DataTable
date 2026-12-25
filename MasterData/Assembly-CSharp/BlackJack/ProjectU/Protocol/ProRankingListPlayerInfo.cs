using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRankingListPlayerInfo : IMessage<ProRankingListPlayerInfo>, IMessage, IEquatable<ProRankingListPlayerInfo>, IDeepCloneable<ProRankingListPlayerInfo>
{
	private static readonly MessageParser<ProRankingListPlayerInfo> _parser = new MessageParser<ProRankingListPlayerInfo>(() => new ProRankingListPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserSummaryFieldNumber = 1;

	private ProUserSummary UserSummary_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRankingListPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(135);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary UserSummary
	{
		get
		{
			return UserSummary_;
		}
		set
		{
			UserSummary_ = value;
		}
	}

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
	public ProRankingListPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRankingListPlayerInfo(ProRankingListPlayerInfo p1)
		: this()
	{
		UserSummary_ = ((p1.UserSummary_ != null) ? p1.UserSummary_.Clone() : null);
		Score_ = p1.Score_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRankingListPlayerInfo Clone()
	{
		return new ProRankingListPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRankingListPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRankingListPlayerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(UserSummary, p1.UserSummary))
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserSummary_ != null)
		{
			num ^= UserSummary.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (UserSummary_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(UserSummary);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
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
		if (UserSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSummary);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRankingListPlayerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.UserSummary_ != null)
		{
			if (UserSummary_ == null)
			{
				UserSummary_ = new ProUserSummary();
			}
			UserSummary.MergeFrom(p1.UserSummary);
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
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
				if (UserSummary_ == null)
				{
					UserSummary_ = new ProUserSummary();
				}
				p1.ReadMessage(UserSummary_);
				break;
			case 16u:
				Score = p1.ReadInt32();
				break;
			}
		}
	}
}
