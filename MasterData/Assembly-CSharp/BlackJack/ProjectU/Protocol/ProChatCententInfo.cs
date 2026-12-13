using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProChatCententInfo : IMessage<ProChatCententInfo>, IMessage, IEquatable<ProChatCententInfo>, IDeepCloneable<ProChatCententInfo>
{
	private static readonly MessageParser<ProChatCententInfo> _parser = new MessageParser<ProChatCententInfo>(() => new ProChatCententInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChatContentTextFieldNumber = 1;

	private ProChatContentText ChatContentText_;

	public const int ChatContentVoiceFieldNumber = 2;

	private ProChatContentVoice ChatContentVoice_;

	public const int ChatVoiceSimpleInfoFieldNumber = 3;

	private ProChatVoiceSimpleInfo ChatVoiceSimpleInfo_;

	public const int ChatContentGuildDelegateMissionFieldNumber = 4;

	private ProChatContentGuildDelegateMission ChatContentGuildDelegateMission_;

	public const int ChatContentArenaSharedReportFieldNumber = 5;

	private ProChatContentArenaSharedReport ChatContentArenaSharedReport_;

	public const int ChatContentGuildHelpDelegateMissionFieldNumber = 6;

	private ProChatContentGuildHelpDelegateMission ChatContentGuildHelpDelegateMission_;

	public const int ChatContentVoiceFileFieldNumber = 7;

	private ProChatContentVoiceFile ChatContentVoiceFile_;

	public const int ChatContentGuildRecruitFieldNumber = 8;

	private ProChatContentGuildRecruit ChatContentGuildRecruit_;

	public const int ChatContentSharedBattleReportCommonFieldNumber = 9;

	private ProChatContentSharedBattleReportCommon ChatContentSharedBattleReportCommon_;

	[DebuggerNonUserCode]
	public static MessageParser<ProChatCententInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ChatReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProChatContentText ChatContentText
	{
		get
		{
			return ChatContentText_;
		}
		set
		{
			ChatContentText_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentVoice ChatContentVoice
	{
		get
		{
			return ChatContentVoice_;
		}
		set
		{
			ChatContentVoice_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatVoiceSimpleInfo ChatVoiceSimpleInfo
	{
		get
		{
			return ChatVoiceSimpleInfo_;
		}
		set
		{
			ChatVoiceSimpleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentGuildDelegateMission ChatContentGuildDelegateMission
	{
		get
		{
			return ChatContentGuildDelegateMission_;
		}
		set
		{
			ChatContentGuildDelegateMission_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentArenaSharedReport ChatContentArenaSharedReport
	{
		get
		{
			return ChatContentArenaSharedReport_;
		}
		set
		{
			ChatContentArenaSharedReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentGuildHelpDelegateMission ChatContentGuildHelpDelegateMission
	{
		get
		{
			return ChatContentGuildHelpDelegateMission_;
		}
		set
		{
			ChatContentGuildHelpDelegateMission_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentVoiceFile ChatContentVoiceFile
	{
		get
		{
			return ChatContentVoiceFile_;
		}
		set
		{
			ChatContentVoiceFile_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentGuildRecruit ChatContentGuildRecruit
	{
		get
		{
			return ChatContentGuildRecruit_;
		}
		set
		{
			ChatContentGuildRecruit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatContentSharedBattleReportCommon ChatContentSharedBattleReportCommon
	{
		get
		{
			return ChatContentSharedBattleReportCommon_;
		}
		set
		{
			ChatContentSharedBattleReportCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProChatCententInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProChatCententInfo(ProChatCententInfo _1)
		: this()
	{
		ChatContentText_ = ((_1.ChatContentText_ != null) ? _1.ChatContentText_.Clone() : null);
		ChatContentVoice_ = ((_1.ChatContentVoice_ != null) ? _1.ChatContentVoice_.Clone() : null);
		ChatVoiceSimpleInfo_ = ((_1.ChatVoiceSimpleInfo_ != null) ? _1.ChatVoiceSimpleInfo_.Clone() : null);
		ChatContentGuildDelegateMission_ = ((_1.ChatContentGuildDelegateMission_ != null) ? _1.ChatContentGuildDelegateMission_.Clone() : null);
		ChatContentArenaSharedReport_ = ((_1.ChatContentArenaSharedReport_ != null) ? _1.ChatContentArenaSharedReport_.Clone() : null);
		ChatContentGuildHelpDelegateMission_ = ((_1.ChatContentGuildHelpDelegateMission_ != null) ? _1.ChatContentGuildHelpDelegateMission_.Clone() : null);
		ChatContentVoiceFile_ = ((_1.ChatContentVoiceFile_ != null) ? _1.ChatContentVoiceFile_.Clone() : null);
		ChatContentGuildRecruit_ = ((_1.ChatContentGuildRecruit_ != null) ? _1.ChatContentGuildRecruit_.Clone() : null);
		ChatContentSharedBattleReportCommon_ = ((_1.ChatContentSharedBattleReportCommon_ != null) ? _1.ChatContentSharedBattleReportCommon_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatCententInfo Clone()
	{
		return new ProChatCententInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProChatCententInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatCententInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(ChatContentText, _1.ChatContentText))
		{
			return false;
		}
		if (!object.Equals(ChatContentVoice, _1.ChatContentVoice))
		{
			return false;
		}
		if (!object.Equals(ChatVoiceSimpleInfo, _1.ChatVoiceSimpleInfo))
		{
			return false;
		}
		if (!object.Equals(ChatContentGuildDelegateMission, _1.ChatContentGuildDelegateMission))
		{
			return false;
		}
		if (!object.Equals(ChatContentArenaSharedReport, _1.ChatContentArenaSharedReport))
		{
			return false;
		}
		if (!object.Equals(ChatContentGuildHelpDelegateMission, _1.ChatContentGuildHelpDelegateMission))
		{
			return false;
		}
		if (!object.Equals(ChatContentVoiceFile, _1.ChatContentVoiceFile))
		{
			return false;
		}
		if (!object.Equals(ChatContentGuildRecruit, _1.ChatContentGuildRecruit))
		{
			return false;
		}
		if (!object.Equals(ChatContentSharedBattleReportCommon, _1.ChatContentSharedBattleReportCommon))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChatContentText_ != null)
		{
			num ^= ChatContentText.GetHashCode();
		}
		if (ChatContentVoice_ != null)
		{
			num ^= ChatContentVoice.GetHashCode();
		}
		if (ChatVoiceSimpleInfo_ != null)
		{
			num ^= ChatVoiceSimpleInfo.GetHashCode();
		}
		if (ChatContentGuildDelegateMission_ != null)
		{
			num ^= ChatContentGuildDelegateMission.GetHashCode();
		}
		if (ChatContentArenaSharedReport_ != null)
		{
			num ^= ChatContentArenaSharedReport.GetHashCode();
		}
		if (ChatContentGuildHelpDelegateMission_ != null)
		{
			num ^= ChatContentGuildHelpDelegateMission.GetHashCode();
		}
		if (ChatContentVoiceFile_ != null)
		{
			num ^= ChatContentVoiceFile.GetHashCode();
		}
		if (ChatContentGuildRecruit_ != null)
		{
			num ^= ChatContentGuildRecruit.GetHashCode();
		}
		if (ChatContentSharedBattleReportCommon_ != null)
		{
			num ^= ChatContentSharedBattleReportCommon.GetHashCode();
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
		if (ChatContentText_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(ChatContentText);
		}
		if (ChatContentVoice_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(ChatContentVoice);
		}
		if (ChatVoiceSimpleInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(ChatVoiceSimpleInfo);
		}
		if (ChatContentGuildDelegateMission_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ChatContentGuildDelegateMission);
		}
		if (ChatContentArenaSharedReport_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(ChatContentArenaSharedReport);
		}
		if (ChatContentGuildHelpDelegateMission_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(ChatContentGuildHelpDelegateMission);
		}
		if (ChatContentVoiceFile_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(ChatContentVoiceFile);
		}
		if (ChatContentGuildRecruit_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(ChatContentGuildRecruit);
		}
		if (ChatContentSharedBattleReportCommon_ != null)
		{
			_1.WriteRawTag(74);
			_1.WriteMessage(ChatContentSharedBattleReportCommon);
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
		if (ChatContentText_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentText);
		}
		if (ChatContentVoice_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentVoice);
		}
		if (ChatVoiceSimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatVoiceSimpleInfo);
		}
		if (ChatContentGuildDelegateMission_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentGuildDelegateMission);
		}
		if (ChatContentArenaSharedReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentArenaSharedReport);
		}
		if (ChatContentGuildHelpDelegateMission_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentGuildHelpDelegateMission);
		}
		if (ChatContentVoiceFile_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentVoiceFile);
		}
		if (ChatContentGuildRecruit_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentGuildRecruit);
		}
		if (ChatContentSharedBattleReportCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChatContentSharedBattleReportCommon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProChatCententInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ChatContentText_ != null)
		{
			if (ChatContentText_ == null)
			{
				ChatContentText_ = new ProChatContentText();
			}
			ChatContentText.MergeFrom(_1.ChatContentText);
		}
		if (_1.ChatContentVoice_ != null)
		{
			if (ChatContentVoice_ == null)
			{
				ChatContentVoice_ = new ProChatContentVoice();
			}
			ChatContentVoice.MergeFrom(_1.ChatContentVoice);
		}
		if (_1.ChatVoiceSimpleInfo_ != null)
		{
			if (ChatVoiceSimpleInfo_ == null)
			{
				ChatVoiceSimpleInfo_ = new ProChatVoiceSimpleInfo();
			}
			ChatVoiceSimpleInfo.MergeFrom(_1.ChatVoiceSimpleInfo);
		}
		if (_1.ChatContentGuildDelegateMission_ != null)
		{
			if (ChatContentGuildDelegateMission_ == null)
			{
				ChatContentGuildDelegateMission_ = new ProChatContentGuildDelegateMission();
			}
			ChatContentGuildDelegateMission.MergeFrom(_1.ChatContentGuildDelegateMission);
		}
		if (_1.ChatContentArenaSharedReport_ != null)
		{
			if (ChatContentArenaSharedReport_ == null)
			{
				ChatContentArenaSharedReport_ = new ProChatContentArenaSharedReport();
			}
			ChatContentArenaSharedReport.MergeFrom(_1.ChatContentArenaSharedReport);
		}
		if (_1.ChatContentGuildHelpDelegateMission_ != null)
		{
			if (ChatContentGuildHelpDelegateMission_ == null)
			{
				ChatContentGuildHelpDelegateMission_ = new ProChatContentGuildHelpDelegateMission();
			}
			ChatContentGuildHelpDelegateMission.MergeFrom(_1.ChatContentGuildHelpDelegateMission);
		}
		if (_1.ChatContentVoiceFile_ != null)
		{
			if (ChatContentVoiceFile_ == null)
			{
				ChatContentVoiceFile_ = new ProChatContentVoiceFile();
			}
			ChatContentVoiceFile.MergeFrom(_1.ChatContentVoiceFile);
		}
		if (_1.ChatContentGuildRecruit_ != null)
		{
			if (ChatContentGuildRecruit_ == null)
			{
				ChatContentGuildRecruit_ = new ProChatContentGuildRecruit();
			}
			ChatContentGuildRecruit.MergeFrom(_1.ChatContentGuildRecruit);
		}
		if (_1.ChatContentSharedBattleReportCommon_ != null)
		{
			if (ChatContentSharedBattleReportCommon_ == null)
			{
				ChatContentSharedBattleReportCommon_ = new ProChatContentSharedBattleReportCommon();
			}
			ChatContentSharedBattleReportCommon.MergeFrom(_1.ChatContentSharedBattleReportCommon);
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
				if (ChatContentText_ == null)
				{
					ChatContentText_ = new ProChatContentText();
				}
				_1.ReadMessage(ChatContentText_);
				break;
			case 18u:
				if (ChatContentVoice_ == null)
				{
					ChatContentVoice_ = new ProChatContentVoice();
				}
				_1.ReadMessage(ChatContentVoice_);
				break;
			case 26u:
				if (ChatVoiceSimpleInfo_ == null)
				{
					ChatVoiceSimpleInfo_ = new ProChatVoiceSimpleInfo();
				}
				_1.ReadMessage(ChatVoiceSimpleInfo_);
				break;
			case 34u:
				if (ChatContentGuildDelegateMission_ == null)
				{
					ChatContentGuildDelegateMission_ = new ProChatContentGuildDelegateMission();
				}
				_1.ReadMessage(ChatContentGuildDelegateMission_);
				break;
			case 42u:
				if (ChatContentArenaSharedReport_ == null)
				{
					ChatContentArenaSharedReport_ = new ProChatContentArenaSharedReport();
				}
				_1.ReadMessage(ChatContentArenaSharedReport_);
				break;
			case 50u:
				if (ChatContentGuildHelpDelegateMission_ == null)
				{
					ChatContentGuildHelpDelegateMission_ = new ProChatContentGuildHelpDelegateMission();
				}
				_1.ReadMessage(ChatContentGuildHelpDelegateMission_);
				break;
			case 58u:
				if (ChatContentVoiceFile_ == null)
				{
					ChatContentVoiceFile_ = new ProChatContentVoiceFile();
				}
				_1.ReadMessage(ChatContentVoiceFile_);
				break;
			case 66u:
				if (ChatContentGuildRecruit_ == null)
				{
					ChatContentGuildRecruit_ = new ProChatContentGuildRecruit();
				}
				_1.ReadMessage(ChatContentGuildRecruit_);
				break;
			case 74u:
				if (ChatContentSharedBattleReportCommon_ == null)
				{
					ChatContentSharedBattleReportCommon_ = new ProChatContentSharedBattleReportCommon();
				}
				_1.ReadMessage(ChatContentSharedBattleReportCommon_);
				break;
			}
		}
	}
}
