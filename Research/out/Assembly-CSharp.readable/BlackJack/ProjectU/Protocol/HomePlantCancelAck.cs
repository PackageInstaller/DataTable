using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomePlantCancelAck : IMessage<HomePlantCancelAck>, IMessage, IEquatable<HomePlantCancelAck>, IDeepCloneable<HomePlantCancelAck>
{
	private static readonly MessageParser<HomePlantCancelAck> _parser = new MessageParser<HomePlantCancelAck>(() => new HomePlantCancelAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BuildingIdFieldNumber = 2;

	private int BuildingId_;

	public const int IndexFieldNumber = 3;

	private int Index_;

	public const int BackItemsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BackItems_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BackItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomePlantCancelAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(26);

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
	public int BuildingId
	{
		get
		{
			return BuildingId_;
		}
		set
		{
			BuildingId_ = value;
		}
	}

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
	public RepeatedField<ProBagItemInfo> BackItems => BackItems_;

	[DebuggerNonUserCode]
	public HomePlantCancelAck()
	{
	}

	[DebuggerNonUserCode]
	public HomePlantCancelAck(HomePlantCancelAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BuildingId_ = p1.BuildingId_;
		Index_ = p1.Index_;
		BackItems_ = p1.BackItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomePlantCancelAck Clone()
	{
		return new HomePlantCancelAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomePlantCancelAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomePlantCancelAck p1)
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
		if (BuildingId != p1.BuildingId)
		{
			return false;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (!BackItems_.Equals(p1.BackItems_))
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
		if (BuildingId != 0)
		{
			num ^= BuildingId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		num ^= BackItems_.GetHashCode();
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
		if (BuildingId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BuildingId);
		}
		if (Index != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Index);
		}
		BackItems_.WriteTo(p1, _repeated_BackItems_codec);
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
		if (BuildingId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuildingId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		num += BackItems_.CalculateSize(_repeated_BackItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomePlantCancelAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BuildingId != 0)
			{
				BuildingId = p1.BuildingId;
			}
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			BackItems_.Add(p1.BackItems_);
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
				BuildingId = p1.ReadInt32();
				break;
			case 24u:
				Index = p1.ReadInt32();
				break;
			case 34u:
				BackItems_.AddEntriesFrom(p1, _repeated_BackItems_codec);
				break;
			}
		}
	}
}
