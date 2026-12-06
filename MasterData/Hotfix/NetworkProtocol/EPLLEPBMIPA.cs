using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EPLLEPBMIPA : IMessage<EPLLEPBMIPA>, IMessage, IEquatable<EPLLEPBMIPA>, IDeepCloneable<EPLLEPBMIPA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EPLLEPBMIPA> MMNJJHHIGGP = new MessageParser<EPLLEPBMIPA>(() => new EPLLEPBMIPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AFAHGDDEMHD = 1;

	private MAJJKGOBIAC OHFEHAPNGJM;

	public const int DEINPPDCHKA = 2;

	private OIHFCFDHHEC MOEILLAAMFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EPLLEPBMIPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(71);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAJJKGOBIAC JHOIKBGPPNG
	{
		get
		{
			return OHFEHAPNGJM;
		}
		set
		{
			OHFEHAPNGJM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIHFCFDHHEC HBCDMCHLCLP
	{
		get
		{
			return MOEILLAAMFC;
		}
		set
		{
			MOEILLAAMFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EPLLEPBMIPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JHOIKBGPPNG, FAGMGGJEEDO.JHOIKBGPPNG))
		{
			return false;
		}
		if (!object.Equals(HBCDMCHLCLP, FAGMGGJEEDO.HBCDMCHLCLP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPLLEPBMIPA);
	}

	public uint KGGCAEPMFHB()
	{
		return 20007u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPLLEPBMIPA()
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
			case 10u:
				if (OHFEHAPNGJM == null)
				{
					JHOIKBGPPNG = new MAJJKGOBIAC();
				}
				NJLELAOLJLP.ReadMessage(JHOIKBGPPNG);
				break;
			case 18u:
				if (MOEILLAAMFC == null)
				{
					HBCDMCHLCLP = new OIHFCFDHHEC();
				}
				NJLELAOLJLP.ReadMessage(HBCDMCHLCLP);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OHFEHAPNGJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JHOIKBGPPNG);
		}
		if (MOEILLAAMFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HBCDMCHLCLP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPLLEPBMIPA Clone()
	{
		return new EPLLEPBMIPA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EPLLEPBMIPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OHFEHAPNGJM != null)
		{
			if (OHFEHAPNGJM == null)
			{
				JHOIKBGPPNG = new MAJJKGOBIAC();
			}
			JHOIKBGPPNG.MergeFrom(FAGMGGJEEDO.JHOIKBGPPNG);
		}
		if (FAGMGGJEEDO.MOEILLAAMFC != null)
		{
			if (MOEILLAAMFC == null)
			{
				HBCDMCHLCLP = new OIHFCFDHHEC();
			}
			HBCDMCHLCLP.MergeFrom(FAGMGGJEEDO.HBCDMCHLCLP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OHFEHAPNGJM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHOIKBGPPNG);
		}
		if (MOEILLAAMFC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HBCDMCHLCLP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OHFEHAPNGJM != null)
		{
			num ^= JHOIKBGPPNG.GetHashCode();
		}
		if (MOEILLAAMFC != null)
		{
			num ^= HBCDMCHLCLP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EPLLEPBMIPA(EPLLEPBMIPA FAGMGGJEEDO)
		: this()
	{
		OHFEHAPNGJM = ((FAGMGGJEEDO.OHFEHAPNGJM != null) ? FAGMGGJEEDO.OHFEHAPNGJM.Clone() : null);
		MOEILLAAMFC = ((FAGMGGJEEDO.MOEILLAAMFC != null) ? FAGMGGJEEDO.MOEILLAAMFC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
