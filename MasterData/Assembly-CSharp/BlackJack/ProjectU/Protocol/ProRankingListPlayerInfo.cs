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
	public ProRankingListPlayerInfo(ProRankingListPlayerInfo _1)
		: this()
	{
		UserSummary_ = ((_1.UserSummary_ != null) ? _1.UserSummary_.Clone() : null);
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRankingListPlayerInfo Clone()
	{
		return new ProRankingListPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRankingListPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRankingListPlayerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(UserSummary, _1.UserSummary))
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserSummary_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(UserSummary);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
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
	public void MergeFrom(ProRankingListPlayerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserSummary_ != null)
		{
			if (UserSummary_ == null)
			{
				UserSummary_ = new ProUserSummary();
			}
			UserSummary.MergeFrom(_1.UserSummary);
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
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
				if (UserSummary_ == null)
				{
					UserSummary_ = new ProUserSummary();
				}
				_1.ReadMessage(UserSummary_);
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
