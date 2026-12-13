using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CloudGalleryBattleResetReq : IMessage<CloudGalleryBattleResetReq>, IMessage, IEquatable<CloudGalleryBattleResetReq>, IDeepCloneable<CloudGalleryBattleResetReq>
{
	private static readonly MessageParser<CloudGalleryBattleResetReq> _parser = new MessageParser<CloudGalleryBattleResetReq>(() => new CloudGalleryBattleResetReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	[DebuggerNonUserCode]
	public static MessageParser<CloudGalleryBattleResetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CloudGalleryReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleResetReq()
	{
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleResetReq(CloudGalleryBattleResetReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryBattleResetReq Clone()
	{
		return new CloudGalleryBattleResetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CloudGalleryBattleResetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryBattleResetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryBattleResetReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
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
				EntryId = _1.ReadInt32();
			}
		}
	}
}
