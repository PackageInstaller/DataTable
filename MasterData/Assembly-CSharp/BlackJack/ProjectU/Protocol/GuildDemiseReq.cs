using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildDemiseReq : IMessage<GuildDemiseReq>, IMessage, IEquatable<GuildDemiseReq>, IDeepCloneable<GuildDemiseReq>
{
	private static readonly MessageParser<GuildDemiseReq> _parser = new MessageParser<GuildDemiseReq>(() => new GuildDemiseReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetUserIdFieldNumber = 1;

	private string TargetUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GuildDemiseReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(66);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string TargetUserId
	{
		get
		{
			return TargetUserId_;
		}
		set
		{
			TargetUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GuildDemiseReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildDemiseReq(GuildDemiseReq _1)
		: this()
	{
		TargetUserId_ = _1.TargetUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildDemiseReq Clone()
	{
		return new GuildDemiseReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildDemiseReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildDemiseReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TargetUserId != _1.TargetUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetUserId.Length != 0)
		{
			num ^= TargetUserId.GetHashCode();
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
		if (TargetUserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(TargetUserId);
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
		if (TargetUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TargetUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildDemiseReq _1)
	{
		if (_1 != null)
		{
			if (_1.TargetUserId.Length != 0)
			{
				TargetUserId = _1.TargetUserId;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				TargetUserId = _1.ReadString();
			}
		}
	}
}
