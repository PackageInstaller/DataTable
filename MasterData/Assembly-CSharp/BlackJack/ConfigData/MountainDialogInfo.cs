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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(154);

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
	public MountainDialogInfo(MountainDialogInfo _1)
		: this()
	{
		Str_ = _1.Str_;
		DialogId_ = _1.DialogId_;
		MountainItemId_ = _1.MountainItemId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainDialogInfo Clone()
	{
		return new MountainDialogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainDialogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainDialogInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Str != _1.Str)
		{
			return false;
		}
		if (DialogId != _1.DialogId)
		{
			return false;
		}
		if (MountainItemId != _1.MountainItemId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Str.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Str);
		}
		if (DialogId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DialogId);
		}
		if (MountainItemId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MountainItemId);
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
	public void MergeFrom(MountainDialogInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Str.Length != 0)
			{
				Str = _1.Str;
			}
			if (_1.DialogId != 0)
			{
				DialogId = _1.DialogId;
			}
			if (_1.MountainItemId != 0)
			{
				MountainItemId = _1.MountainItemId;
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
			case 10u:
				Str = string.Intern(_1.ReadString());
				break;
			case 16u:
				DialogId = _1.ReadInt32();
				break;
			case 24u:
				MountainItemId = _1.ReadInt32();
				break;
			}
		}
	}
}
