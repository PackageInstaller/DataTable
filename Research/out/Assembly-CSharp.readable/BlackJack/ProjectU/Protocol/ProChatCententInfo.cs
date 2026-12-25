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
	public ProChatCententInfo(ProChatCententInfo p1)
		: this()
	{
		ChatContentText_ = ((p1.ChatContentText_ != null) ? p1.ChatContentText_.Clone() : null);
		ChatContentVoice_ = ((p1.ChatContentVoice_ != null) ? p1.ChatContentVoice_.Clone() : null);
		ChatVoiceSimpleInfo_ = ((p1.ChatVoiceSimpleInfo_ != null) ? p1.ChatVoiceSimpleInfo_.Clone() : null);
		ChatContentGuildDelegateMission_ = ((p1.ChatContentGuildDelegateMission_ != null) ? p1.ChatContentGuildDelegateMission_.Clone() : null);
		ChatContentArenaSharedReport_ = ((p1.ChatContentArenaSharedReport_ != null) ? p1.ChatContentArenaSharedReport_.Clone() : null);
		ChatContentGuildHelpDelegateMission_ = ((p1.ChatContentGuildHelpDelegateMission_ != null) ? p1.ChatContentGuildHelpDelegateMission_.Clone() : null);
		ChatContentVoiceFile_ = ((p1.ChatContentVoiceFile_ != null) ? p1.ChatContentVoiceFile_.Clone() : null);
		ChatContentGuildRecruit_ = ((p1.ChatContentGuildRecruit_ != null) ? p1.ChatContentGuildRecruit_.Clone() : null);
		ChatContentSharedBattleReportCommon_ = ((p1.ChatContentSharedBattleReportCommon_ != null) ? p1.ChatContentSharedBattleReportCommon_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProChatCententInfo Clone()
	{
		return new ProChatCententInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProChatCententInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProChatCententInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(ChatContentText, p1.ChatContentText))
		{
			return false;
		}
		if (!object.Equals(ChatContentVoice, p1.ChatContentVoice))
		{
			return false;
		}
		if (!object.Equals(ChatVoiceSimpleInfo, p1.ChatVoiceSimpleInfo))
		{
			return false;
		}
		if (!object.Equals(ChatContentGuildDelegateMission, p1.ChatContentGuildDelegateMission))
		{
			return false;
		}
		if (!object.Equals(ChatContentArenaSharedReport, p1.ChatContentArenaSharedReport))
		{
			return false;
		}
		if (!object.Equals(ChatContentGuildHelpDelegateMission, p1.ChatContentGuildHelpDelegateMission))
		{
			return false;
		}
		if (!object.Equals(ChatContentVoiceFile, p1.ChatContentVoiceFile))
		{
			return false;
		}
		if (!object.Equals(ChatContentGuildRecruit, p1.ChatContentGuildRecruit))
		{
			return false;
		}
		if (!object.Equals(ChatContentSharedBattleReportCommon, p1.ChatContentSharedBattleReportCommon))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ChatContentText_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(ChatContentText);
		}
		if (ChatContentVoice_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(ChatContentVoice);
		}
		if (ChatVoiceSimpleInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(ChatVoiceSimpleInfo);
		}
		if (ChatContentGuildDelegateMission_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(ChatContentGuildDelegateMission);
		}
		if (ChatContentArenaSharedReport_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(ChatContentArenaSharedReport);
		}
		if (ChatContentGuildHelpDelegateMission_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(ChatContentGuildHelpDelegateMission);
		}
		if (ChatContentVoiceFile_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(ChatContentVoiceFile);
		}
		if (ChatContentGuildRecruit_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(ChatContentGuildRecruit);
		}
		if (ChatContentSharedBattleReportCommon_ != null)
		{
			p1.WriteRawTag(74);
			p1.WriteMessage(ChatContentSharedBattleReportCommon);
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
	public void MergeFrom(ProChatCententInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ChatContentText_ != null)
		{
			if (ChatContentText_ == null)
			{
				ChatContentText_ = new ProChatContentText();
			}
			ChatContentText.MergeFrom(p1.ChatContentText);
		}
		if (p1.ChatContentVoice_ != null)
		{
			if (ChatContentVoice_ == null)
			{
				ChatContentVoice_ = new ProChatContentVoice();
			}
			ChatContentVoice.MergeFrom(p1.ChatContentVoice);
		}
		if (p1.ChatVoiceSimpleInfo_ != null)
		{
			if (ChatVoiceSimpleInfo_ == null)
			{
				ChatVoiceSimpleInfo_ = new ProChatVoiceSimpleInfo();
			}
			ChatVoiceSimpleInfo.MergeFrom(p1.ChatVoiceSimpleInfo);
		}
		if (p1.ChatContentGuildDelegateMission_ != null)
		{
			if (ChatContentGuildDelegateMission_ == null)
			{
				ChatContentGuildDelegateMission_ = new ProChatContentGuildDelegateMission();
			}
			ChatContentGuildDelegateMission.MergeFrom(p1.ChatContentGuildDelegateMission);
		}
		if (p1.ChatContentArenaSharedReport_ != null)
		{
			if (ChatContentArenaSharedReport_ == null)
			{
				ChatContentArenaSharedReport_ = new ProChatContentArenaSharedReport();
			}
			ChatContentArenaSharedReport.MergeFrom(p1.ChatContentArenaSharedReport);
		}
		if (p1.ChatContentGuildHelpDelegateMission_ != null)
		{
			if (ChatContentGuildHelpDelegateMission_ == null)
			{
				ChatContentGuildHelpDelegateMission_ = new ProChatContentGuildHelpDelegateMission();
			}
			ChatContentGuildHelpDelegateMission.MergeFrom(p1.ChatContentGuildHelpDelegateMission);
		}
		if (p1.ChatContentVoiceFile_ != null)
		{
			if (ChatContentVoiceFile_ == null)
			{
				ChatContentVoiceFile_ = new ProChatContentVoiceFile();
			}
			ChatContentVoiceFile.MergeFrom(p1.ChatContentVoiceFile);
		}
		if (p1.ChatContentGuildRecruit_ != null)
		{
			if (ChatContentGuildRecruit_ == null)
			{
				ChatContentGuildRecruit_ = new ProChatContentGuildRecruit();
			}
			ChatContentGuildRecruit.MergeFrom(p1.ChatContentGuildRecruit);
		}
		if (p1.ChatContentSharedBattleReportCommon_ != null)
		{
			if (ChatContentSharedBattleReportCommon_ == null)
			{
				ChatContentSharedBattleReportCommon_ = new ProChatContentSharedBattleReportCommon();
			}
			ChatContentSharedBattleReportCommon.MergeFrom(p1.ChatContentSharedBattleReportCommon);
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
				if (ChatContentText_ == null)
				{
					ChatContentText_ = new ProChatContentText();
				}
				p1.ReadMessage(ChatContentText_);
				break;
			case 18u:
				if (ChatContentVoice_ == null)
				{
					ChatContentVoice_ = new ProChatContentVoice();
				}
				p1.ReadMessage(ChatContentVoice_);
				break;
			case 26u:
				if (ChatVoiceSimpleInfo_ == null)
				{
					ChatVoiceSimpleInfo_ = new ProChatVoiceSimpleInfo();
				}
				p1.ReadMessage(ChatVoiceSimpleInfo_);
				break;
			case 34u:
				if (ChatContentGuildDelegateMission_ == null)
				{
					ChatContentGuildDelegateMission_ = new ProChatContentGuildDelegateMission();
				}
				p1.ReadMessage(ChatContentGuildDelegateMission_);
				break;
			case 42u:
				if (ChatContentArenaSharedReport_ == null)
				{
					ChatContentArenaSharedReport_ = new ProChatContentArenaSharedReport();
				}
				p1.ReadMessage(ChatContentArenaSharedReport_);
				break;
			case 50u:
				if (ChatContentGuildHelpDelegateMission_ == null)
				{
					ChatContentGuildHelpDelegateMission_ = new ProChatContentGuildHelpDelegateMission();
				}
				p1.ReadMessage(ChatContentGuildHelpDelegateMission_);
				break;
			case 58u:
				if (ChatContentVoiceFile_ == null)
				{
					ChatContentVoiceFile_ = new ProChatContentVoiceFile();
				}
				p1.ReadMessage(ChatContentVoiceFile_);
				break;
			case 66u:
				if (ChatContentGuildRecruit_ == null)
				{
					ChatContentGuildRecruit_ = new ProChatContentGuildRecruit();
				}
				p1.ReadMessage(ChatContentGuildRecruit_);
				break;
			case 74u:
				if (ChatContentSharedBattleReportCommon_ == null)
				{
					ChatContentSharedBattleReportCommon_ = new ProChatContentSharedBattleReportCommon();
				}
				p1.ReadMessage(ChatContentSharedBattleReportCommon_);
				break;
			}
		}
	}
}
