using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CloudGalleryBattleInitAck : IMessage<CloudGalleryBattleInitAck>, IMessage, IEquatable<CloudGalleryBattleInitAck>, IDeepCloneable<CloudGalleryBattleInitAck>
{
	private static readonly MessageParser<CloudGalleryBattleInitAck> _parser = new MessageParser<CloudGalleryBattleInitAck>(() => new CloudGalleryBattleInitAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int DifficultyIdFieldNumber = 2;

	private int DifficultyId_;

	public const int LevelIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_LevelIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> LevelIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CloudGalleryBattleInitAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CloudGalleryReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int DifficultyId
	{
		get
		{
			return DifficultyId_;
		}
		set
		{
			DifficultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIdList => LevelIdList_;

	[DebuggerNonUserCode]
	public CloudGalleryBattleInitAck()
	{
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleInitAck(CloudGalleryBattleInitAck p1)
		: this()
	{
		Result_ = p1.Result_;
		DifficultyId_ = p1.DifficultyId_;
		LevelIdList_ = p1.LevelIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleInitAck Clone()
	{
		return new CloudGalleryBattleInitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CloudGalleryBattleInitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryBattleInitAck p1)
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
		if (DifficultyId != p1.DifficultyId)
		{
			return false;
		}
		if (!LevelIdList_.Equals(p1.LevelIdList_))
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
		if (DifficultyId != 0)
		{
			num ^= DifficultyId.GetHashCode();
		}
		num ^= LevelIdList_.GetHashCode();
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
		if (DifficultyId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DifficultyId);
		}
		LevelIdList_.WriteTo(p1, _repeated_LevelIdList_codec);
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
		if (DifficultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyId);
		}
		num += LevelIdList_.CalculateSize(_repeated_LevelIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryBattleInitAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.DifficultyId != 0)
			{
				DifficultyId = p1.DifficultyId;
			}
			LevelIdList_.Add(p1.LevelIdList_);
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
				DifficultyId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				LevelIdList_.AddEntriesFrom(p1, _repeated_LevelIdList_codec);
				break;
			}
		}
	}
}
