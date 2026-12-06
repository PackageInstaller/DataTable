using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HHKOGPHCAEF : IMessage<HHKOGPHCAEF>, IMessage, IEquatable<HHKOGPHCAEF>, IDeepCloneable<HHKOGPHCAEF>, IBufferMessage
{
	private static readonly MessageParser<HHKOGPHCAEF> MMNJJHHIGGP = new MessageParser<HHKOGPHCAEF>(() => new HHKOGPHCAEF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OAGMJJIGLHF = 2;

	private int EMPOALIKOMG;

	public const int FCJIALLFKLD = 3;

	private bool JNJCBFNHDIK;

	public const int FCGAMPBBNOL = 4;

	private int DLJDEEMDEBK;

	public const int OPIBGOFLJPG = 5;

	private int DMFKGGOODGH;

	public const int JJNNHNPLHLA = 6;

	private long ANKGGAPGFMG;

	public const int BFEMJIOFMBI = 7;

	private bool FMIAEFOKMNA;

	public const int BBADENAHGPK = 8;

	private int EOIHPKKPCAO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HHKOGPHCAEF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PGHHIBGHBHH
	{
		get
		{
			return JNJCBFNHDIK;
		}
		set
		{
			JNJCBFNHDIK = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLGAMPAGFCE
	{
		get
		{
			return ANKGGAPGFMG;
		}
		set
		{
			ANKGGAPGFMG = value;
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
	public void MergeFrom(HHKOGPHCAEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.PGHHIBGHBHH)
			{
				PGHHIBGHBHH = FAGMGGJEEDO.PGHHIBGHBHH;
			}
			if (FAGMGGJEEDO.ECPHDCOPOIK != 0)
			{
				ECPHDCOPOIK = FAGMGGJEEDO.ECPHDCOPOIK;
			}
			if (FAGMGGJEEDO.NGPABPFGPOL != 0)
			{
				NGPABPFGPOL = FAGMGGJEEDO.NGPABPFGPOL;
			}
			if (FAGMGGJEEDO.OLGAMPAGFCE != 0L)
			{
				OLGAMPAGFCE = FAGMGGJEEDO.OLGAMPAGFCE;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(MCECGOJNAPA);
		}
		if (PGHHIBGHBHH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PGHHIBGHBHH);
		}
		if (ECPHDCOPOIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(ECPHDCOPOIK);
		}
		if (NGPABPFGPOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(NGPABPFGPOL);
		}
		if (OLGAMPAGFCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(OLGAMPAGFCE);
		}
		if (ECANPMDGIHF)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(ECANPMDGIHF);
		}
		if (PGFHGNNBODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(PGFHGNNBODG);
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
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MCECGOJNAPA);
		}
		if (PGHHIBGHBHH)
		{
			num += 2;
		}
		if (ECPHDCOPOIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ECPHDCOPOIK);
		}
		if (NGPABPFGPOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NGPABPFGPOL);
		}
		if (OLGAMPAGFCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLGAMPAGFCE);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHKOGPHCAEF Clone()
	{
		return new HHKOGPHCAEF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHKOGPHCAEF()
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
	public bool Equals(HHKOGPHCAEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (PGHHIBGHBHH != FAGMGGJEEDO.PGHHIBGHBHH)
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
		if (OLGAMPAGFCE != FAGMGGJEEDO.OLGAMPAGFCE)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				MCECGOJNAPA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				PGHHIBGHBHH = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				ECPHDCOPOIK = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				NGPABPFGPOL = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				OLGAMPAGFCE = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				ECANPMDGIHF = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				PGFHGNNBODG = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHKOGPHCAEF(HHKOGPHCAEF FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		JNJCBFNHDIK = FAGMGGJEEDO.JNJCBFNHDIK;
		DLJDEEMDEBK = FAGMGGJEEDO.DLJDEEMDEBK;
		DMFKGGOODGH = FAGMGGJEEDO.DMFKGGOODGH;
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		FMIAEFOKMNA = FAGMGGJEEDO.FMIAEFOKMNA;
		EOIHPKKPCAO = FAGMGGJEEDO.EOIHPKKPCAO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (PGHHIBGHBHH)
		{
			num ^= PGHHIBGHBHH.GetHashCode();
		}
		if (ECPHDCOPOIK != 0)
		{
			num ^= ECPHDCOPOIK.GetHashCode();
		}
		if (NGPABPFGPOL != 0)
		{
			num ^= NGPABPFGPOL.GetHashCode();
		}
		if (OLGAMPAGFCE != 0L)
		{
			num ^= OLGAMPAGFCE.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHKOGPHCAEF);
	}
}
