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
	public SoulFilterPlanRenameReq(SoulFilterPlanRenameReq _1)
		: this()
	{
		Index_ = _1.Index_;
		NewName_ = _1.NewName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulFilterPlanRenameReq Clone()
	{
		return new SoulFilterPlanRenameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulFilterPlanRenameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulFilterPlanRenameReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (NewName != _1.NewName)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
		}
		if (NewName.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(NewName);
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
	public void MergeFrom(SoulFilterPlanRenameReq _1)
	{
		if (_1 != null)
		{
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.NewName.Length != 0)
			{
				NewName = _1.NewName;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Index = _1.ReadInt32();
				break;
			case 18u:
				NewName = _1.ReadString();
				break;
			}
		}
	}
}
