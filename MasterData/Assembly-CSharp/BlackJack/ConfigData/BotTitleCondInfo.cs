using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BotTitleCondInfo : IMessage<BotTitleCondInfo>, IMessage, IEquatable<BotTitleCondInfo>, IDeepCloneable<BotTitleCondInfo>
{
	private static readonly MessageParser<BotTitleCondInfo> _parser = new MessageParser<BotTitleCondInfo>(() => new BotTitleCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int JoinModeIdFieldNumber = 1;

	private int JoinModeId_;

	public const int RankFieldNumber = 2;

	private int Rank_;

	public const int TimesFieldNumber = 3;

	private int Times_;

	[DebuggerNonUserCode]
	public static MessageParser<BotTitleCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int JoinModeId
	{
		get
		{
			return JoinModeId_;
		}
		set
		{
			JoinModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Times
	{
		get
		{
			return Times_;
		}
		set
		{
			Times_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotTitleCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public BotTitleCondInfo(BotTitleCondInfo _1)
		: this()
	{
		JoinModeId_ = _1.JoinModeId_;
		Rank_ = _1.Rank_;
		Times_ = _1.Times_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotTitleCondInfo Clone()
	{
		return new BotTitleCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotTitleCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotTitleCondInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (JoinModeId != _1.JoinModeId)
		{
			return false;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		if (Times != _1.Times)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JoinModeId != 0)
		{
			num ^= JoinModeId.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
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
		if (JoinModeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(JoinModeId);
		}
		if (Rank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Rank);
		}
		if (Times != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Times);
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
		if (JoinModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinModeId);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotTitleCondInfo _1)
	{
		if (_1 != null)
		{
			if (_1.JoinModeId != 0)
			{
				JoinModeId = _1.JoinModeId;
			}
			if (_1.Rank != 0)
			{
				Rank = _1.Rank;
			}
			if (_1.Times != 0)
			{
				Times = _1.Times;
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
			case 8u:
				JoinModeId = _1.ReadInt32();
				break;
			case 16u:
				Rank = _1.ReadInt32();
				break;
			case 24u:
				Times = _1.ReadInt32();
				break;
			}
		}
	}
}
