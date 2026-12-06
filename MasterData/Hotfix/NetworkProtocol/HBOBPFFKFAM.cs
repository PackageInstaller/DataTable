using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HBOBPFFKFAM : IMessage<HBOBPFFKFAM>, IMessage, IEquatable<HBOBPFFKFAM>, IDeepCloneable<HBOBPFFKFAM>, IBufferMessage
{
	private static readonly MessageParser<HBOBPFFKFAM> MMNJJHHIGGP = new MessageParser<HBOBPFFKFAM>(() => new HBOBPFFKFAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HHCKAPLCFMO = 1;

	private uint MAKCFADGMJG;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int LHJBCCHLLHB = 3;

	private uint OABFILPBLDD;

	public const int GANJKIFJGNL = 4;

	private uint HMDNPLIMFDN;

	public const int OFBJPNLLDHP = 5;

	private uint AKOMHHLPDNB;

	public const int BOIJFJHCPKA = 6;

	private long ODFPBLFBHKB;

	public const int MOEKDGMNGNA = 7;

	private uint JBHOOEBIJAM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HBOBPFFKFAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ECMLJLBICPK.AJBGJDMNCDO.MessageTypes.get_Item(22);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DLDNFIGCCAD
	{
		get
		{
			return MAKCFADGMJG;
		}
		set
		{
			MAKCFADGMJG = value;
		}
	}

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
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BMIIGAFHLBN
	{
		get
		{
			return HMDNPLIMFDN;
		}
		set
		{
			HMDNPLIMFDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long KKKOOFAJKLH
	{
		get
		{
			return ODFPBLFBHKB;
		}
		set
		{
			ODFPBLFBHKB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LOPFNMMPNPH
	{
		get
		{
			return JBHOOEBIJAM;
		}
		set
		{
			JBHOOEBIJAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HBOBPFFKFAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DLDNFIGCCAD != 0)
			{
				DLDNFIGCCAD = FAGMGGJEEDO.DLDNFIGCCAD;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.BMIIGAFHLBN != 0)
			{
				BMIIGAFHLBN = FAGMGGJEEDO.BMIIGAFHLBN;
			}
			if (FAGMGGJEEDO.OCIPEFDNGOB != 0)
			{
				OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
			}
			if (FAGMGGJEEDO.KKKOOFAJKLH != 0L)
			{
				KKKOOFAJKLH = FAGMGGJEEDO.KKKOOFAJKLH;
			}
			if (FAGMGGJEEDO.LOPFNMMPNPH != 0)
			{
				LOPFNMMPNPH = FAGMGGJEEDO.LOPFNMMPNPH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HBOBPFFKFAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DLDNFIGCCAD != FAGMGGJEEDO.DLDNFIGCCAD)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (BMIIGAFHLBN != FAGMGGJEEDO.BMIIGAFHLBN)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
		{
			return false;
		}
		if (KKKOOFAJKLH != FAGMGGJEEDO.KKKOOFAJKLH)
		{
			return false;
		}
		if (LOPFNMMPNPH != FAGMGGJEEDO.LOPFNMMPNPH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DLDNFIGCCAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DLDNFIGCCAD);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (BMIIGAFHLBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BMIIGAFHLBN);
		}
		if (OCIPEFDNGOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OCIPEFDNGOB);
		}
		if (KKKOOFAJKLH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(KKKOOFAJKLH);
		}
		if (LOPFNMMPNPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LOPFNMMPNPH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DLDNFIGCCAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLDNFIGCCAD);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (BMIIGAFHLBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMIIGAFHLBN);
		}
		if (OCIPEFDNGOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIPEFDNGOB);
		}
		if (KKKOOFAJKLH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KKKOOFAJKLH);
		}
		if (LOPFNMMPNPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOPFNMMPNPH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBOBPFFKFAM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBOBPFFKFAM()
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
			case 8u:
				DLDNFIGCCAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BMIIGAFHLBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KKKOOFAJKLH = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				LOPFNMMPNPH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBOBPFFKFAM Clone()
	{
		return new HBOBPFFKFAM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DLDNFIGCCAD != 0)
		{
			num ^= DLDNFIGCCAD.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (BMIIGAFHLBN != 0)
		{
			num ^= BMIIGAFHLBN.GetHashCode();
		}
		if (OCIPEFDNGOB != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		if (KKKOOFAJKLH != 0L)
		{
			num ^= KKKOOFAJKLH.GetHashCode();
		}
		if (LOPFNMMPNPH != 0)
		{
			num ^= LOPFNMMPNPH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBOBPFFKFAM(HBOBPFFKFAM FAGMGGJEEDO)
		: this()
	{
		MAKCFADGMJG = FAGMGGJEEDO.MAKCFADGMJG;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		HMDNPLIMFDN = FAGMGGJEEDO.HMDNPLIMFDN;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
		ODFPBLFBHKB = FAGMGGJEEDO.ODFPBLFBHKB;
		JBHOOEBIJAM = FAGMGGJEEDO.JBHOOEBIJAM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
