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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(235);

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
	public WPBGM(WPBGM _1)
		: this()
	{
		WPID_ = _1.WPID_;
		BGM_ = _1.BGM_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WPBGM Clone()
	{
		return new WPBGM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WPBGM);
	}

	[DebuggerNonUserCode]
	public bool Equals(WPBGM _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (WPID != _1.WPID)
		{
			return false;
		}
		if (BGM != _1.BGM)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (WPID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(WPID);
		}
		if (BGM.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(BGM);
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
	public void MergeFrom(WPBGM _1)
	{
		if (_1 != null)
		{
			if (_1.WPID != 0)
			{
				WPID = _1.WPID;
			}
			if (_1.BGM.Length != 0)
			{
				BGM = _1.BGM;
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
				WPID = _1.ReadInt32();
				break;
			case 18u:
				BGM = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
