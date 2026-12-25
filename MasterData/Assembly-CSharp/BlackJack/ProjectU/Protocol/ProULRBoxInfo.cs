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
	public ProULRBoxInfo(ProULRBoxInfo p1)
		: this()
	{
		BoxId_ = p1.BoxId_;
		UnlockDate_ = p1.UnlockDate_;
		ULRVersion_ = p1.ULRVersion_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProULRBoxInfo Clone()
	{
		return new ProULRBoxInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProULRBoxInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProULRBoxInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BoxId != p1.BoxId)
		{
			return false;
		}
		if (UnlockDate != p1.UnlockDate)
		{
			return false;
		}
		if (ULRVersion != p1.ULRVersion)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (BoxId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BoxId);
		}
		if (UnlockDate != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(UnlockDate);
		}
		if (ULRVersion)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(ULRVersion);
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
	public void MergeFrom(ProULRBoxInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BoxId != 0)
			{
				BoxId = p1.BoxId;
			}
			if (p1.UnlockDate != 0L)
			{
				UnlockDate = p1.UnlockDate;
			}
			if (p1.ULRVersion)
			{
				ULRVersion = p1.ULRVersion;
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
				BoxId = p1.ReadInt32();
				break;
			case 16u:
				UnlockDate = p1.ReadInt64();
				break;
			case 24u:
				ULRVersion = p1.ReadBool();
				break;
			}
		}
	}
}
