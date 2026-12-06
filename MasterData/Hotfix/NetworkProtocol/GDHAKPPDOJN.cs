using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GDHAKPPDOJN : IMessage<GDHAKPPDOJN>, IMessage, IEquatable<GDHAKPPDOJN>, IDeepCloneable<GDHAKPPDOJN>, IBufferMessage
{
	private static readonly MessageParser<GDHAKPPDOJN> MMNJJHHIGGP = new MessageParser<GDHAKPPDOJN>(() => new GDHAKPPDOJN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int KABCJDMEANE = 2;

	private static readonly FieldCodec<NJEDNGHNLKB> CKDFNGMAMCA = FieldCodec.ForMessage(18u, NJEDNGHNLKB.IDHIIDONIOL);

	private readonly RepeatedField<NJEDNGHNLKB> MNKFNLNMKAD = new RepeatedField<NJEDNGHNLKB>();

	public const int MMJIGHEBBJM = 5;

	private uint GHLPFFMGECG;

	public const int BDGGDCNFBAA = 6;

	private uint GJMCACDIKGO;

	public const int PIHLMOIKGMM = 7;

	private ulong PFBCJGOOJMN;

	public const int KHNKGAIBBEF = 8;

	private static readonly FieldCodec<NJEDNGHNLKB> EKCMHFFEMKL = FieldCodec.ForMessage(66u, NJEDNGHNLKB.IDHIIDONIOL);

	private readonly RepeatedField<NJEDNGHNLKB> FPAFEEAPIID = new RepeatedField<NJEDNGHNLKB>();

	public const int FFDGBFNLDNE = 9;

	private NJEDNGHNLKB DBEBALPKLMK;

	public const int GLKNBLFDBHN = 10;

	private uint EMLMDCBNOKI;

	public const int FIGKIDEPDDF = 11;

	private uint IAIAMEOOPAP;

	public const int MJOCECMABDA = 12;

	private bool AIABGFIGLDJ;

	public const int FAJCPONILCO = 13;

	private uint AGIOGBBMIPL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GDHAKPPDOJN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NJEDNGHNLKB> ACIDBBLGGGK => MNKFNLNMKAD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public ulong HHKIACNNHCK
	{
		get
		{
			return PFBCJGOOJMN;
		}
		set
		{
			PFBCJGOOJMN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public bool PCPFALMGEFF
	{
		get
		{
			return AIABGFIGLDJ;
		}
		set
		{
			AIABGFIGLDJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public GDHAKPPDOJN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= MNKFNLNMKAD.GetHashCode();
		if (LMDNLBCMGBO != 0)
		{
			num ^= LMDNLBCMGBO.GetHashCode();
		}
		if (HJAMBANEMFE != 0)
		{
			num ^= HJAMBANEMFE.GetHashCode();
		}
		if (HHKIACNNHCK != 0L)
		{
			num ^= HHKIACNNHCK.GetHashCode();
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
		if (CNOHFKPNGPH != 0)
		{
			num ^= CNOHFKPNGPH.GetHashCode();
		}
		if (PCPFALMGEFF)
		{
			num ^= PCPFALMGEFF.GetHashCode();
		}
		if (CMNLKANEFNO != 0)
		{
			num ^= CMNLKANEFNO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GDHAKPPDOJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
		if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
		{
			LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
		}
		if (FAGMGGJEEDO.HJAMBANEMFE != 0)
		{
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
		}
		if (FAGMGGJEEDO.HHKIACNNHCK != 0L)
		{
			HHKIACNNHCK = FAGMGGJEEDO.HHKIACNNHCK;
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
		if (FAGMGGJEEDO.CNOHFKPNGPH != 0)
		{
			CNOHFKPNGPH = FAGMGGJEEDO.CNOHFKPNGPH;
		}
		if (FAGMGGJEEDO.PCPFALMGEFF)
		{
			PCPFALMGEFF = FAGMGGJEEDO.PCPFALMGEFF;
		}
		if (FAGMGGJEEDO.CMNLKANEFNO != 0)
		{
			CMNLKANEFNO = FAGMGGJEEDO.CMNLKANEFNO;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, CKDFNGMAMCA);
				break;
			case 40u:
				LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HHKIACNNHCK = NJLELAOLJLP.ReadUInt64();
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
				CNOHFKPNGPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				PCPFALMGEFF = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				CMNLKANEFNO = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDHAKPPDOJN(GDHAKPPDOJN FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
		GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		PFBCJGOOJMN = FAGMGGJEEDO.PFBCJGOOJMN;
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
		DBEBALPKLMK = ((FAGMGGJEEDO.DBEBALPKLMK != null) ? FAGMGGJEEDO.DBEBALPKLMK.Clone() : null);
		EMLMDCBNOKI = FAGMGGJEEDO.EMLMDCBNOKI;
		IAIAMEOOPAP = FAGMGGJEEDO.IAIAMEOOPAP;
		AIABGFIGLDJ = FAGMGGJEEDO.AIABGFIGLDJ;
		AGIOGBBMIPL = FAGMGGJEEDO.AGIOGBBMIPL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GDHAKPPDOJN FAGMGGJEEDO)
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
		if (!MNKFNLNMKAD.Equals(FAGMGGJEEDO.MNKFNLNMKAD))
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
		if (HHKIACNNHCK != FAGMGGJEEDO.HHKIACNNHCK)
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
		if (CNOHFKPNGPH != FAGMGGJEEDO.CNOHFKPNGPH)
		{
			return false;
		}
		if (PCPFALMGEFF != FAGMGGJEEDO.PCPFALMGEFF)
		{
			return false;
		}
		if (CMNLKANEFNO != FAGMGGJEEDO.CMNLKANEFNO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDHAKPPDOJN Clone()
	{
		return new GDHAKPPDOJN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDHAKPPDOJN);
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
		num += MNKFNLNMKAD.CalculateSize(CKDFNGMAMCA);
		if (LMDNLBCMGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
		}
		if (HJAMBANEMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJAMBANEMFE);
		}
		if (HHKIACNNHCK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(HHKIACNNHCK);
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
		if (CNOHFKPNGPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHFKPNGPH);
		}
		if (PCPFALMGEFF)
		{
			num += 2;
		}
		if (CMNLKANEFNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNLKANEFNO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, CKDFNGMAMCA);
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
		if (HHKIACNNHCK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(HHKIACNNHCK);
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
		if (CNOHFKPNGPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CNOHFKPNGPH);
		}
		if (PCPFALMGEFF)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(PCPFALMGEFF);
		}
		if (CMNLKANEFNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CMNLKANEFNO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
