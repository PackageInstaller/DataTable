using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGLMIDJKPFM : FNJFJGIKAEC, IMessage<OGLMIDJKPFM>, IMessage, IEquatable<OGLMIDJKPFM>, IDeepCloneable<OGLMIDJKPFM>
{
	private static readonly MessageParser<OGLMIDJKPFM> MMNJJHHIGGP = new MessageParser<OGLMIDJKPFM>(() => new OGLMIDJKPFM());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int HCLLKDMIALL = 4;

	private string LGFKGBCOFNK = "";

	public const int IGIOHBMINOL = 5;

	private JPKBLHJDOAI NIJMCNAAMHM;

	public const int BOFPIKELCPK = 6;

	private uint PFPMJKMIBDC;

	public const int AFFACCAOKGF = 7;

	private uint KJDKPBGECEE;

	public const int BPGGDFKEKGP = 8;

	private static readonly FieldCodec<uint> CFPGJPEJOIO = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> GBCBCEGEAFJ = new RepeatedField<uint>();

	public const int JOJOKJCBCGF = 9;

	private static readonly FieldCodec<uint> IAGLEPEPNJL = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> FBAGOMNJHCN = new RepeatedField<uint>();

	public const int GLDMBHCJBHL = 10;

	private JHCFGJPMEPJ DKFLBDENIJJ;

	[DebuggerNonUserCode]
	public static MessageParser<OGLMIDJKPFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyLevelExpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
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
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public string DCKHJEPAPOG
	{
		get
		{
			return LGFKGBCOFNK;
		}
		set
		{
			LGFKGBCOFNK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EGLNDMBDNOB
	{
		get
		{
			return NIJMCNAAMHM;
		}
		set
		{
			NIJMCNAAMHM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AHKIKIIJJNJ
	{
		get
		{
			return PFPMJKMIBDC;
		}
		set
		{
			PFPMJKMIBDC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEBPCGHDCNO
	{
		get
		{
			return KJDKPBGECEE;
		}
		set
		{
			KJDKPBGECEE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LDCIIJMOIBK => GBCBCEGEAFJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MNMIEGKGFDE => FBAGOMNJHCN;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GKDKGKKGFOE
	{
		get
		{
			return DKFLBDENIJJ;
		}
		set
		{
			DKFLBDENIJJ = value;
		}
	}

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public string BJCLDOAMCNB => DCKHJEPAPOG;

	public JPKBLHJDOAI IGDDLLCCMPD => EGLNDMBDNOB;

	public uint KMIODJNCFPP => AHKIKIIJJNJ;

	public uint EGNKMFPPLDL => KEBPCGHDCNO;

	public RepeatedField<uint> MLKNBJGMMPD => LDCIIJMOIBK;

	public RepeatedField<uint> FPAMGPBDLEE => MNMIEGKGFDE;

	public JHCFGJPMEPJ LIPOMOGFIOP => GKDKGKKGFOE;

	[DebuggerNonUserCode]
	public OGLMIDJKPFM(OGLMIDJKPFM FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK;
		EGLNDMBDNOB = ((FAGMGGJEEDO.NIJMCNAAMHM != null) ? FAGMGGJEEDO.EGLNDMBDNOB.Clone() : null);
		PFPMJKMIBDC = FAGMGGJEEDO.PFPMJKMIBDC;
		KJDKPBGECEE = FAGMGGJEEDO.KJDKPBGECEE;
		GBCBCEGEAFJ = FAGMGGJEEDO.GBCBCEGEAFJ.Clone();
		FBAGOMNJHCN = FAGMGGJEEDO.FBAGOMNJHCN.Clone();
		GKDKGKKGFOE = ((FAGMGGJEEDO.DKFLBDENIJJ != null) ? FAGMGGJEEDO.GKDKGKKGFOE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGLMIDJKPFM);
	}

	[DebuggerNonUserCode]
	public OGLMIDJKPFM Clone()
	{
		return new OGLMIDJKPFM(this);
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (DCKHJEPAPOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCKHJEPAPOG);
		}
		if (NIJMCNAAMHM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EGLNDMBDNOB);
		}
		if (AHKIKIIJJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHKIKIIJJNJ);
		}
		if (KEBPCGHDCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEBPCGHDCNO);
		}
		num += GBCBCEGEAFJ.CalculateSize(CFPGJPEJOIO);
		num += FBAGOMNJHCN.CalculateSize(IAGLEPEPNJL);
		if (DKFLBDENIJJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GKDKGKKGFOE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (DCKHJEPAPOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DCKHJEPAPOG);
		}
		if (NIJMCNAAMHM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(EGLNDMBDNOB);
		}
		if (AHKIKIIJJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AHKIKIIJJNJ);
		}
		if (KEBPCGHDCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KEBPCGHDCNO);
		}
		GBCBCEGEAFJ.WriteTo(PIDKCNDGKEF, CFPGJPEJOIO);
		FBAGOMNJHCN.WriteTo(PIDKCNDGKEF, IAGLEPEPNJL);
		if (DKFLBDENIJJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(GKDKGKKGFOE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OGLMIDJKPFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (DCKHJEPAPOG != FAGMGGJEEDO.DCKHJEPAPOG)
		{
			return false;
		}
		if (!object.Equals(EGLNDMBDNOB, FAGMGGJEEDO.EGLNDMBDNOB))
		{
			return false;
		}
		if (AHKIKIIJJNJ != FAGMGGJEEDO.AHKIKIIJJNJ)
		{
			return false;
		}
		if (KEBPCGHDCNO != FAGMGGJEEDO.KEBPCGHDCNO)
		{
			return false;
		}
		if (!GBCBCEGEAFJ.Equals(FAGMGGJEEDO.GBCBCEGEAFJ))
		{
			return false;
		}
		if (!FBAGOMNJHCN.Equals(FAGMGGJEEDO.FBAGOMNJHCN))
		{
			return false;
		}
		if (!object.Equals(GKDKGKKGFOE, FAGMGGJEEDO.GKDKGKKGFOE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGLMIDJKPFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.DCKHJEPAPOG.Length != 0)
		{
			DCKHJEPAPOG = FAGMGGJEEDO.DCKHJEPAPOG;
		}
		if (FAGMGGJEEDO.NIJMCNAAMHM != null)
		{
			if (NIJMCNAAMHM == null)
			{
				NIJMCNAAMHM = new JPKBLHJDOAI();
			}
			EGLNDMBDNOB.MergeFrom(FAGMGGJEEDO.EGLNDMBDNOB);
		}
		if (FAGMGGJEEDO.AHKIKIIJJNJ != 0)
		{
			AHKIKIIJJNJ = FAGMGGJEEDO.AHKIKIIJJNJ;
		}
		if (FAGMGGJEEDO.KEBPCGHDCNO != 0)
		{
			KEBPCGHDCNO = FAGMGGJEEDO.KEBPCGHDCNO;
		}
		GBCBCEGEAFJ.Add(FAGMGGJEEDO.GBCBCEGEAFJ);
		FBAGOMNJHCN.Add(FAGMGGJEEDO.FBAGOMNJHCN);
		if (FAGMGGJEEDO.DKFLBDENIJJ != null)
		{
			if (DKFLBDENIJJ == null)
			{
				DKFLBDENIJJ = new JHCFGJPMEPJ();
			}
			GKDKGKKGFOE.MergeFrom(FAGMGGJEEDO.GKDKGKKGFOE);
		}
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 34u:
				DCKHJEPAPOG = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (NIJMCNAAMHM == null)
				{
					NIJMCNAAMHM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NIJMCNAAMHM);
				break;
			case 48u:
				AHKIKIIJJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KEBPCGHDCNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				GBCBCEGEAFJ.AddEntriesFrom(NJLELAOLJLP, CFPGJPEJOIO);
				break;
			case 72u:
			case 74u:
				FBAGOMNJHCN.AddEntriesFrom(NJLELAOLJLP, IAGLEPEPNJL);
				break;
			case 82u:
				if (DKFLBDENIJJ == null)
				{
					DKFLBDENIJJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(DKFLBDENIJJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OGLMIDJKPFM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (DCKHJEPAPOG.Length != 0)
		{
			num ^= DCKHJEPAPOG.GetHashCode();
		}
		if (NIJMCNAAMHM != null)
		{
			num ^= EGLNDMBDNOB.GetHashCode();
		}
		if (AHKIKIIJJNJ != 0)
		{
			num ^= AHKIKIIJJNJ.GetHashCode();
		}
		if (KEBPCGHDCNO != 0)
		{
			num ^= KEBPCGHDCNO.GetHashCode();
		}
		num ^= GBCBCEGEAFJ.GetHashCode();
		num ^= FBAGOMNJHCN.GetHashCode();
		if (DKFLBDENIJJ != null)
		{
			num ^= GKDKGKKGFOE.GetHashCode();
		}
		return num;
	}
}
