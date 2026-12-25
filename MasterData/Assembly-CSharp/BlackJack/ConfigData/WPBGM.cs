using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class WPBGM : IMessage<WPBGM>, IMessage, IEquatable<WPBGM>, IDeepCloneable<WPBGM>
{
	private static readonly MessageParser<WPBGM> _parser = new MessageParser<WPBGM>(() => new WPBGM());

	private UnknownFieldSet _unknownFields;

	public const int WPIDFieldNumber = 1;

	private int WPID_;

	public const int BGMFieldNumber = 2;

	private string BGM_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<WPBGM> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(240);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int WPID
	{
		get
		{
			return WPID_;
		}
		set
		{
			WPID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BGM
	{
		get
		{
			return BGM_;
		}
		set
		{
			BGM_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public WPBGM()
	{
	}

	[DebuggerNonUserCode]
	public WPBGM(WPBGM p1)
		: this()
	{
		WPID_ = p1.WPID_;
		BGM_ = p1.BGM_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WPBGM Clone()
	{
		return new WPBGM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WPBGM);
	}

	[DebuggerNonUserCode]
	public bool Equals(WPBGM p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (WPID != p1.WPID)
		{
			return false;
		}
		if (BGM != p1.BGM)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (WPID != 0)
		{
			num ^= WPID.GetHashCode();
		}
		if (BGM.Length != 0)
		{
			num ^= BGM.GetHashCode();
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
		if (WPID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(WPID);
		}
		if (BGM.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(BGM);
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
		if (WPID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WPID);
		}
		if (BGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGM);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WPBGM p1)
	{
		if (p1 != null)
		{
			if (p1.WPID != 0)
			{
				WPID = p1.WPID;
			}
			if (p1.BGM.Length != 0)
			{
				BGM = p1.BGM;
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
				WPID = p1.ReadInt32();
				break;
			case 18u:
				BGM = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
