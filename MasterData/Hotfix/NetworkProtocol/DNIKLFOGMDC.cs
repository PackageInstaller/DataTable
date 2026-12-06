using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DNIKLFOGMDC : IMessage<DNIKLFOGMDC>, IMessage, IEquatable<DNIKLFOGMDC>, IDeepCloneable<DNIKLFOGMDC>, IBufferMessage
{
	private static readonly MessageParser<DNIKLFOGMDC> MMNJJHHIGGP = new MessageParser<DNIKLFOGMDC>(() => new DNIKLFOGMDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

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

	public const int NOHMCLOBINA = 8;

	private bool APNLJBMHIHD;

	public const int BBADENAHGPK = 9;

	private int EOIHPKKPCAO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DNIKLFOGMDC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DHLNIEPJOCL
	{
		get
		{
			return APNLJBMHIHD;
		}
		set
		{
			APNLJBMHIHD = value;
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
		if (DHLNIEPJOCL)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(DHLNIEPJOCL);
		}
		if (PGFHGNNBODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(PGFHGNNBODG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNIKLFOGMDC()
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
		if (DHLNIEPJOCL)
		{
			num ^= DHLNIEPJOCL.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DNIKLFOGMDC FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.DHLNIEPJOCL)
			{
				DHLNIEPJOCL = FAGMGGJEEDO.DHLNIEPJOCL;
			}
			if (FAGMGGJEEDO.PGFHGNNBODG != 0)
			{
				PGFHGNNBODG = FAGMGGJEEDO.PGFHGNNBODG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (DHLNIEPJOCL)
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
	public DNIKLFOGMDC Clone()
	{
		return new DNIKLFOGMDC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNIKLFOGMDC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNIKLFOGMDC(DNIKLFOGMDC FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		JNJCBFNHDIK = FAGMGGJEEDO.JNJCBFNHDIK;
		DLJDEEMDEBK = FAGMGGJEEDO.DLJDEEMDEBK;
		DMFKGGOODGH = FAGMGGJEEDO.DMFKGGOODGH;
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		FMIAEFOKMNA = FAGMGGJEEDO.FMIAEFOKMNA;
		APNLJBMHIHD = FAGMGGJEEDO.APNLJBMHIHD;
		EOIHPKKPCAO = FAGMGGJEEDO.EOIHPKKPCAO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DNIKLFOGMDC FAGMGGJEEDO)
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
		if (DHLNIEPJOCL != FAGMGGJEEDO.DHLNIEPJOCL)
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
				DHLNIEPJOCL = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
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
}
