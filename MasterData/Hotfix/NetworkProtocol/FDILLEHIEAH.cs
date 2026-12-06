using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FDILLEHIEAH : IMessage<FDILLEHIEAH>, IMessage, IEquatable<FDILLEHIEAH>, IDeepCloneable<FDILLEHIEAH>, IBufferMessage
{
	private static readonly MessageParser<FDILLEHIEAH> MMNJJHHIGGP = new MessageParser<FDILLEHIEAH>(() => new FDILLEHIEAH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int BIBOJALDHHK = 4;

	private uint IMKOFBAJBII;

	public const int JPKNPDLNHFP = 5;

	private uint MNCOAKOCBKF;

	public const int JCPFIHABGJF = 6;

	private ulong EBCFFIJJPBG;

	public const int LAJALFJENKH = 7;

	private uint PIHDDFKBLJN;

	public const int ODOOEMKBGLE = 8;

	private uint NKOELBDJGAJ;

	public const int MKIKFMOOHKM = 9;

	private CAEGLBFAMDG PKICACDCCIK;

	public const int BAEJDBMCDMC = 10;

	private bool PODOODAAAON;

	public const int FHDNCOAMHEK = 11;

	private uint OOCCGAHJHCM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FDILLEHIEAH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BJHIGAPDGBP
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEPCNPBNCON
	{
		get
		{
			return IMKOFBAJBII;
		}
		set
		{
			IMKOFBAJBII = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FBNJHONFMOB
	{
		get
		{
			return MNCOAKOCBKF;
		}
		set
		{
			MNCOAKOCBKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCGNBCBJBIM
	{
		get
		{
			return NKOELBDJGAJ;
		}
		set
		{
			NKOELBDJGAJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG JBGLLFEKJMH
	{
		get
		{
			return PKICACDCCIK;
		}
		set
		{
			PKICACDCCIK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ENPJLKLPABP
	{
		get
		{
			return PODOODAAAON;
		}
		set
		{
			PODOODAAAON = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KLIGCBFHOHF
	{
		get
		{
			return OOCCGAHJHCM;
		}
		set
		{
			OOCCGAHJHCM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FDILLEHIEAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.IEPCNPBNCON != 0)
		{
			IEPCNPBNCON = FAGMGGJEEDO.IEPCNPBNCON;
		}
		if (FAGMGGJEEDO.FBNJHONFMOB != 0)
		{
			FBNJHONFMOB = FAGMGGJEEDO.FBNJHONFMOB;
		}
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0L)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.MCGNBCBJBIM != 0)
		{
			MCGNBCBJBIM = FAGMGGJEEDO.MCGNBCBJBIM;
		}
		if (FAGMGGJEEDO.PKICACDCCIK != null)
		{
			if (PKICACDCCIK == null)
			{
				JBGLLFEKJMH = new CAEGLBFAMDG();
			}
			JBGLLFEKJMH.MergeFrom(FAGMGGJEEDO.JBGLLFEKJMH);
		}
		if (FAGMGGJEEDO.ENPJLKLPABP)
		{
			ENPJLKLPABP = FAGMGGJEEDO.ENPJLKLPABP;
		}
		if (FAGMGGJEEDO.KLIGCBFHOHF != 0)
		{
			KLIGCBFHOHF = FAGMGGJEEDO.KLIGCBFHOHF;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDILLEHIEAH Clone()
	{
		return new FDILLEHIEAH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (IEPCNPBNCON != 0)
		{
			num ^= IEPCNPBNCON.GetHashCode();
		}
		if (FBNJHONFMOB != 0)
		{
			num ^= FBNJHONFMOB.GetHashCode();
		}
		if (FMGBEOFMIDM != 0L)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (MCGNBCBJBIM != 0)
		{
			num ^= MCGNBCBJBIM.GetHashCode();
		}
		if (PKICACDCCIK != null)
		{
			num ^= JBGLLFEKJMH.GetHashCode();
		}
		if (ENPJLKLPABP)
		{
			num ^= ENPJLKLPABP.GetHashCode();
		}
		if (KLIGCBFHOHF != 0)
		{
			num ^= KLIGCBFHOHF.GetHashCode();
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
	public FDILLEHIEAH(FDILLEHIEAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		IMKOFBAJBII = FAGMGGJEEDO.IMKOFBAJBII;
		MNCOAKOCBKF = FAGMGGJEEDO.MNCOAKOCBKF;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		NKOELBDJGAJ = FAGMGGJEEDO.NKOELBDJGAJ;
		PKICACDCCIK = ((FAGMGGJEEDO.PKICACDCCIK != null) ? FAGMGGJEEDO.PKICACDCCIK.Clone() : null);
		PODOODAAAON = FAGMGGJEEDO.PODOODAAAON;
		OOCCGAHJHCM = FAGMGGJEEDO.OOCCGAHJHCM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (IEPCNPBNCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FBNJHONFMOB);
		}
		if (FMGBEOFMIDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt64(FMGBEOFMIDM);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (MCGNBCBJBIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MCGNBCBJBIM);
		}
		if (PKICACDCCIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(JBGLLFEKJMH);
		}
		if (ENPJLKLPABP)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(ENPJLKLPABP);
		}
		if (KLIGCBFHOHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(KLIGCBFHOHF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IEPCNPBNCON = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FBNJHONFMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt64();
				break;
			case 56u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MCGNBCBJBIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (PKICACDCCIK == null)
				{
					JBGLLFEKJMH = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(JBGLLFEKJMH);
				break;
			case 80u:
				ENPJLKLPABP = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				KLIGCBFHOHF = NJLELAOLJLP.ReadUInt32();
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
	public FDILLEHIEAH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FDILLEHIEAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (IEPCNPBNCON != FAGMGGJEEDO.IEPCNPBNCON)
		{
			return false;
		}
		if (FBNJHONFMOB != FAGMGGJEEDO.FBNJHONFMOB)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (MCGNBCBJBIM != FAGMGGJEEDO.MCGNBCBJBIM)
		{
			return false;
		}
		if (!object.Equals(JBGLLFEKJMH, FAGMGGJEEDO.JBGLLFEKJMH))
		{
			return false;
		}
		if (ENPJLKLPABP != FAGMGGJEEDO.ENPJLKLPABP)
		{
			return false;
		}
		if (KLIGCBFHOHF != FAGMGGJEEDO.KLIGCBFHOHF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDILLEHIEAH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IEPCNPBNCON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNJHONFMOB);
		}
		if (FMGBEOFMIDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FMGBEOFMIDM);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (MCGNBCBJBIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGNBCBJBIM);
		}
		if (PKICACDCCIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JBGLLFEKJMH);
		}
		if (ENPJLKLPABP)
		{
			num += 2;
		}
		if (KLIGCBFHOHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLIGCBFHOHF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
