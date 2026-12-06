using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JOMCKGIONKA : IMessage<JOMCKGIONKA>, IMessage, IEquatable<JOMCKGIONKA>, IDeepCloneable<JOMCKGIONKA>, IBufferMessage
{
	private static readonly MessageParser<JOMCKGIONKA> MMNJJHHIGGP = new MessageParser<JOMCKGIONKA>(() => new JOMCKGIONKA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int OAGMJJIGLHF = 2;

	private int EMPOALIKOMG;

	public const int FCGAMPBBNOL = 3;

	private int DLJDEEMDEBK;

	public const int OPIBGOFLJPG = 4;

	private int DMFKGGOODGH;

	public const int BFEMJIOFMBI = 5;

	private bool FMIAEFOKMNA;

	public const int BBADENAHGPK = 6;

	private int EOIHPKKPCAO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JOMCKGIONKA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int ECPHDCOPOIK
	{
		get
		{
			return DLJDEEMDEBK;
		}
		set
		{
			DLJDEEMDEBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int NGPABPFGPOL
	{
		get
		{
			return DMFKGGOODGH;
		}
		set
		{
			DMFKGGOODGH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ECANPMDGIHF
	{
		get
		{
			return FMIAEFOKMNA;
		}
		set
		{
			FMIAEFOKMNA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int PGFHGNNBODG
	{
		get
		{
			return EOIHPKKPCAO;
		}
		set
		{
			EOIHPKKPCAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MCECGOJNAPA);
		}
		if (ECPHDCOPOIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ECPHDCOPOIK);
		}
		if (NGPABPFGPOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NGPABPFGPOL);
		}
		if (ECANPMDGIHF)
		{
			num += 2;
		}
		if (PGFHGNNBODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PGFHGNNBODG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOMCKGIONKA()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (ECPHDCOPOIK != 0)
		{
			num ^= ECPHDCOPOIK.GetHashCode();
		}
		if (NGPABPFGPOL != 0)
		{
			num ^= NGPABPFGPOL.GetHashCode();
		}
		if (ECANPMDGIHF)
		{
			num ^= ECANPMDGIHF.GetHashCode();
		}
		if (PGFHGNNBODG != 0)
		{
			num ^= PGFHGNNBODG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MCECGOJNAPA);
		}
		if (ECPHDCOPOIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(ECPHDCOPOIK);
		}
		if (NGPABPFGPOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(NGPABPFGPOL);
		}
		if (ECANPMDGIHF)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ECANPMDGIHF);
		}
		if (PGFHGNNBODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(PGFHGNNBODG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JOMCKGIONKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (ECPHDCOPOIK != FAGMGGJEEDO.ECPHDCOPOIK)
		{
			return false;
		}
		if (NGPABPFGPOL != FAGMGGJEEDO.NGPABPFGPOL)
		{
			return false;
		}
		if (ECANPMDGIHF != FAGMGGJEEDO.ECANPMDGIHF)
		{
			return false;
		}
		if (PGFHGNNBODG != FAGMGGJEEDO.PGFHGNNBODG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				MCECGOJNAPA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				ECPHDCOPOIK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				NGPABPFGPOL = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				ECANPMDGIHF = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				PGFHGNNBODG = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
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
		return Equals(FAGMGGJEEDO as JOMCKGIONKA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOMCKGIONKA Clone()
	{
		return new JOMCKGIONKA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOMCKGIONKA(JOMCKGIONKA FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		DLJDEEMDEBK = FAGMGGJEEDO.DLJDEEMDEBK;
		DMFKGGOODGH = FAGMGGJEEDO.DMFKGGOODGH;
		FMIAEFOKMNA = FAGMGGJEEDO.FMIAEFOKMNA;
		EOIHPKKPCAO = FAGMGGJEEDO.EOIHPKKPCAO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JOMCKGIONKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.ECPHDCOPOIK != 0)
			{
				ECPHDCOPOIK = FAGMGGJEEDO.ECPHDCOPOIK;
			}
			if (FAGMGGJEEDO.NGPABPFGPOL != 0)
			{
				NGPABPFGPOL = FAGMGGJEEDO.NGPABPFGPOL;
			}
			if (FAGMGGJEEDO.ECANPMDGIHF)
			{
				ECANPMDGIHF = FAGMGGJEEDO.ECANPMDGIHF;
			}
			if (FAGMGGJEEDO.PGFHGNNBODG != 0)
			{
				PGFHGNNBODG = FAGMGGJEEDO.PGFHGNNBODG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
