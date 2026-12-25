using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VersionSyncReq : IMessage<VersionSyncReq>, IMessage, IEquatable<VersionSyncReq>, IDeepCloneable<VersionSyncReq>
{
	private static readonly MessageParser<VersionSyncReq> _parser = new MessageParser<VersionSyncReq>(() => new VersionSyncReq());

	private UnknownFieldSet _unknownFields;

	public const int ClientVersionFieldNumber = 1;

	private string ClientVersion_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<VersionSyncReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MiscReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string ClientVersion
	{
		get
		{
			return ClientVersion_;
		}
		set
		{
			ClientVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public VersionSyncReq()
	{
	}

	[DebuggerNonUserCode]
	public VersionSyncReq(VersionSyncReq p1)
		: this()
	{
		ClientVersion_ = p1.ClientVersion_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VersionSyncReq Clone()
	{
		return new VersionSyncReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as VersionSyncReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(VersionSyncReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ClientVersion != p1.ClientVersion)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ClientVersion.Length != 0)
		{
			num ^= ClientVersion.GetHashCode();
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
		if (ClientVersion.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(ClientVersion);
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
		if (ClientVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VersionSyncReq p1)
	{
		if (p1 != null)
		{
			if (p1.ClientVersion.Length != 0)
			{
				ClientVersion = p1.ClientVersion;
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
				ClientVersion = p1.ReadString();
			}
		}
	}
}
