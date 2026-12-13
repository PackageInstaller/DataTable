using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildApproveApplyReq : IMessage<GuildApproveApplyReq>, IMessage, IEquatable<GuildApproveApplyReq>, IDeepCloneable<GuildApproveApplyReq>
{
	private static readonly MessageParser<GuildApproveApplyReq> _parser = new MessageParser<GuildApproveApplyReq>(() => new GuildApproveApplyReq());

	private UnknownFieldSet _unknownFields;

	public const int ApplyUserFieldNumber = 1;

	private string ApplyUser_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GuildApproveApplyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(42);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string ApplyUser
	{
		get
		{
			return ApplyUser_;
		}
		set
		{
			ApplyUser_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GuildApproveApplyReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildApproveApplyReq(GuildApproveApplyReq _1)
		: this()
	{
		ApplyUser_ = _1.ApplyUser_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildApproveApplyReq Clone()
	{
		return new GuildApproveApplyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildApproveApplyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildApproveApplyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ApplyUser != _1.ApplyUser)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ApplyUser.Length != 0)
		{
			num ^= ApplyUser.GetHashCode();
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
		if (ApplyUser.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(ApplyUser);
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
		if (ApplyUser.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ApplyUser);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildApproveApplyReq _1)
	{
		if (_1 != null)
		{
			if (_1.ApplyUser.Length != 0)
			{
				ApplyUser = _1.ApplyUser;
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
				ApplyUser = _1.ReadString();
			}
		}
	}
}
