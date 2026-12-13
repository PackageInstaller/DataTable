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
	public RiftRefreshChallengeNumsNtf(RiftRefreshChallengeNumsNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftRefreshChallengeNumsNtf Clone()
	{
		return new RiftRefreshChallengeNumsNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftRefreshChallengeNumsNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftRefreshChallengeNumsNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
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
	public void MergeFrom(RiftRefreshChallengeNumsNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Version = _1.ReadInt32();
			}
		}
	}
}
