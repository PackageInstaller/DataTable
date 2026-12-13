using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBotGameAssistUserInfo : IMessage<ProBotGameAssistUserInfo>, IMessage, IEquatable<ProBotGameAssistUserInfo>, IDeepCloneable<ProBotGameAssistUserInfo>
{
	private static readonly MessageParser<ProBotGameAssistUserInfo> _parser = new MessageParser<ProBotGameAssistUserInfo>(() => new ProBotGameAssistUserInfo());

	private UnknownFieldSet _unknownFields;

	public const int DisplayInfoFieldNumber = 1;

	private ProBotGameDisplayInfo DisplayInfo_;

	public const int RankFieldNumber = 2;

	private int Rank_;

	public const int UserInfoRTFieldNumber = 3;

	private ProUserSummary UserInfoRT_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBotGameAssistUserInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBotGameDisplayInfo DisplayInfo
	{
		get
		{
			return DisplayInfo_;
		}
		set
		{
			DisplayInfo_ = value;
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
	public ProUserSummary UserInfoRT
	{
		get
		{
			return UserInfoRT_;
		}
		set
		{
			UserInfoRT_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBotGameAssistUserInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBotGameAssistUserInfo(ProBotGameAssistUserInfo _1)
		: this()
	{
		DisplayInfo_ = ((_1.DisplayInfo_ != null) ? _1.DisplayInfo_.Clone() : null);
		Rank_ = _1.Rank_;
		UserInfoRT_ = ((_1.UserInfoRT_ != null) ? _1.UserInfoRT_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBotGameAssistUserInfo Clone()
	{
		return new ProBotGameAssistUserInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBotGameAssistUserInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBotGameAssistUserInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(DisplayInfo, _1.DisplayInfo))
		{
			return false;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		if (!object.Equals(UserInfoRT, _1.UserInfoRT))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DisplayInfo_ != null)
		{
			num ^= DisplayInfo.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (UserInfoRT_ != null)
		{
			num ^= UserInfoRT.GetHashCode();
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
		if (DisplayInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(DisplayInfo);
		}
		if (Rank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Rank);
		}
		if (UserInfoRT_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(UserInfoRT);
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
		if (DisplayInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DisplayInfo);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (UserInfoRT_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserInfoRT);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBotGameAssistUserInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.DisplayInfo_ != null)
		{
			if (DisplayInfo_ == null)
			{
				DisplayInfo_ = new ProBotGameDisplayInfo();
			}
			DisplayInfo.MergeFrom(_1.DisplayInfo);
		}
		if (_1.Rank != 0)
		{
			Rank = _1.Rank;
		}
		if (_1.UserInfoRT_ != null)
		{
			if (UserInfoRT_ == null)
			{
				UserInfoRT_ = new ProUserSummary();
			}
			UserInfoRT.MergeFrom(_1.UserInfoRT);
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
				if (DisplayInfo_ == null)
				{
					DisplayInfo_ = new ProBotGameDisplayInfo();
				}
				_1.ReadMessage(DisplayInfo_);
				break;
			case 16u:
				Rank = _1.ReadInt32();
				break;
			case 26u:
				if (UserInfoRT_ == null)
				{
					UserInfoRT_ = new ProUserSummary();
				}
				_1.ReadMessage(UserInfoRT_);
				break;
			}
		}
	}
}
