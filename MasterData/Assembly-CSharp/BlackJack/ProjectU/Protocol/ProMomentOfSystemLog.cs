using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMomentOfSystemLog : IMessage<ProMomentOfSystemLog>, IMessage, IEquatable<ProMomentOfSystemLog>, IDeepCloneable<ProMomentOfSystemLog>
{
	private static readonly MessageParser<ProMomentOfSystemLog> _parser = new MessageParser<ProMomentOfSystemLog>(() => new ProMomentOfSystemLog());

	private UnknownFieldSet _unknownFields;

	public const int LogInfoFieldNumber = 1;

	private ProGuildLogInfo LogInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMomentOfSystemLog> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildLogInfo LogInfo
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
	public ProMomentOfSystemLog()
	{
	}

	[DebuggerNonUserCode]
	public ProMomentOfSystemLog(ProMomentOfSystemLog p1)
		: this()
	{
		LogInfo_ = ((p1.LogInfo_ != null) ? p1.LogInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMomentOfSystemLog Clone()
	{
		return new ProMomentOfSystemLog(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMomentOfSystemLog);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMomentOfSystemLog p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(LogInfo, p1.LogInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LogInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(LogInfo);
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
	public void MergeFrom(ProMomentOfSystemLog p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.LogInfo_ != null)
		{
			if (LogInfo_ == null)
			{
				LogInfo_ = new ProGuildLogInfo();
			}
			LogInfo.MergeFrom(p1.LogInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (LogInfo_ == null)
			{
				LogInfo_ = new ProGuildLogInfo();
			}
			p1.ReadMessage(LogInfo_);
		}
	}
}
