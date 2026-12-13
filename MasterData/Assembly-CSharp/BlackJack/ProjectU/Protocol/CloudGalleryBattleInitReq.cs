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
	public CloudGalleryBattleInitReq(CloudGalleryBattleInitReq _1)
		: this()
	{
		DifficultyId_ = _1.DifficultyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleInitReq Clone()
	{
		return new CloudGalleryBattleInitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CloudGalleryBattleInitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryBattleInitReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DifficultyId != _1.DifficultyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (DifficultyId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DifficultyId);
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
	public void MergeFrom(CloudGalleryBattleInitReq _1)
	{
		if (_1 != null)
		{
			if (_1.DifficultyId != 0)
			{
				DifficultyId = _1.DifficultyId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				DifficultyId = _1.ReadInt32();
			}
		}
	}
}
