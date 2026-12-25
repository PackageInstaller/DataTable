using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildNameModifyReq : IMessage<GuildNameModifyReq>, IMessage, IEquatable<GuildNameModifyReq>, IDeepCloneable<GuildNameModifyReq>
{
	private static readonly MessageParser<GuildNameModifyReq> _parser = new MessageParser<GuildNameModifyReq>(() => new GuildNameModifyReq());

	private UnknownFieldSet _unknownFields;

	public const int GuildNameFieldNumber = 1;

	private string GuildName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GuildNameModifyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string GuildName
	{
		get
		{
			return GuildName_;
		}
		set
		{
			GuildName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GuildNameModifyReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildNameModifyReq(GuildNameModifyReq p1)
		: this()
	{
		GuildName_ = p1.GuildName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildNameModifyReq Clone()
	{
		return new GuildNameModifyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildNameModifyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildNameModifyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GuildName != p1.GuildName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildName.Length != 0)
		{
			num ^= GuildName.GetHashCode();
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
		if (GuildName.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(GuildName);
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
		if (GuildName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GuildName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildNameModifyReq p1)
	{
		if (p1 != null)
		{
			if (p1.GuildName.Length != 0)
			{
				GuildName = p1.GuildName;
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
				GuildName = p1.ReadString();
			}
		}
	}
}
