using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SBSectOrganRepelInfo : IMessage<SBSectOrganRepelInfo>, IMessage, IEquatable<SBSectOrganRepelInfo>, IDeepCloneable<SBSectOrganRepelInfo>
{
	private static readonly MessageParser<SBSectOrganRepelInfo> _parser = new MessageParser<SBSectOrganRepelInfo>(() => new SBSectOrganRepelInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private int Type_;

	public const int FormFieldNumber = 2;

	private int Form_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectOrganRepelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(181);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Form
	{
		get
		{
			return Form_;
		}
		set
		{
			Form_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectOrganRepelInfo()
	{
	}

	[DebuggerNonUserCode]
	public SBSectOrganRepelInfo(SBSectOrganRepelInfo p1)
		: this()
	{
		Type_ = p1.Type_;
		Form_ = p1.Form_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectOrganRepelInfo Clone()
	{
		return new SBSectOrganRepelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectOrganRepelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectOrganRepelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (Form != p1.Form)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (Form != 0)
		{
			num ^= Form.GetHashCode();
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
		if (Type != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Type);
		}
		if (Form != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Form);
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
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (Form != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Form);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectOrganRepelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Type != 0)
			{
				Type = p1.Type;
			}
			if (p1.Form != 0)
			{
				Form = p1.Form;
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
				Type = p1.ReadInt32();
				break;
			case 16u:
				Form = p1.ReadInt32();
				break;
			}
		}
	}
}
