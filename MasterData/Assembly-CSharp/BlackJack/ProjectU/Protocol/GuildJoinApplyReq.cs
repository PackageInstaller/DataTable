using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildJoinApplyReq : IMessage<GuildJoinApplyReq>, IMessage, IEquatable<GuildJoinApplyReq>, IDeepCloneable<GuildJoinApplyReq>
{
	private static readonly MessageParser<GuildJoinApplyReq> _parser = new MessageParser<GuildJoinApplyReq>(() => new GuildJoinApplyReq());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildJoinApplyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildJoinApplyReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildJoinApplyReq(GuildJoinApplyReq _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildJoinApplyReq Clone()
	{
		return new GuildJoinApplyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildJoinApplyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildJoinApplyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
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
		if (GuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GuildId);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildJoinApplyReq _1)
	{
		if (_1 != null)
		{
			if (_1.GuildId != 0L)
			{
				GuildId = _1.GuildId;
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
				GuildId = _1.ReadUInt64();
			}
		}
	}
}
