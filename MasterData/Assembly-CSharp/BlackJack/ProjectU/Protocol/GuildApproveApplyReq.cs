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
	public GuildApproveApplyReq(GuildApproveApplyReq p1)
		: this()
	{
		ApplyUser_ = p1.ApplyUser_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildApproveApplyReq Clone()
	{
		return new GuildApproveApplyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildApproveApplyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildApproveApplyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ApplyUser != p1.ApplyUser)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ApplyUser.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(ApplyUser);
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
	public void MergeFrom(GuildApproveApplyReq p1)
	{
		if (p1 != null)
		{
			if (p1.ApplyUser.Length != 0)
			{
				ApplyUser = p1.ApplyUser;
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
				ApplyUser = p1.ReadString();
			}
		}
	}
}
