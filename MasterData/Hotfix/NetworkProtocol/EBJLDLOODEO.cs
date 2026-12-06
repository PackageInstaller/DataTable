using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EBJLDLOODEO : IMessage<EBJLDLOODEO>, IMessage, IEquatable<EBJLDLOODEO>, IDeepCloneable<EBJLDLOODEO>, IBufferMessage
{
	private static readonly MessageParser<EBJLDLOODEO> MMNJJHHIGGP = new MessageParser<EBJLDLOODEO>(() => new EBJLDLOODEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int CDIKEFLMNFE = 2;

	private static readonly FieldCodec<EMFDJNIMGAF> HICHHOMLFNL = FieldCodec.ForMessage(18u, EMFDJNIMGAF.IDHIIDONIOL);

	private readonly RepeatedField<EMFDJNIMGAF> OLCLAMHHMHK = new RepeatedField<EMFDJNIMGAF>();

	public const int AIKNDDGBIDL = 3;

	private static readonly FieldCodec<NJEDNGHNLKB> KKMBFCFKMKM = FieldCodec.ForMessage(26u, NJEDNGHNLKB.IDHIIDONIOL);

	private readonly RepeatedField<NJEDNGHNLKB> EKHGKBKCIMK = new RepeatedField<NJEDNGHNLKB>();

	public const int MMJIGHEBBJM = 5;

	private uint GHLPFFMGECG;

	public const int BDGGDCNFBAA = 6;

	private uint GJMCACDIKGO;

	public const int BEHPBBFNDMO = 7;

	private uint LKELOPHJIEH;

	public const int KHNKGAIBBEF = 8;

	private static readonly FieldCodec<NJEDNGHNLKB> EKCMHFFEMKL = FieldCodec.ForMessage(66u, NJEDNGHNLKB.IDHIIDONIOL);

	private readonly RepeatedField<NJEDNGHNLKB> FPAFEEAPIID = new RepeatedField<NJEDNGHNLKB>();

	public const int FFDGBFNLDNE = 9;

	private NJEDNGHNLKB DBEBALPKLMK;

	public const int GLKNBLFDBHN = 10;

	private uint EMLMDCBNOKI;

	public const int PMODMDAHBHG = 11;

	private ulong HEDAMPKKDDC;

	public const int FIGKIDEPDDF = 12;

	private uint IAIAMEOOPAP;

	public const int ALODHOIHHLN = 14;

	private uint NJPKMOIPKNI;

	public const int FAJCPONILCO = 15;

	private uint AGIOGBBMIPL;

	public const int LDKCIJIOFJM = 16;

	private MMPNBIDKICL NKBCIEPHBBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EBJLDLOODEO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EMFDJNIMGAF> MHHLPMPBCDJ => OLCLAMHHMHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NJEDNGHNLKB> HHCCPINIOMA => EKHGKBKCIMK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMDNLBCMGBO
	{
		get
		{
			return GHLPFFMGECG;
		}
		set
		{
			GHLPFFMGECG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HJAMBANEMFE
	{
		get
		{
			return GJMCACDIKGO;
		}
		set
		{
			GJMCACDIKGO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NJEDNGHNLKB> PPBLDKLONID => FPAFEEAPIID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJEDNGHNLKB OKPIFHHGFAN
	{
		get
		{
			return DBEBALPKLMK;
		}
		set
		{
			DBEBALPKLMK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PHLPGAHHLCH
	{
		get
		{
			return EMLMDCBNOKI;
		}
		set
		{
			EMLMDCBNOKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong AEAECEAGPED
	{
		get
		{
			return HEDAMPKKDDC;
		}
		set
		{
			HEDAMPKKDDC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNOHFKPNGPH
	{
		get
		{
			return IAIAMEOOPAP;
		}
		set
		{
			IAIAMEOOPAP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MGHHIKEPMBM
	{
		get
		{
			return NJPKMOIPKNI;
		}
		set
		{
			NJPKMOIPKNI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CMNLKANEFNO
	{
		get
		{
			return AGIOGBBMIPL;
		}
		set
		{
			AGIOGBBMIPL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMPNBIDKICL DOEIPOANGPK
	{
		get
		{
			return NKBCIEPHBBN;
		}
		set
		{
			NKBCIEPHBBN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBJLDLOODEO(EBJLDLOODEO FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		OLCLAMHHMHK = FAGMGGJEEDO.OLCLAMHHMHK.Clone();
		EKHGKBKCIMK = FAGMGGJEEDO.EKHGKBKCIMK.Clone();
		GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
		DBEBALPKLMK = ((FAGMGGJEEDO.DBEBALPKLMK != null) ? FAGMGGJEEDO.DBEBALPKLMK.Clone() : null);
		EMLMDCBNOKI = FAGMGGJEEDO.EMLMDCBNOKI;
		HEDAMPKKDDC = FAGMGGJEEDO.HEDAMPKKDDC;
		IAIAMEOOPAP = FAGMGGJEEDO.IAIAMEOOPAP;
		NJPKMOIPKNI = FAGMGGJEEDO.NJPKMOIPKNI;
		AGIOGBBMIPL = FAGMGGJEEDO.AGIOGBBMIPL;
		NKBCIEPHBBN = FAGMGGJEEDO.NKBCIEPHBBN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBJLDLOODEO Clone()
	{
		return new EBJLDLOODEO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBJLDLOODEO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += OLCLAMHHMHK.CalculateSize(HICHHOMLFNL);
		num += EKHGKBKCIMK.CalculateSize(KKMBFCFKMKM);
		if (LMDNLBCMGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
		}
		if (HJAMBANEMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJAMBANEMFE);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		num += FPAFEEAPIID.CalculateSize(EKCMHFFEMKL);
		if (DBEBALPKLMK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OKPIFHHGFAN);
		}
		if (PHLPGAHHLCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHLPGAHHLCH);
		}
		if (AEAECEAGPED != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AEAECEAGPED);
		}
		if (CNOHFKPNGPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHFKPNGPH);
		}
		if (MGHHIKEPMBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGHHIKEPMBM);
		}
		if (CMNLKANEFNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNLKANEFNO);
		}
		if (DOEIPOANGPK != MMPNBIDKICL.March)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DOEIPOANGPK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EBJLDLOODEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!OLCLAMHHMHK.Equals(FAGMGGJEEDO.OLCLAMHHMHK))
		{
			return false;
		}
		if (!EKHGKBKCIMK.Equals(FAGMGGJEEDO.EKHGKBKCIMK))
		{
			return false;
		}
		if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
		{
			return false;
		}
		if (HJAMBANEMFE != FAGMGGJEEDO.HJAMBANEMFE)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (!FPAFEEAPIID.Equals(FAGMGGJEEDO.FPAFEEAPIID))
		{
			return false;
		}
		if (!object.Equals(OKPIFHHGFAN, FAGMGGJEEDO.OKPIFHHGFAN))
		{
			return false;
		}
		if (PHLPGAHHLCH != FAGMGGJEEDO.PHLPGAHHLCH)
		{
			return false;
		}
		if (AEAECEAGPED != FAGMGGJEEDO.AEAECEAGPED)
		{
			return false;
		}
		if (CNOHFKPNGPH != FAGMGGJEEDO.CNOHFKPNGPH)
		{
			return false;
		}
		if (MGHHIKEPMBM != FAGMGGJEEDO.MGHHIKEPMBM)
		{
			return false;
		}
		if (CMNLKANEFNO != FAGMGGJEEDO.CMNLKANEFNO)
		{
			return false;
		}
		if (DOEIPOANGPK != FAGMGGJEEDO.DOEIPOANGPK)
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OLCLAMHHMHK.AddEntriesFrom(ref NJLELAOLJLP, HICHHOMLFNL);
				break;
			case 26u:
				EKHGKBKCIMK.AddEntriesFrom(ref NJLELAOLJLP, KKMBFCFKMKM);
				break;
			case 40u:
				LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, EKCMHFFEMKL);
				break;
			case 74u:
				if (DBEBALPKLMK == null)
				{
					OKPIFHHGFAN = new NJEDNGHNLKB();
				}
				NJLELAOLJLP.ReadMessage(OKPIFHHGFAN);
				break;
			case 80u:
				PHLPGAHHLCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				AEAECEAGPED = NJLELAOLJLP.ReadUInt64();
				break;
			case 96u:
				CNOHFKPNGPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				MGHHIKEPMBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				CMNLKANEFNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				DOEIPOANGPK = (MMPNBIDKICL)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBJLDLOODEO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= OLCLAMHHMHK.GetHashCode();
		num ^= EKHGKBKCIMK.GetHashCode();
		if (LMDNLBCMGBO != 0)
		{
			num ^= LMDNLBCMGBO.GetHashCode();
		}
		if (HJAMBANEMFE != 0)
		{
			num ^= HJAMBANEMFE.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		num ^= FPAFEEAPIID.GetHashCode();
		if (DBEBALPKLMK != null)
		{
			num ^= OKPIFHHGFAN.GetHashCode();
		}
		if (PHLPGAHHLCH != 0)
		{
			num ^= PHLPGAHHLCH.GetHashCode();
		}
		if (AEAECEAGPED != 0L)
		{
			num ^= AEAECEAGPED.GetHashCode();
		}
		if (CNOHFKPNGPH != 0)
		{
			num ^= CNOHFKPNGPH.GetHashCode();
		}
		if (MGHHIKEPMBM != 0)
		{
			num ^= MGHHIKEPMBM.GetHashCode();
		}
		if (CMNLKANEFNO != 0)
		{
			num ^= CMNLKANEFNO.GetHashCode();
		}
		if (DOEIPOANGPK != MMPNBIDKICL.March)
		{
			num ^= DOEIPOANGPK.GetHashCode();
		}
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
	public void MergeFrom(EBJLDLOODEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		OLCLAMHHMHK.Add(FAGMGGJEEDO.OLCLAMHHMHK);
		EKHGKBKCIMK.Add(FAGMGGJEEDO.EKHGKBKCIMK);
		if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
		{
			LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
		}
		if (FAGMGGJEEDO.HJAMBANEMFE != 0)
		{
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
		}
		if (FAGMGGJEEDO.GEHDGIPELJC != 0)
		{
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
		}
		FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
		if (FAGMGGJEEDO.DBEBALPKLMK != null)
		{
			if (DBEBALPKLMK == null)
			{
				OKPIFHHGFAN = new NJEDNGHNLKB();
			}
			OKPIFHHGFAN.MergeFrom(FAGMGGJEEDO.OKPIFHHGFAN);
		}
		if (FAGMGGJEEDO.PHLPGAHHLCH != 0)
		{
			PHLPGAHHLCH = FAGMGGJEEDO.PHLPGAHHLCH;
		}
		if (FAGMGGJEEDO.AEAECEAGPED != 0L)
		{
			AEAECEAGPED = FAGMGGJEEDO.AEAECEAGPED;
		}
		if (FAGMGGJEEDO.CNOHFKPNGPH != 0)
		{
			CNOHFKPNGPH = FAGMGGJEEDO.CNOHFKPNGPH;
		}
		if (FAGMGGJEEDO.MGHHIKEPMBM != 0)
		{
			MGHHIKEPMBM = FAGMGGJEEDO.MGHHIKEPMBM;
		}
		if (FAGMGGJEEDO.CMNLKANEFNO != 0)
		{
			CMNLKANEFNO = FAGMGGJEEDO.CMNLKANEFNO;
		}
		if (FAGMGGJEEDO.DOEIPOANGPK != MMPNBIDKICL.March)
		{
			DOEIPOANGPK = FAGMGGJEEDO.DOEIPOANGPK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		OLCLAMHHMHK.WriteTo(ref PIDKCNDGKEF, HICHHOMLFNL);
		EKHGKBKCIMK.WriteTo(ref PIDKCNDGKEF, KKMBFCFKMKM);
		if (LMDNLBCMGBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
		}
		if (HJAMBANEMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HJAMBANEMFE);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, EKCMHFFEMKL);
		if (DBEBALPKLMK != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(OKPIFHHGFAN);
		}
		if (PHLPGAHHLCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PHLPGAHHLCH);
		}
		if (AEAECEAGPED != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt64(AEAECEAGPED);
		}
		if (CNOHFKPNGPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(CNOHFKPNGPH);
		}
		if (MGHHIKEPMBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(MGHHIKEPMBM);
		}
		if (CMNLKANEFNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(CMNLKANEFNO);
		}
		if (DOEIPOANGPK != MMPNBIDKICL.March)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteEnum((int)DOEIPOANGPK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
