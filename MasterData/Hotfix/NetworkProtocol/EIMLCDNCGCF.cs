using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EIMLCDNCGCF : IMessage<EIMLCDNCGCF>, IMessage, IEquatable<EIMLCDNCGCF>, IDeepCloneable<EIMLCDNCGCF>, IBufferMessage
{
	private static readonly MessageParser<EIMLCDNCGCF> MMNJJHHIGGP = new MessageParser<EIMLCDNCGCF>(() => new EIMLCDNCGCF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private INCOCGJCMFI ENGLNJNNAOJ;

	public const int KDNDIOKOEIB = 2;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int MGOBGABJPAH = 3;

	private uint ECDFHGINCPC;

	public const int BHBILGCPDOI = 4;

	private uint NFDGNFMNNOJ;

	public const int GHGIAGMAJBI = 5;

	private uint BEBKFMCBDDE;

	public const int HCMCEJABCLN = 6;

	private static readonly FieldCodec<uint> MMJPDLAJPCG = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> POBCIILJJAI = new RepeatedField<uint>();

	public const int BFBGPEGKCIH = 7;

	private static readonly FieldCodec<uint> BFOHKDCKOIG = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> LBIGGKKNMJM = new RepeatedField<uint>();

	public const int LGEFBJJIPFG = 8;

	private static readonly FieldCodec<uint> CICCOBNADPJ = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> ELEABEKNAHB = new RepeatedField<uint>();

	public const int JLLIFIECIOH = 9;

	private static readonly FieldCodec<uint> MBKCBIMCEDN = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> IKPPFIEJPLE = new RepeatedField<uint>();

	public const int LPNINFLMFME = 11;

	private static readonly FieldCodec<PLAHKNKKOLD> CKDHFGIFGNE = FieldCodec.ForMessage(90u, PLAHKNKKOLD.IDHIIDONIOL);

	private readonly RepeatedField<PLAHKNKKOLD> COBOBCJBLAL = new RepeatedField<PLAHKNKKOLD>();

	public const int FFCIDFEGBHM = 12;

	private static readonly FieldCodec<GBFLNFOBJED> IDAMBHGCBGA = FieldCodec.ForMessage(98u, GBFLNFOBJED.IDHIIDONIOL);

	private readonly RepeatedField<GBFLNFOBJED> KNNMNJJFOEF = new RepeatedField<GBFLNFOBJED>();

	public const int DOOBCMMNEGD = 13;

	private uint GECJFGCMPJG;

	public const int BCIPHJPBNCM = 14;

	private bool LDBIJGCNDKO;

	public const int FONGDOGGDJN = 15;

	private static readonly FieldCodec<uint> BHNAOIAEMGM = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> AAIHJFPFOGB = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EIMLCDNCGCF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INCOCGJCMFI OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPMEMDJCHND
	{
		get
		{
			return NFDGNFMNNOJ;
		}
		set
		{
			NFDGNFMNNOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOGOJKHFGPD
	{
		get
		{
			return BEBKFMCBDDE;
		}
		set
		{
			BEBKFMCBDDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KBEEOGBPCDB => POBCIILJJAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OOFADGICAED => LBIGGKKNMJM;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public RepeatedField<uint> CBFPHLDAGHD => ELEABEKNAHB;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MIAJNINONNH => IKPPFIEJPLE;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PLAHKNKKOLD> IIKMFLDAPEN => COBOBCJBLAL;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public RepeatedField<GBFLNFOBJED> LOIFBEHKCKP => KNNMNJJFOEF;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public uint IAOOMKHPKAL
	{
		get
		{
			return GECJFGCMPJG;
		}
		set
		{
			GECJFGCMPJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FDOOICKAKPO
	{
		get
		{
			return LDBIJGCNDKO;
		}
		set
		{
			LDBIJGCNDKO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DHONJPKPHJC => AAIHJFPFOGB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != INCOCGJCMFI.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (LPMEMDJCHND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LPMEMDJCHND);
		}
		if (JOGOJKHFGPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JOGOJKHFGPD);
		}
		POBCIILJJAI.WriteTo(ref PIDKCNDGKEF, MMJPDLAJPCG);
		LBIGGKKNMJM.WriteTo(ref PIDKCNDGKEF, BFOHKDCKOIG);
		ELEABEKNAHB.WriteTo(ref PIDKCNDGKEF, CICCOBNADPJ);
		IKPPFIEJPLE.WriteTo(ref PIDKCNDGKEF, MBKCBIMCEDN);
		COBOBCJBLAL.WriteTo(ref PIDKCNDGKEF, CKDHFGIFGNE);
		KNNMNJJFOEF.WriteTo(ref PIDKCNDGKEF, IDAMBHGCBGA);
		if (IAOOMKHPKAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IAOOMKHPKAL);
		}
		if (FDOOICKAKPO)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteBool(FDOOICKAKPO);
		}
		AAIHJFPFOGB.WriteTo(ref PIDKCNDGKEF, BHNAOIAEMGM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIMLCDNCGCF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EIMLCDNCGCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != INCOCGJCMFI.None)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			if (FAGMGGJEEDO.LPMEMDJCHND != 0)
			{
				LPMEMDJCHND = FAGMGGJEEDO.LPMEMDJCHND;
			}
			if (FAGMGGJEEDO.JOGOJKHFGPD != 0)
			{
				JOGOJKHFGPD = FAGMGGJEEDO.JOGOJKHFGPD;
			}
			POBCIILJJAI.Add(FAGMGGJEEDO.POBCIILJJAI);
			LBIGGKKNMJM.Add(FAGMGGJEEDO.LBIGGKKNMJM);
			ELEABEKNAHB.Add(FAGMGGJEEDO.ELEABEKNAHB);
			IKPPFIEJPLE.Add(FAGMGGJEEDO.IKPPFIEJPLE);
			COBOBCJBLAL.Add(FAGMGGJEEDO.COBOBCJBLAL);
			KNNMNJJFOEF.Add(FAGMGGJEEDO.KNNMNJJFOEF);
			if (FAGMGGJEEDO.IAOOMKHPKAL != 0)
			{
				IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
			}
			if (FAGMGGJEEDO.FDOOICKAKPO)
			{
				FDOOICKAKPO = FAGMGGJEEDO.FDOOICKAKPO;
			}
			AAIHJFPFOGB.Add(FAGMGGJEEDO.AAIHJFPFOGB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != INCOCGJCMFI.None)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (LPMEMDJCHND != 0)
		{
			num ^= LPMEMDJCHND.GetHashCode();
		}
		if (JOGOJKHFGPD != 0)
		{
			num ^= JOGOJKHFGPD.GetHashCode();
		}
		num ^= POBCIILJJAI.GetHashCode();
		num ^= LBIGGKKNMJM.GetHashCode();
		num ^= ELEABEKNAHB.GetHashCode();
		num ^= IKPPFIEJPLE.GetHashCode();
		num ^= COBOBCJBLAL.GetHashCode();
		num ^= KNNMNJJFOEF.GetHashCode();
		if (IAOOMKHPKAL != 0)
		{
			num ^= IAOOMKHPKAL.GetHashCode();
		}
		if (FDOOICKAKPO)
		{
			num ^= FDOOICKAKPO.GetHashCode();
		}
		num ^= AAIHJFPFOGB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != INCOCGJCMFI.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (LPMEMDJCHND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPMEMDJCHND);
		}
		if (JOGOJKHFGPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOGOJKHFGPD);
		}
		num += POBCIILJJAI.CalculateSize(MMJPDLAJPCG);
		num += LBIGGKKNMJM.CalculateSize(BFOHKDCKOIG);
		num += ELEABEKNAHB.CalculateSize(CICCOBNADPJ);
		num += IKPPFIEJPLE.CalculateSize(MBKCBIMCEDN);
		num += COBOBCJBLAL.CalculateSize(CKDHFGIFGNE);
		num += KNNMNJJFOEF.CalculateSize(IDAMBHGCBGA);
		if (IAOOMKHPKAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAOOMKHPKAL);
		}
		if (FDOOICKAKPO)
		{
			num += 2;
		}
		num += AAIHJFPFOGB.CalculateSize(BHNAOIAEMGM);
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
		return Equals(FAGMGGJEEDO as EIMLCDNCGCF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIMLCDNCGCF(EIMLCDNCGCF FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		NFDGNFMNNOJ = FAGMGGJEEDO.NFDGNFMNNOJ;
		BEBKFMCBDDE = FAGMGGJEEDO.BEBKFMCBDDE;
		POBCIILJJAI = FAGMGGJEEDO.POBCIILJJAI.Clone();
		LBIGGKKNMJM = FAGMGGJEEDO.LBIGGKKNMJM.Clone();
		ELEABEKNAHB = FAGMGGJEEDO.ELEABEKNAHB.Clone();
		IKPPFIEJPLE = FAGMGGJEEDO.IKPPFIEJPLE.Clone();
		COBOBCJBLAL = FAGMGGJEEDO.COBOBCJBLAL.Clone();
		KNNMNJJFOEF = FAGMGGJEEDO.KNNMNJJFOEF.Clone();
		GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
		LDBIJGCNDKO = FAGMGGJEEDO.LDBIJGCNDKO;
		AAIHJFPFOGB = FAGMGGJEEDO.AAIHJFPFOGB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIMLCDNCGCF Clone()
	{
		return new EIMLCDNCGCF(this);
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
				OFCHBADIANN = (INCOCGJCMFI)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 24u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LPMEMDJCHND = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JOGOJKHFGPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				POBCIILJJAI.AddEntriesFrom(ref NJLELAOLJLP, MMJPDLAJPCG);
				break;
			case 56u:
			case 58u:
				LBIGGKKNMJM.AddEntriesFrom(ref NJLELAOLJLP, BFOHKDCKOIG);
				break;
			case 64u:
			case 66u:
				ELEABEKNAHB.AddEntriesFrom(ref NJLELAOLJLP, CICCOBNADPJ);
				break;
			case 72u:
			case 74u:
				IKPPFIEJPLE.AddEntriesFrom(ref NJLELAOLJLP, MBKCBIMCEDN);
				break;
			case 90u:
				COBOBCJBLAL.AddEntriesFrom(ref NJLELAOLJLP, CKDHFGIFGNE);
				break;
			case 98u:
				KNNMNJJFOEF.AddEntriesFrom(ref NJLELAOLJLP, IDAMBHGCBGA);
				break;
			case 104u:
				IAOOMKHPKAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				FDOOICKAKPO = NJLELAOLJLP.ReadBool();
				break;
			case 120u:
			case 122u:
				AAIHJFPFOGB.AddEntriesFrom(ref NJLELAOLJLP, BHNAOIAEMGM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EIMLCDNCGCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (LPMEMDJCHND != FAGMGGJEEDO.LPMEMDJCHND)
		{
			return false;
		}
		if (JOGOJKHFGPD != FAGMGGJEEDO.JOGOJKHFGPD)
		{
			return false;
		}
		if (!POBCIILJJAI.Equals(FAGMGGJEEDO.POBCIILJJAI))
		{
			return false;
		}
		if (!LBIGGKKNMJM.Equals(FAGMGGJEEDO.LBIGGKKNMJM))
		{
			return false;
		}
		if (!ELEABEKNAHB.Equals(FAGMGGJEEDO.ELEABEKNAHB))
		{
			return false;
		}
		if (!IKPPFIEJPLE.Equals(FAGMGGJEEDO.IKPPFIEJPLE))
		{
			return false;
		}
		if (!COBOBCJBLAL.Equals(FAGMGGJEEDO.COBOBCJBLAL))
		{
			return false;
		}
		if (!KNNMNJJFOEF.Equals(FAGMGGJEEDO.KNNMNJJFOEF))
		{
			return false;
		}
		if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
		{
			return false;
		}
		if (FDOOICKAKPO != FAGMGGJEEDO.FDOOICKAKPO)
		{
			return false;
		}
		if (!AAIHJFPFOGB.Equals(FAGMGGJEEDO.AAIHJFPFOGB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
