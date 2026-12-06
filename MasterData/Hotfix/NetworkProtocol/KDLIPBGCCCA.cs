using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KDLIPBGCCCA : IMessage<KDLIPBGCCCA>, IMessage, IEquatable<KDLIPBGCCCA>, IDeepCloneable<KDLIPBGCCCA>, IBufferMessage
{
	private static readonly MessageParser<KDLIPBGCCCA> MMNJJHHIGGP = new MessageParser<KDLIPBGCCCA>(() => new KDLIPBGCCCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int AHPCCAMPION = 3;

	private int FGKHLDKKLJL;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int LAJALFJENKH = 5;

	private uint PIHDDFKBLJN;

	public const int MOICPEGFCLF = 6;

	private int OBMOHCNCBJH;

	public const int NKBJNDINGMF = 9;

	private BBEAMECLHHF JBHFBMJKOAA;

	public const int PKLAAALGNPB = 10;

	private BBEAMECLHHF MIDCICDJPCH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KDLIPBGCCCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ONHAFOAOGEA
	{
		get
		{
			return OBMOHCNCBJH;
		}
		set
		{
			OBMOHCNCBJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBEAMECLHHF GEJBAENMGKD
	{
		get
		{
			return JBHFBMJKOAA;
		}
		set
		{
			JBHFBMJKOAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBEAMECLHHF LFFDNFFPDPD
	{
		get
		{
			return MIDCICDJPCH;
		}
		set
		{
			MIDCICDJPCH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IJKEAFKNBND);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (ONHAFOAOGEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ONHAFOAOGEA);
		}
		if (JBHFBMJKOAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEJBAENMGKD);
		}
		if (MIDCICDJPCH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFFDNFFPDPD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDLIPBGCCCA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLIPBGCCCA(KDLIPBGCCCA FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		OBMOHCNCBJH = FAGMGGJEEDO.OBMOHCNCBJH;
		JBHFBMJKOAA = ((FAGMGGJEEDO.JBHFBMJKOAA != null) ? FAGMGGJEEDO.JBHFBMJKOAA.Clone() : null);
		MIDCICDJPCH = ((FAGMGGJEEDO.MIDCICDJPCH != null) ? FAGMGGJEEDO.MIDCICDJPCH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KDLIPBGCCCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.IJKEAFKNBND != 0)
		{
			IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.ONHAFOAOGEA != 0)
		{
			ONHAFOAOGEA = FAGMGGJEEDO.ONHAFOAOGEA;
		}
		if (FAGMGGJEEDO.JBHFBMJKOAA != null)
		{
			if (JBHFBMJKOAA == null)
			{
				GEJBAENMGKD = new BBEAMECLHHF();
			}
			GEJBAENMGKD.MergeFrom(FAGMGGJEEDO.GEJBAENMGKD);
		}
		if (FAGMGGJEEDO.MIDCICDJPCH != null)
		{
			if (MIDCICDJPCH == null)
			{
				LFFDNFFPDPD = new BBEAMECLHHF();
			}
			LFFDNFFPDPD.MergeFrom(FAGMGGJEEDO.LFFDNFFPDPD);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDLIPBGCCCA Clone()
	{
		return new KDLIPBGCCCA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KDLIPBGCCCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (ONHAFOAOGEA != FAGMGGJEEDO.ONHAFOAOGEA)
		{
			return false;
		}
		if (!object.Equals(GEJBAENMGKD, FAGMGGJEEDO.GEJBAENMGKD))
		{
			return false;
		}
		if (!object.Equals(LFFDNFFPDPD, FAGMGGJEEDO.LFFDNFFPDPD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IJKEAFKNBND);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (ONHAFOAOGEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(ONHAFOAOGEA);
		}
		if (JBHFBMJKOAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(GEJBAENMGKD);
		}
		if (MIDCICDJPCH != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(LFFDNFFPDPD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDLIPBGCCCA()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (ONHAFOAOGEA != 0)
		{
			num ^= ONHAFOAOGEA.GetHashCode();
		}
		if (JBHFBMJKOAA != null)
		{
			num ^= GEJBAENMGKD.GetHashCode();
		}
		if (MIDCICDJPCH != null)
		{
			num ^= LFFDNFFPDPD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 8u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				IJKEAFKNBND = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ONHAFOAOGEA = NJLELAOLJLP.ReadInt32();
				break;
			case 74u:
				if (JBHFBMJKOAA == null)
				{
					GEJBAENMGKD = new BBEAMECLHHF();
				}
				NJLELAOLJLP.ReadMessage(GEJBAENMGKD);
				break;
			case 82u:
				if (MIDCICDJPCH == null)
				{
					LFFDNFFPDPD = new BBEAMECLHHF();
				}
				NJLELAOLJLP.ReadMessage(LFFDNFFPDPD);
				break;
			}
		}
	}
}
