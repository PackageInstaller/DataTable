using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ComposeItemAck : IMessage<ComposeItemAck>, IMessage, IEquatable<ComposeItemAck>, IDeepCloneable<ComposeItemAck>
{
	private static readonly MessageParser<ComposeItemAck> _parser = new MessageParser<ComposeItemAck>(() => new ComposeItemAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RecipeIdFieldNumber = 2;

	private int RecipeId_;

	public const int CountFieldNumber = 3;

	private int Count_;

	public const int OutputItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_OutputItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> OutputItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ComposeItemAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ComposeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public RepeatedField<ProBagItemInfo> OutputItems => OutputItems_;

	[DebuggerNonUserCode]
	public ComposeItemAck()
	{
	}

	[DebuggerNonUserCode]
	public ComposeItemAck(ComposeItemAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RecipeId_ = p1.RecipeId_;
		Count_ = p1.Count_;
		OutputItems_ = p1.OutputItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ComposeItemAck Clone()
	{
		return new ComposeItemAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ComposeItemAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ComposeItemAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (RecipeId != p1.RecipeId)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (!OutputItems_.Equals(p1.OutputItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (RecipeId != 0)
		{
			num ^= RecipeId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		num ^= OutputItems_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (RecipeId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RecipeId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Count);
		}
		OutputItems_.WriteTo(p1, _repeated_OutputItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (RecipeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecipeId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		num += OutputItems_.CalculateSize(_repeated_OutputItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ComposeItemAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.RecipeId != 0)
			{
				RecipeId = p1.RecipeId;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			OutputItems_.Add(p1.OutputItems_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				RecipeId = p1.ReadInt32();
				break;
			case 24u:
				Count = p1.ReadInt32();
				break;
			case 34u:
				OutputItems_.AddEntriesFrom(p1, _repeated_OutputItems_codec);
				break;
			}
		}
	}
}
