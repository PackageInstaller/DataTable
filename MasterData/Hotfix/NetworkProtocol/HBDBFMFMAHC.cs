using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HBDBFMFMAHC : IMessage<HBDBFMFMAHC>, IMessage, IEquatable<HBDBFMFMAHC>, IDeepCloneable<HBDBFMFMAHC>, IBufferMessage
{
	private static readonly MessageParser<HBDBFMFMAHC> MMNJJHHIGGP = new MessageParser<HBDBFMFMAHC>(() => new HBDBFMFMAHC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GIMCMGBDADO = 4;

	private CJHEBIFPAIF NAJGFJAGDGJ;

	public const int MIEOHHEGMIH = 5;

	private uint NAJBBPEDLOM;

	public const int EBKJLBMOODF = 10;

	private uint DOHNLJANNAO;

	public const int ADIDPEPIEIO = 11;

	private uint NNADOKGLNCB;

	public const int IEIJGCJBGHP = 12;

	private uint CGDAIKACFLJ;

	public const int AJFPCEEFGHA = 13;

	private uint ECMHDLJFIJC;

	public const int GLLLBNOPIMA = 14;

	private uint HPGDGOAIGBP;

	public const int AKALHNMMHCD = 15;

	private uint EOHGJOOMIJL;

	public const int LJGDHIICODK = 16;

	private uint HPOGIBKCMPD;

	public const int LGEALOEEAKO = 17;

	private uint LAPMHFLNJEI;

	public const int JDFLDGFMEEC = 18;

	private uint BGOIMMIDLKE;

	public const int HLKGJJAHHPG = 19;

	private uint NKPGKPGDJNM;

	public const int PLAGMPALBBN = 29;

	private static readonly FieldCodec<IHJACAHHLCL> JHEECNPDJNP = FieldCodec.ForMessage(234u, IHJACAHHLCL.IDHIIDONIOL);

	private readonly RepeatedField<IHJACAHHLCL> FPNCJMLFLBJ = new RepeatedField<IHJACAHHLCL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HBDBFMFMAHC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJHEBIFPAIF BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CJOGAIEOLHK
	{
		get
		{
			return DOHNLJANNAO;
		}
		set
		{
			DOHNLJANNAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DBGIEPCJKAK
	{
		get
		{
			return NNADOKGLNCB;
		}
		set
		{
			NNADOKGLNCB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EJBNOFHGDHB
	{
		get
		{
			return CGDAIKACFLJ;
		}
		set
		{
			CGDAIKACFLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EAAFOHPIELI
	{
		get
		{
			return ECMHDLJFIJC;
		}
		set
		{
			ECMHDLJFIJC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DJLGJBFDNMJ
	{
		get
		{
			return HPGDGOAIGBP;
		}
		set
		{
			HPGDGOAIGBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CAMIHJPKNED
	{
		get
		{
			return EOHGJOOMIJL;
		}
		set
		{
			EOHGJOOMIJL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GOIFAIAPIJO
	{
		get
		{
			return HPOGIBKCMPD;
		}
		set
		{
			HPOGIBKCMPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JEGFJLNPBGC
	{
		get
		{
			return LAPMHFLNJEI;
		}
		set
		{
			LAPMHFLNJEI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AGEJGMACAGM
	{
		get
		{
			return BGOIMMIDLKE;
		}
		set
		{
			BGOIMMIDLKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LKMFOJKNMGA
	{
		get
		{
			return NKPGKPGDJNM;
		}
		set
		{
			NKPGKPGDJNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IHJACAHHLCL> JEEJJHLLJPI => FPNCJMLFLBJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NAJGFJAGDGJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BEILDEGLDFI);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CJOGAIEOLHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CJOGAIEOLHK);
		}
		if (DBGIEPCJKAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(DBGIEPCJKAK);
		}
		if (EJBNOFHGDHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(EJBNOFHGDHB);
		}
		if (EAAFOHPIELI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(EAAFOHPIELI);
		}
		if (DJLGJBFDNMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(DJLGJBFDNMJ);
		}
		if (CAMIHJPKNED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CAMIHJPKNED);
		}
		if (GOIFAIAPIJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(GOIFAIAPIJO);
		}
		if (JEGFJLNPBGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(JEGFJLNPBGC);
		}
		if (AGEJGMACAGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(AGEJGMACAGM);
		}
		if (LKMFOJKNMGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(LKMFOJKNMGA);
		}
		FPNCJMLFLBJ.WriteTo(ref PIDKCNDGKEF, JHEECNPDJNP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBDBFMFMAHC Clone()
	{
		return new HBDBFMFMAHC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NAJGFJAGDGJ != null)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CJOGAIEOLHK != 0)
		{
			num ^= CJOGAIEOLHK.GetHashCode();
		}
		if (DBGIEPCJKAK != 0)
		{
			num ^= DBGIEPCJKAK.GetHashCode();
		}
		if (EJBNOFHGDHB != 0)
		{
			num ^= EJBNOFHGDHB.GetHashCode();
		}
		if (EAAFOHPIELI != 0)
		{
			num ^= EAAFOHPIELI.GetHashCode();
		}
		if (DJLGJBFDNMJ != 0)
		{
			num ^= DJLGJBFDNMJ.GetHashCode();
		}
		if (CAMIHJPKNED != 0)
		{
			num ^= CAMIHJPKNED.GetHashCode();
		}
		if (GOIFAIAPIJO != 0)
		{
			num ^= GOIFAIAPIJO.GetHashCode();
		}
		if (JEGFJLNPBGC != 0)
		{
			num ^= JEGFJLNPBGC.GetHashCode();
		}
		if (AGEJGMACAGM != 0)
		{
			num ^= AGEJGMACAGM.GetHashCode();
		}
		if (LKMFOJKNMGA != 0)
		{
			num ^= LKMFOJKNMGA.GetHashCode();
		}
		num ^= FPNCJMLFLBJ.GetHashCode();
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
	public bool Equals(HBDBFMFMAHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BEILDEGLDFI, FAGMGGJEEDO.BEILDEGLDFI))
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (CJOGAIEOLHK != FAGMGGJEEDO.CJOGAIEOLHK)
		{
			return false;
		}
		if (DBGIEPCJKAK != FAGMGGJEEDO.DBGIEPCJKAK)
		{
			return false;
		}
		if (EJBNOFHGDHB != FAGMGGJEEDO.EJBNOFHGDHB)
		{
			return false;
		}
		if (EAAFOHPIELI != FAGMGGJEEDO.EAAFOHPIELI)
		{
			return false;
		}
		if (DJLGJBFDNMJ != FAGMGGJEEDO.DJLGJBFDNMJ)
		{
			return false;
		}
		if (CAMIHJPKNED != FAGMGGJEEDO.CAMIHJPKNED)
		{
			return false;
		}
		if (GOIFAIAPIJO != FAGMGGJEEDO.GOIFAIAPIJO)
		{
			return false;
		}
		if (JEGFJLNPBGC != FAGMGGJEEDO.JEGFJLNPBGC)
		{
			return false;
		}
		if (AGEJGMACAGM != FAGMGGJEEDO.AGEJGMACAGM)
		{
			return false;
		}
		if (LKMFOJKNMGA != FAGMGGJEEDO.LKMFOJKNMGA)
		{
			return false;
		}
		if (!FPNCJMLFLBJ.Equals(FAGMGGJEEDO.FPNCJMLFLBJ))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NAJGFJAGDGJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEILDEGLDFI);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CJOGAIEOLHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJOGAIEOLHK);
		}
		if (DBGIEPCJKAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBGIEPCJKAK);
		}
		if (EJBNOFHGDHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJBNOFHGDHB);
		}
		if (EAAFOHPIELI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAAFOHPIELI);
		}
		if (DJLGJBFDNMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJLGJBFDNMJ);
		}
		if (CAMIHJPKNED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAMIHJPKNED);
		}
		if (GOIFAIAPIJO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GOIFAIAPIJO);
		}
		if (JEGFJLNPBGC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JEGFJLNPBGC);
		}
		if (AGEJGMACAGM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AGEJGMACAGM);
		}
		if (LKMFOJKNMGA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LKMFOJKNMGA);
		}
		num += FPNCJMLFLBJ.CalculateSize(JHEECNPDJNP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBDBFMFMAHC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBDBFMFMAHC(HBDBFMFMAHC FAGMGGJEEDO)
		: this()
	{
		NAJGFJAGDGJ = ((FAGMGGJEEDO.NAJGFJAGDGJ != null) ? FAGMGGJEEDO.NAJGFJAGDGJ.Clone() : null);
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DOHNLJANNAO = FAGMGGJEEDO.DOHNLJANNAO;
		NNADOKGLNCB = FAGMGGJEEDO.NNADOKGLNCB;
		CGDAIKACFLJ = FAGMGGJEEDO.CGDAIKACFLJ;
		ECMHDLJFIJC = FAGMGGJEEDO.ECMHDLJFIJC;
		HPGDGOAIGBP = FAGMGGJEEDO.HPGDGOAIGBP;
		EOHGJOOMIJL = FAGMGGJEEDO.EOHGJOOMIJL;
		HPOGIBKCMPD = FAGMGGJEEDO.HPOGIBKCMPD;
		LAPMHFLNJEI = FAGMGGJEEDO.LAPMHFLNJEI;
		BGOIMMIDLKE = FAGMGGJEEDO.BGOIMMIDLKE;
		NKPGKPGDJNM = FAGMGGJEEDO.NKPGKPGDJNM;
		FPNCJMLFLBJ = FAGMGGJEEDO.FPNCJMLFLBJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 34u:
				if (NAJGFJAGDGJ == null)
				{
					BEILDEGLDFI = new CJHEBIFPAIF();
				}
				NJLELAOLJLP.ReadMessage(BEILDEGLDFI);
				break;
			case 40u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				CJOGAIEOLHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				DBGIEPCJKAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				EJBNOFHGDHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				EAAFOHPIELI = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				DJLGJBFDNMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				CAMIHJPKNED = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				GOIFAIAPIJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				JEGFJLNPBGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				AGEJGMACAGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				LKMFOJKNMGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 234u:
				FPNCJMLFLBJ.AddEntriesFrom(ref NJLELAOLJLP, JHEECNPDJNP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HBDBFMFMAHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NAJGFJAGDGJ != null)
		{
			if (NAJGFJAGDGJ == null)
			{
				BEILDEGLDFI = new CJHEBIFPAIF();
			}
			BEILDEGLDFI.MergeFrom(FAGMGGJEEDO.BEILDEGLDFI);
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CJOGAIEOLHK != 0)
		{
			CJOGAIEOLHK = FAGMGGJEEDO.CJOGAIEOLHK;
		}
		if (FAGMGGJEEDO.DBGIEPCJKAK != 0)
		{
			DBGIEPCJKAK = FAGMGGJEEDO.DBGIEPCJKAK;
		}
		if (FAGMGGJEEDO.EJBNOFHGDHB != 0)
		{
			EJBNOFHGDHB = FAGMGGJEEDO.EJBNOFHGDHB;
		}
		if (FAGMGGJEEDO.EAAFOHPIELI != 0)
		{
			EAAFOHPIELI = FAGMGGJEEDO.EAAFOHPIELI;
		}
		if (FAGMGGJEEDO.DJLGJBFDNMJ != 0)
		{
			DJLGJBFDNMJ = FAGMGGJEEDO.DJLGJBFDNMJ;
		}
		if (FAGMGGJEEDO.CAMIHJPKNED != 0)
		{
			CAMIHJPKNED = FAGMGGJEEDO.CAMIHJPKNED;
		}
		if (FAGMGGJEEDO.GOIFAIAPIJO != 0)
		{
			GOIFAIAPIJO = FAGMGGJEEDO.GOIFAIAPIJO;
		}
		if (FAGMGGJEEDO.JEGFJLNPBGC != 0)
		{
			JEGFJLNPBGC = FAGMGGJEEDO.JEGFJLNPBGC;
		}
		if (FAGMGGJEEDO.AGEJGMACAGM != 0)
		{
			AGEJGMACAGM = FAGMGGJEEDO.AGEJGMACAGM;
		}
		if (FAGMGGJEEDO.LKMFOJKNMGA != 0)
		{
			LKMFOJKNMGA = FAGMGGJEEDO.LKMFOJKNMGA;
		}
		FPNCJMLFLBJ.Add(FAGMGGJEEDO.FPNCJMLFLBJ);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBDBFMFMAHC);
	}
}
