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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(178);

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
	public SBSectOrganRepelInfo(SBSectOrganRepelInfo _1)
		: this()
	{
		Type_ = _1.Type_;
		Form_ = _1.Form_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectOrganRepelInfo Clone()
	{
		return new SBSectOrganRepelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SBSectOrganRepelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectOrganRepelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (Form != _1.Form)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Type != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Type);
		}
		if (Form != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Form);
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
	public void MergeFrom(SBSectOrganRepelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Type != 0)
			{
				Type = _1.Type;
			}
			if (_1.Form != 0)
			{
				Form = _1.Form;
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
				Type = _1.ReadInt32();
				break;
			case 16u:
				Form = _1.ReadInt32();
				break;
			}
		}
	}
}
