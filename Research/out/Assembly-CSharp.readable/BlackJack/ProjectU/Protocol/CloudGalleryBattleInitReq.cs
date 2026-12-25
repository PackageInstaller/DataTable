using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CloudGalleryBattleInitReq : IMessage<CloudGalleryBattleInitReq>, IMessage, IEquatable<CloudGalleryBattleInitReq>, IDeepCloneable<CloudGalleryBattleInitReq>
{
	private static readonly MessageParser<CloudGalleryBattleInitReq> _parser = new MessageParser<CloudGalleryBattleInitReq>(() => new CloudGalleryBattleInitReq());

	private UnknownFieldSet _unknownFields;

	public const int DifficultyIdFieldNumber = 1;

	private int DifficultyId_;

	[DebuggerNonUserCode]
	public static MessageParser<CloudGalleryBattleInitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CloudGalleryReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CloudGalleryBattleInitReq()
	{
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleInitReq(CloudGalleryBattleInitReq p1)
		: this()
	{
		DifficultyId_ = p1.DifficultyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleInitReq Clone()
	{
		return new CloudGalleryBattleInitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CloudGalleryBattleInitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryBattleInitReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DifficultyId != p1.DifficultyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DifficultyId != 0)
		{
			num ^= DifficultyId.GetHashCode();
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
		if (DifficultyId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DifficultyId);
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
		if (DifficultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryBattleInitReq p1)
	{
		if (p1 != null)
		{
			if (p1.DifficultyId != 0)
			{
				DifficultyId = p1.DifficultyId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				DifficultyId = p1.ReadInt32();
			}
		}
	}
}
