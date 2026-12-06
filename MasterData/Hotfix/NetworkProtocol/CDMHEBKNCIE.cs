using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CDMHEBKNCIE : IMessage<CDMHEBKNCIE>, IMessage, IEquatable<CDMHEBKNCIE>, IDeepCloneable<CDMHEBKNCIE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CDMHEBKNCIE> MMNJJHHIGGP = new MessageParser<CDMHEBKNCIE>(() => new CDMHEBKNCIE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int PACPDJECJAL = 3;

	private uint EDIDEDGJCGF;

	public const int FHMCKMIIDHH = 4;

	private uint LECAPOAIGFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CDMHEBKNCIE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LBPJKPPNHCF
	{
		get
		{
			return EDIDEDGJCGF;
		}
		set
		{
			EDIDEDGJCGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HFIBKNHBNNB
	{
		get
		{
			return LECAPOAIGFA;
		}
		set
		{
			LECAPOAIGFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (LBPJKPPNHCF != 0)
		{
			num ^= LBPJKPPNHCF.GetHashCode();
		}
		if (HFIBKNHBNNB != 0)
		{
			num ^= HFIBKNHBNNB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDMHEBKNCIE Clone()
	{
		return new CDMHEBKNCIE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDMHEBKNCIE(CDMHEBKNCIE FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		EDIDEDGJCGF = FAGMGGJEEDO.EDIDEDGJCGF;
		LECAPOAIGFA = FAGMGGJEEDO.LECAPOAIGFA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CDMHEBKNCIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.LBPJKPPNHCF != 0)
			{
				LBPJKPPNHCF = FAGMGGJEEDO.LBPJKPPNHCF;
			}
			if (FAGMGGJEEDO.HFIBKNHBNNB != 0)
			{
				HFIBKNHBNNB = FAGMGGJEEDO.HFIBKNHBNNB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (LBPJKPPNHCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBPJKPPNHCF);
		}
		if (HFIBKNHBNNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFIBKNHBNNB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CDMHEBKNCIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (LBPJKPPNHCF != FAGMGGJEEDO.LBPJKPPNHCF)
		{
			return false;
		}
		if (HFIBKNHBNNB != FAGMGGJEEDO.HFIBKNHBNNB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (LBPJKPPNHCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LBPJKPPNHCF);
		}
		if (HFIBKNHBNNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HFIBKNHBNNB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDMHEBKNCIE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LBPJKPPNHCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HFIBKNHBNNB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDMHEBKNCIE);
	}

	public uint KGGCAEPMFHB()
	{
		return 21206u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
