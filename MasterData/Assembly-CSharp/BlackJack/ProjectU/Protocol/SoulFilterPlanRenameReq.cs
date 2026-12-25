using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulFilterPlanRenameReq : IMessage<SoulFilterPlanRenameReq>, IMessage, IEquatable<SoulFilterPlanRenameReq>, IDeepCloneable<SoulFilterPlanRenameReq>
{
	private static readonly MessageParser<SoulFilterPlanRenameReq> _parser = new MessageParser<SoulFilterPlanRenameReq>(() => new SoulFilterPlanRenameReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int NewNameFieldNumber = 2;

	private string NewName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<SoulFilterPlanRenameReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NewName
	{
		get
		{
			return NewName_;
		}
		set
		{
			NewName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanRenameReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanRenameReq(SoulFilterPlanRenameReq p1)
		: this()
	{
		Index_ = p1.Index_;
		NewName_ = p1.NewName_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanRenameReq Clone()
	{
		return new SoulFilterPlanRenameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulFilterPlanRenameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanRenameReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (NewName != p1.NewName)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (NewName.Length != 0)
		{
			num ^= NewName.GetHashCode();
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
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (NewName.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(NewName);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (NewName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NewName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulFilterPlanRenameReq p1)
	{
		if (p1 != null)
		{
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.NewName.Length != 0)
			{
				NewName = p1.NewName;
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
				Index = p1.ReadInt32();
				break;
			case 18u:
				NewName = p1.ReadString();
				break;
			}
		}
	}
}
