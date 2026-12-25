using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MountainDialogInfo : IMessage<MountainDialogInfo>, IMessage, IEquatable<MountainDialogInfo>, IDeepCloneable<MountainDialogInfo>
{
	private static readonly MessageParser<MountainDialogInfo> _parser = new MessageParser<MountainDialogInfo>(() => new MountainDialogInfo());

	private UnknownFieldSet _unknownFields;

	public const int StrFieldNumber = 1;

	private string Str_ = "";

	public const int DialogIdFieldNumber = 2;

	private int DialogId_;

	public const int MountainItemIdFieldNumber = 3;

	private int MountainItemId_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainDialogInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(157);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Str
	{
		get
		{
			return Str_;
		}
		set
		{
			Str_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int DialogId
	{
		get
		{
			return DialogId_;
		}
		set
		{
			DialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MountainItemId
	{
		get
		{
			return MountainItemId_;
		}
		set
		{
			MountainItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainDialogInfo()
	{
	}

	[DebuggerNonUserCode]
	public MountainDialogInfo(MountainDialogInfo p1)
		: this()
	{
		Str_ = p1.Str_;
		DialogId_ = p1.DialogId_;
		MountainItemId_ = p1.MountainItemId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainDialogInfo Clone()
	{
		return new MountainDialogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MountainDialogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainDialogInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Str != p1.Str)
		{
			return false;
		}
		if (DialogId != p1.DialogId)
		{
			return false;
		}
		if (MountainItemId != p1.MountainItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Str.Length != 0)
		{
			num ^= Str.GetHashCode();
		}
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
		}
		if (MountainItemId != 0)
		{
			num ^= MountainItemId.GetHashCode();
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
		if (Str.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Str);
		}
		if (DialogId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DialogId);
		}
		if (MountainItemId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MountainItemId);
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
		if (Str.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Str);
		}
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
		}
		if (MountainItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MountainItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainDialogInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Str.Length != 0)
			{
				Str = p1.Str;
			}
			if (p1.DialogId != 0)
			{
				DialogId = p1.DialogId;
			}
			if (p1.MountainItemId != 0)
			{
				MountainItemId = p1.MountainItemId;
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
			case 10u:
				Str = string.Intern(p1.ReadString());
				break;
			case 16u:
				DialogId = p1.ReadInt32();
				break;
			case 24u:
				MountainItemId = p1.ReadInt32();
				break;
			}
		}
	}
}
