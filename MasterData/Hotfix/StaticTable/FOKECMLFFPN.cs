using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FOKECMLFFPN : FNJFJGIKAEC, IMessage<FOKECMLFFPN>, IMessage, IEquatable<FOKECMLFFPN>, IDeepCloneable<FOKECMLFFPN>
{
	private static readonly MessageParser<FOKECMLFFPN> MMNJJHHIGGP = new MessageParser<FOKECMLFFPN>(() => new FOKECMLFFPN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GBFCKLEHAGJ = 2;

	private uint IHOEPGJDPJD;

	public const int KKODDJDJMGO = 3;

	private uint NMMHBKKIICF;

	public const int OFDLDGODKDO = 4;

	private JPKBLHJDOAI KHKIHKAINIJ;

	public const int DCNILFMJKJN = 5;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int FOIHJDKENHC = 6;

	private bool LJFADJHMDGG;

	public const int IIKELDLOOFM = 7;

	private static readonly MapField<uint, uint>.Codec CHJMOAJADJL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> IHHBEMMENOH = new MapField<uint, uint>();

	public const int CEAFGKAONGD = 8;

	private bool EKFCBCKEDMD;

	public const int CAPEPILOMFF = 9;

	private string BJGAPNIGBLA = "";

	public const int IPHEJHGFCCL = 10;

	private string FDJGNINCMAL = "";

	[DebuggerNonUserCode]
	public static MessageParser<FOKECMLFFPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMinigameGamelistReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	public uint NJOEKMNNHKL
	{
		get
		{
			return IHOEPGJDPJD;
		}
		set
		{
			IHOEPGJDPJD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIMJNDGGMHA
	{
		get
		{
			return NMMHBKKIICF;
		}
		set
		{
			NMMHBKKIICF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BNCGGAFODKE
	{
		get
		{
			return KHKIHKAINIJ;
		}
		set
		{
			KHKIHKAINIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ECEKAPFPMDI
	{
		get
		{
			return LJFADJHMDGG;
		}
		set
		{
			LJFADJHMDGG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IDHNKHMOEHN => IHHBEMMENOH;

	[DebuggerNonUserCode]
	public bool BPDMFDJPNKJ
	{
		get
		{
			return EKFCBCKEDMD;
		}
		set
		{
			EKFCBCKEDMD = value;
		}
	}

	[DebuggerNonUserCode]
	public string GENMDNEGPGH
	{
		get
		{
			return BJGAPNIGBLA;
		}
		set
		{
			BJGAPNIGBLA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CJOHKKALNCN
	{
		get
		{
			return FDJGNINCMAL;
		}
		set
		{
			FDJGNINCMAL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FDAFOLIFEIF => NJOEKMNNHKL;

	public uint PJEBOOMDMLN => CIMJNDGGMHA;

	public JPKBLHJDOAI ELNLFEGNHFP => BNCGGAFODKE;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public bool OMLMLKCGODF => ECEKAPFPMDI;

	public MapField<uint, uint> AKJFLNJEBCF => IDHNKHMOEHN;

	public bool DFOCHOCDNIK => BPDMFDJPNKJ;

	public string BKPPOKOKODC => GENMDNEGPGH;

	public string NLFLKGOHPPC => CJOHKKALNCN;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NJOEKMNNHKL != 0)
		{
			num ^= NJOEKMNNHKL.GetHashCode();
		}
		if (CIMJNDGGMHA != 0)
		{
			num ^= CIMJNDGGMHA.GetHashCode();
		}
		if (KHKIHKAINIJ != null)
		{
			num ^= BNCGGAFODKE.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (ECEKAPFPMDI)
		{
			num ^= ECEKAPFPMDI.GetHashCode();
		}
		num ^= IDHNKHMOEHN.GetHashCode();
		if (BPDMFDJPNKJ)
		{
			num ^= BPDMFDJPNKJ.GetHashCode();
		}
		if (GENMDNEGPGH.Length != 0)
		{
			num ^= GENMDNEGPGH.GetHashCode();
		}
		if (CJOHKKALNCN.Length != 0)
		{
			num ^= CJOHKKALNCN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FOKECMLFFPN(FOKECMLFFPN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IHOEPGJDPJD = FAGMGGJEEDO.IHOEPGJDPJD;
		NMMHBKKIICF = FAGMGGJEEDO.NMMHBKKIICF;
		BNCGGAFODKE = ((FAGMGGJEEDO.KHKIHKAINIJ != null) ? FAGMGGJEEDO.BNCGGAFODKE.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		LJFADJHMDGG = FAGMGGJEEDO.LJFADJHMDGG;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH.Clone();
		EKFCBCKEDMD = FAGMGGJEEDO.EKFCBCKEDMD;
		BJGAPNIGBLA = FAGMGGJEEDO.BJGAPNIGBLA;
		FDJGNINCMAL = FAGMGGJEEDO.FDJGNINCMAL;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FOKECMLFFPN FAGMGGJEEDO)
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
		if (NJOEKMNNHKL != FAGMGGJEEDO.NJOEKMNNHKL)
		{
			return false;
		}
		if (CIMJNDGGMHA != FAGMGGJEEDO.CIMJNDGGMHA)
		{
			return false;
		}
		if (!object.Equals(BNCGGAFODKE, FAGMGGJEEDO.BNCGGAFODKE))
		{
			return false;
		}
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (ECEKAPFPMDI != FAGMGGJEEDO.ECEKAPFPMDI)
		{
			return false;
		}
		if (!IDHNKHMOEHN.Equals(FAGMGGJEEDO.IDHNKHMOEHN))
		{
			return false;
		}
		if (BPDMFDJPNKJ != FAGMGGJEEDO.BPDMFDJPNKJ)
		{
			return false;
		}
		if (GENMDNEGPGH != FAGMGGJEEDO.GENMDNEGPGH)
		{
			return false;
		}
		if (CJOHKKALNCN != FAGMGGJEEDO.CJOHKKALNCN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NJOEKMNNHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJOEKMNNHKL);
		}
		if (CIMJNDGGMHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIMJNDGGMHA);
		}
		if (KHKIHKAINIJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BNCGGAFODKE);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (ECEKAPFPMDI)
		{
			num += 2;
		}
		num += IHHBEMMENOH.CalculateSize(CHJMOAJADJL);
		if (BPDMFDJPNKJ)
		{
			num += 2;
		}
		if (GENMDNEGPGH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GENMDNEGPGH);
		}
		if (CJOHKKALNCN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJOHKKALNCN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NJOEKMNNHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NJOEKMNNHKL);
		}
		if (CIMJNDGGMHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CIMJNDGGMHA);
		}
		if (KHKIHKAINIJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BNCGGAFODKE);
		}
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (ECEKAPFPMDI)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(ECEKAPFPMDI);
		}
		IHHBEMMENOH.WriteTo(PIDKCNDGKEF, CHJMOAJADJL);
		if (BPDMFDJPNKJ)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(BPDMFDJPNKJ);
		}
		if (GENMDNEGPGH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GENMDNEGPGH);
		}
		if (CJOHKKALNCN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(CJOHKKALNCN);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOKECMLFFPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NJOEKMNNHKL != 0)
		{
			NJOEKMNNHKL = FAGMGGJEEDO.NJOEKMNNHKL;
		}
		if (FAGMGGJEEDO.CIMJNDGGMHA != 0)
		{
			CIMJNDGGMHA = FAGMGGJEEDO.CIMJNDGGMHA;
		}
		if (FAGMGGJEEDO.KHKIHKAINIJ != null)
		{
			if (KHKIHKAINIJ == null)
			{
				KHKIHKAINIJ = new JPKBLHJDOAI();
			}
			BNCGGAFODKE.MergeFrom(FAGMGGJEEDO.BNCGGAFODKE);
		}
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.ECEKAPFPMDI)
		{
			ECEKAPFPMDI = FAGMGGJEEDO.ECEKAPFPMDI;
		}
		IHHBEMMENOH.Add(FAGMGGJEEDO.IHHBEMMENOH);
		if (FAGMGGJEEDO.BPDMFDJPNKJ)
		{
			BPDMFDJPNKJ = FAGMGGJEEDO.BPDMFDJPNKJ;
		}
		if (FAGMGGJEEDO.GENMDNEGPGH.Length != 0)
		{
			GENMDNEGPGH = FAGMGGJEEDO.GENMDNEGPGH;
		}
		if (FAGMGGJEEDO.CJOHKKALNCN.Length != 0)
		{
			CJOHKKALNCN = FAGMGGJEEDO.CJOHKKALNCN;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOKECMLFFPN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NJOEKMNNHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CIMJNDGGMHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (KHKIHKAINIJ == null)
				{
					KHKIHKAINIJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KHKIHKAINIJ);
				break;
			case 42u:
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 48u:
				ECEKAPFPMDI = NJLELAOLJLP.ReadBool();
				break;
			case 58u:
				IHHBEMMENOH.AddEntriesFrom(NJLELAOLJLP, CHJMOAJADJL);
				break;
			case 64u:
				BPDMFDJPNKJ = NJLELAOLJLP.ReadBool();
				break;
			case 74u:
				GENMDNEGPGH = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				CJOHKKALNCN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FOKECMLFFPN()
	{
	}

	[DebuggerNonUserCode]
	public FOKECMLFFPN Clone()
	{
		return new FOKECMLFFPN(this);
	}
}
