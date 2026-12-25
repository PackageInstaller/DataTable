using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ComposeItemReq : IMessage<ComposeItemReq>, IMessage, IEquatable<ComposeItemReq>, IDeepCloneable<ComposeItemReq>
{
	private static readonly MessageParser<ComposeItemReq> _parser = new MessageParser<ComposeItemReq>(() => new ComposeItemReq());

	private UnknownFieldSet _unknownFields;

	public const int RecipeIdFieldNumber = 1;

	private int RecipeId_;

	public const int CountFieldNumber = 2;

	private int Count_;

	[DebuggerNonUserCode]
	public static MessageParser<ComposeItemReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RecipeId
	{
		get
		{
			return RecipeId_;
		}
		set
		{
			RecipeId_ = value;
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
	public ComposeItemReq()
	{
	}

	[DebuggerNonUserCode]
	public ComposeItemReq(ComposeItemReq p1)
		: this()
	{
		RecipeId_ = p1.RecipeId_;
		Count_ = p1.Count_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ComposeItemReq Clone()
	{
		return new ComposeItemReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ComposeItemReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ComposeItemReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RecipeId != p1.RecipeId)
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
		if (RecipeId != 0)
		{
			num ^= RecipeId.GetHashCode();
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
		if (RecipeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RecipeId);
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
		if (RecipeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecipeId);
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
	public void MergeFrom(ComposeItemReq p1)
	{
		if (p1 != null)
		{
			if (p1.RecipeId != 0)
			{
				RecipeId = p1.RecipeId;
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
				RecipeId = p1.ReadInt32();
				break;
			case 16u:
				Count = p1.ReadInt32();
				break;
			}
		}
	}
}
