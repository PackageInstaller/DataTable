using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiToolInfo : IMessage<ProTaiWuXiShuaiToolInfo>, IMessage, IEquatable<ProTaiWuXiShuaiToolInfo>, IDeepCloneable<ProTaiWuXiShuaiToolInfo>
{
	private static readonly MessageParser<ProTaiWuXiShuaiToolInfo> _parser = new MessageParser<ProTaiWuXiShuaiToolInfo>(() => new ProTaiWuXiShuaiToolInfo());

	private UnknownFieldSet _unknownFields;

	public const int ToolIdFieldNumber = 1;

	private int ToolId_;

	public const int CountFieldNumber = 2;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiToolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ToolId
	{
		get
		{
			return ToolId_;
		}
		set
		{
			ToolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiToolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiToolInfo(ProTaiWuXiShuaiToolInfo p1)
		: this()
	{
		ToolId_ = p1.ToolId_;
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiToolInfo Clone()
	{
		return new ProTaiWuXiShuaiToolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiToolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiToolInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ToolId != p1.ToolId)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ToolId != 0)
		{
			num ^= ToolId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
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
		if (ToolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ToolId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Count);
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
		if (ToolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToolId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiToolInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ToolId != 0)
			{
				ToolId = p1.ToolId;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ToolId = p1.ReadInt32();
				break;
			case 16u:
				Count = p1.ReadInt32();
				break;
			}
		}
	}
}
