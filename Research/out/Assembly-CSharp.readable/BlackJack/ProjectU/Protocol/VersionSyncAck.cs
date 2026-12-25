using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VersionSyncAck : IMessage<VersionSyncAck>, IMessage, IEquatable<VersionSyncAck>, IDeepCloneable<VersionSyncAck>
{
	private static readonly MessageParser<VersionSyncAck> _parser = new MessageParser<VersionSyncAck>(() => new VersionSyncAck());

	private UnknownFieldSet _unknownFields;

	public const int ServerVersionFieldNumber = 1;

	private string ServerVersion_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<VersionSyncAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MiscReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string ServerVersion
	{
		get
		{
			return ServerVersion_;
		}
		set
		{
			ServerVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public VersionSyncAck()
	{
	}

	[DebuggerNonUserCode]
	public VersionSyncAck(VersionSyncAck p1)
		: this()
	{
		ServerVersion_ = p1.ServerVersion_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VersionSyncAck Clone()
	{
		return new VersionSyncAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as VersionSyncAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(VersionSyncAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ServerVersion != p1.ServerVersion)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ServerVersion.Length != 0)
		{
			num ^= ServerVersion.GetHashCode();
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
		if (ServerVersion.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(ServerVersion);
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
		if (ServerVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VersionSyncAck p1)
	{
		if (p1 != null)
		{
			if (p1.ServerVersion.Length != 0)
			{
				ServerVersion = p1.ServerVersion;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			}
			else
			{
				ServerVersion = p1.ReadString();
			}
		}
	}
}
