using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BECHNHICKHM : IMessage<BECHNHICKHM>, IMessage, IEquatable<BECHNHICKHM>, IDeepCloneable<BECHNHICKHM>, IBufferMessage
{
	private static readonly MessageParser<BECHNHICKHM> MMNJJHHIGGP = new MessageParser<BECHNHICKHM>(() => new BECHNHICKHM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMKHJDLJJOA = 1;

	private int AMHDGPMMEFH;

	public const int NMFLNBOJHHB = 2;

	private bool PGOEMMMBBOI;

	public const int LLJOGMDBDEF = 3;

	private uint IMLMLBKNJGK;

	public const int JIIMONIKLDH = 4;

	private int JNBLGGAHCHG;

	public const int OGAPKMBIPOM = 5;

	private uint CKAJPHFPLLA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BECHNHICKHM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BKEPFEAFBCI
	{
		get
		{
			return PGOEMMMBBOI;
		}
		set
		{
			PGOEMMMBBOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NCCPELGGJOL
	{
		get
		{
			return IMLMLBKNJGK;
		}
		set
		{
			IMLMLBKNJGK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int MMINIJCHMDB
	{
		get
		{
			return JNBLGGAHCHG;
		}
		set
		{
			JNBLGGAHCHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DNGKFEIIPPF
	{
		get
		{
			return CKAJPHFPLLA;
		}
		set
		{
			CKAJPHFPLLA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (BKEPFEAFBCI)
		{
			num ^= BKEPFEAFBCI.GetHashCode();
		}
		if (NCCPELGGJOL != 0)
		{
			num ^= NCCPELGGJOL.GetHashCode();
		}
		if (MMINIJCHMDB != 0)
		{
			num ^= MMINIJCHMDB.GetHashCode();
		}
		if (DNGKFEIIPPF != 0)
		{
			num ^= DNGKFEIIPPF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BECHNHICKHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			if (FAGMGGJEEDO.BKEPFEAFBCI)
			{
				BKEPFEAFBCI = FAGMGGJEEDO.BKEPFEAFBCI;
			}
			if (FAGMGGJEEDO.NCCPELGGJOL != 0)
			{
				NCCPELGGJOL = FAGMGGJEEDO.NCCPELGGJOL;
			}
			if (FAGMGGJEEDO.MMINIJCHMDB != 0)
			{
				MMINIJCHMDB = FAGMGGJEEDO.MMINIJCHMDB;
			}
			if (FAGMGGJEEDO.DNGKFEIIPPF != 0)
			{
				DNGKFEIIPPF = FAGMGGJEEDO.DNGKFEIIPPF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (BKEPFEAFBCI)
		{
			num += 2;
		}
		if (NCCPELGGJOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCCPELGGJOL);
		}
		if (MMINIJCHMDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMINIJCHMDB);
		}
		if (DNGKFEIIPPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNGKFEIIPPF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BECHNHICKHM(BECHNHICKHM FAGMGGJEEDO)
		: this()
	{
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		PGOEMMMBBOI = FAGMGGJEEDO.PGOEMMMBBOI;
		IMLMLBKNJGK = FAGMGGJEEDO.IMLMLBKNJGK;
		JNBLGGAHCHG = FAGMGGJEEDO.JNBLGGAHCHG;
		CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BECHNHICKHM Clone()
	{
		return new BECHNHICKHM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BECHNHICKHM()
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
	public bool Equals(BECHNHICKHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (BKEPFEAFBCI != FAGMGGJEEDO.BKEPFEAFBCI)
		{
			return false;
		}
		if (NCCPELGGJOL != FAGMGGJEEDO.NCCPELGGJOL)
		{
			return false;
		}
		if (MMINIJCHMDB != FAGMGGJEEDO.MMINIJCHMDB)
		{
			return false;
		}
		if (DNGKFEIIPPF != FAGMGGJEEDO.DNGKFEIIPPF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BECHNHICKHM);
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
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				BKEPFEAFBCI = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				NCCPELGGJOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MMINIJCHMDB = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				DNGKFEIIPPF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (BKEPFEAFBCI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(BKEPFEAFBCI);
		}
		if (NCCPELGGJOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NCCPELGGJOL);
		}
		if (MMINIJCHMDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(MMINIJCHMDB);
		}
		if (DNGKFEIIPPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DNGKFEIIPPF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
