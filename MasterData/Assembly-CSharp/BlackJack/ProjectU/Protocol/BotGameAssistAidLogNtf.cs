using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameAssistAidLogNtf : IMessage<BotGameAssistAidLogNtf>, IMessage, IEquatable<BotGameAssistAidLogNtf>, IDeepCloneable<BotGameAssistAidLogNtf>
{
	private static readonly MessageParser<BotGameAssistAidLogNtf> _parser = new MessageParser<BotGameAssistAidLogNtf>(() => new BotGameAssistAidLogNtf());

	private UnknownFieldSet _unknownFields;

	public const int LogInfoFieldNumber = 1;

	private ProBotGameAidLogInfo LogInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameAssistAidLogNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameAssistanceReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBotGameAidLogInfo LogInfo
	{
		get
		{
			return LogInfo_;
		}
		set
		{
			LogInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameAssistAidLogNtf()
	{
	}

	[DebuggerNonUserCode]
	public BotGameAssistAidLogNtf(BotGameAssistAidLogNtf _1)
		: this()
	{
		LogInfo_ = ((_1.LogInfo_ != null) ? _1.LogInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameAssistAidLogNtf Clone()
	{
		return new BotGameAssistAidLogNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameAssistAidLogNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameAssistAidLogNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(LogInfo, _1.LogInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LogInfo_ != null)
		{
			num ^= LogInfo.GetHashCode();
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
		if (LogInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(LogInfo);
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
		if (LogInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LogInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameAssistAidLogNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LogInfo_ != null)
		{
			if (LogInfo_ == null)
			{
				LogInfo_ = new ProBotGameAidLogInfo();
			}
			LogInfo.MergeFrom(_1.LogInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (LogInfo_ == null)
			{
				LogInfo_ = new ProBotGameAidLogInfo();
			}
			_1.ReadMessage(LogInfo_);
		}
	}
}
