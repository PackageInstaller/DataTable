using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProULRBoxInfo : IMessage<ProULRBoxInfo>, IMessage, IEquatable<ProULRBoxInfo>, IDeepCloneable<ProULRBoxInfo>
{
	private static readonly MessageParser<ProULRBoxInfo> _parser = new MessageParser<ProULRBoxInfo>(() => new ProULRBoxInfo());

	private UnknownFieldSet _unknownFields;

	public const int BoxIdFieldNumber = 1;

	private int BoxId_;

	public const int UnlockDateFieldNumber = 2;

	private long UnlockDate_;

	public const int ULRVersionFieldNumber = 3;

	private bool ULRVersion_;

	[DebuggerNonUserCode]
	public static MessageParser<ProULRBoxInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ULRBoxReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BoxId
	{
		get
		{
			return BoxId_;
		}
		set
		{
			BoxId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long UnlockDate
	{
		get
		{
			return UnlockDate_;
		}
		set
		{
			UnlockDate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ULRVersion
	{
		get
		{
			return ULRVersion_;
		}
		set
		{
			ULRVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProULRBoxInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProULRBoxInfo(ProULRBoxInfo _1)
		: this()
	{
		BoxId_ = _1.BoxId_;
		UnlockDate_ = _1.UnlockDate_;
		ULRVersion_ = _1.ULRVersion_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProULRBoxInfo Clone()
	{
		return new ProULRBoxInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProULRBoxInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProULRBoxInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BoxId != _1.BoxId)
		{
			return false;
		}
		if (UnlockDate != _1.UnlockDate)
		{
			return false;
		}
		if (ULRVersion != _1.ULRVersion)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BoxId != 0)
		{
			num ^= BoxId.GetHashCode();
		}
		if (UnlockDate != 0L)
		{
			num ^= UnlockDate.GetHashCode();
		}
		if (ULRVersion)
		{
			num ^= ULRVersion.GetHashCode();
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
		if (BoxId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BoxId);
		}
		if (UnlockDate != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(UnlockDate);
		}
		if (ULRVersion)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(ULRVersion);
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
		if (BoxId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxId);
		}
		if (UnlockDate != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockDate);
		}
		if (ULRVersion)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProULRBoxInfo _1)
	{
		if (_1 != null)
		{
			if (_1.BoxId != 0)
			{
				BoxId = _1.BoxId;
			}
			if (_1.UnlockDate != 0L)
			{
				UnlockDate = _1.UnlockDate;
			}
			if (_1.ULRVersion)
			{
				ULRVersion = _1.ULRVersion;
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
				BoxId = _1.ReadInt32();
				break;
			case 16u:
				UnlockDate = _1.ReadInt64();
				break;
			case 24u:
				ULRVersion = _1.ReadBool();
				break;
			}
		}
	}
}
