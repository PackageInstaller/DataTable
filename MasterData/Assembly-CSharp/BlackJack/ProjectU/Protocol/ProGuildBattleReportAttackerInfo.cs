using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleReportAttackerInfo : IMessage<ProGuildBattleReportAttackerInfo>, IMessage, IEquatable<ProGuildBattleReportAttackerInfo>, IDeepCloneable<ProGuildBattleReportAttackerInfo>
{
	private static readonly MessageParser<ProGuildBattleReportAttackerInfo> _parser = new MessageParser<ProGuildBattleReportAttackerInfo>(() => new ProGuildBattleReportAttackerInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpleInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpleInfo_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleReportAttackerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(268);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo SimpleInfo
	{
		get
		{
			return SimpleInfo_;
		}
		set
		{
			SimpleInfo_ = value;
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
	public ProGuildBattleReportAttackerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleReportAttackerInfo(ProGuildBattleReportAttackerInfo _1)
		: this()
	{
		SimpleInfo_ = ((_1.SimpleInfo_ != null) ? _1.SimpleInfo_.Clone() : null);
		Score_ = _1.Score_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleReportAttackerInfo Clone()
	{
		return new ProGuildBattleReportAttackerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleReportAttackerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleReportAttackerInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpleInfo, _1.SimpleInfo))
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
		if (SimpleInfo_ != null)
		{
			num ^= SimpleInfo.GetHashCode();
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
		if (SimpleInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SimpleInfo);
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
		if (SimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SimpleInfo);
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
	public void MergeFrom(ProGuildBattleReportAttackerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProPlayerSimplestInfo();
			}
			SimpleInfo.MergeFrom(_1.SimpleInfo);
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
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(SimpleInfo_);
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			}
		}
	}
}
