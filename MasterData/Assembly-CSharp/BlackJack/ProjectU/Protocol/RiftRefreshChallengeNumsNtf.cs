using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftRefreshChallengeNumsNtf : IMessage<RiftRefreshChallengeNumsNtf>, IMessage, IEquatable<RiftRefreshChallengeNumsNtf>, IDeepCloneable<RiftRefreshChallengeNumsNtf>
{
	private static readonly MessageParser<RiftRefreshChallengeNumsNtf> _parser = new MessageParser<RiftRefreshChallengeNumsNtf>(() => new RiftRefreshChallengeNumsNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftRefreshChallengeNumsNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftRefreshChallengeNumsNtf()
	{
	}

	[DebuggerNonUserCode]
	public RiftRefreshChallengeNumsNtf(RiftRefreshChallengeNumsNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftRefreshChallengeNumsNtf Clone()
	{
		return new RiftRefreshChallengeNumsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftRefreshChallengeNumsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftRefreshChallengeNumsNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftRefreshChallengeNumsNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Version = p1.ReadInt32();
			}
		}
	}
}
