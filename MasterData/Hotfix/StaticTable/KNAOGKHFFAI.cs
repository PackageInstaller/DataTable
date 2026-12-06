using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNAOGKHFFAI : FNJFJGIKAEC, IMessage<KNAOGKHFFAI>, IMessage, IEquatable<KNAOGKHFFAI>, IDeepCloneable<KNAOGKHFFAI>
{
	private static readonly MessageParser<KNAOGKHFFAI> MMNJJHHIGGP = new MessageParser<KNAOGKHFFAI>(() => new KNAOGKHFFAI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int NHIKOJMEAGF = 3;

	private uint HIKPLMJCIKF;

	public const int DMOFHIGOFJH = 4;

	private uint MMONLGFMBEP;

	public const int KCBIFNDAIBE = 5;

	private uint NIBCDLACBOP;

	public const int KMCIMHGDGJP = 6;

	private static readonly MapField<int, int>.Codec OEJJMLIJIHG = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> IEKIAGOPGCL = new MapField<int, int>();

	public const int IBDHDHJIODD = 7;

	private BNCGODHBJKK EIPBHOBFGGC;

	public const int APBHNFCMDDI = 8;

	private string MJLGEINNNLL = "";

	[DebuggerNonUserCode]
	public static MessageParser<KNAOGKHFFAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABPPMKJLBDD
	{
		get
		{
			return HIKPLMJCIKF;
		}
		set
		{
			HIKPLMJCIKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKHJJNNIENF
	{
		get
		{
			return MMONLGFMBEP;
		}
		set
		{
			MMONLGFMBEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCECEBIHNBH
	{
		get
		{
			return NIBCDLACBOP;
		}
		set
		{
			NIBCDLACBOP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> LKAAMNOPKFB => IEKIAGOPGCL;

	[DebuggerNonUserCode]
	public BNCGODHBJKK DFBOLOCDPMG
	{
		get
		{
			return EIPBHOBFGGC;
		}
		set
		{
			EIPBHOBFGGC = value;
		}
	}

	[DebuggerNonUserCode]
	public string FKNGHINLLHD
	{
		get
		{
			return MJLGEINNNLL;
		}
		set
		{
			MJLGEINNNLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CBFPNKJJKLB => ABPPMKJLBDD;

	public uint KCHBNAKPMJI => FKHJJNNIENF;

	public uint HPFPHIKHJDO => DCECEBIHNBH;

	public MapField<int, int> ICJKJHLFIFG => LKAAMNOPKFB;

	public BNCGODHBJKK GMODJEHJIFC => DFBOLOCDPMG;

	public string PLNPICMMMJM => FKNGHINLLHD;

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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ABPPMKJLBDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FKHJJNNIENF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DCECEBIHNBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				IEKIAGOPGCL.AddEntriesFrom(NJLELAOLJLP, OEJJMLIJIHG);
				break;
			case 58u:
				if (EIPBHOBFGGC == null)
				{
					EIPBHOBFGGC = new BNCGODHBJKK();
				}
				NJLELAOLJLP.ReadMessage(EIPBHOBFGGC);
				break;
			case 66u:
				FKNGHINLLHD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KNAOGKHFFAI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (ABPPMKJLBDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABPPMKJLBDD);
		}
		if (FKHJJNNIENF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKHJJNNIENF);
		}
		if (DCECEBIHNBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCECEBIHNBH);
		}
		num += IEKIAGOPGCL.CalculateSize(OEJJMLIJIHG);
		if (EIPBHOBFGGC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DFBOLOCDPMG);
		}
		if (FKNGHINLLHD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKNGHINLLHD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KNAOGKHFFAI FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (ABPPMKJLBDD != FAGMGGJEEDO.ABPPMKJLBDD)
		{
			return false;
		}
		if (FKHJJNNIENF != FAGMGGJEEDO.FKHJJNNIENF)
		{
			return false;
		}
		if (DCECEBIHNBH != FAGMGGJEEDO.DCECEBIHNBH)
		{
			return false;
		}
		if (!LKAAMNOPKFB.Equals(FAGMGGJEEDO.LKAAMNOPKFB))
		{
			return false;
		}
		if (!object.Equals(DFBOLOCDPMG, FAGMGGJEEDO.DFBOLOCDPMG))
		{
			return false;
		}
		if (FKNGHINLLHD != FAGMGGJEEDO.FKNGHINLLHD)
		{
			return false;
		}
		return true;
	}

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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (ABPPMKJLBDD != 0)
		{
			num ^= ABPPMKJLBDD.GetHashCode();
		}
		if (FKHJJNNIENF != 0)
		{
			num ^= FKHJJNNIENF.GetHashCode();
		}
		if (DCECEBIHNBH != 0)
		{
			num ^= DCECEBIHNBH.GetHashCode();
		}
		num ^= LKAAMNOPKFB.GetHashCode();
		if (EIPBHOBFGGC != null)
		{
			num ^= DFBOLOCDPMG.GetHashCode();
		}
		if (FKNGHINLLHD.Length != 0)
		{
			num ^= FKNGHINLLHD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KNAOGKHFFAI Clone()
	{
		return new KNAOGKHFFAI(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (ABPPMKJLBDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ABPPMKJLBDD);
		}
		if (FKHJJNNIENF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FKHJJNNIENF);
		}
		if (DCECEBIHNBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DCECEBIHNBH);
		}
		IEKIAGOPGCL.WriteTo(PIDKCNDGKEF, OEJJMLIJIHG);
		if (EIPBHOBFGGC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(DFBOLOCDPMG);
		}
		if (FKNGHINLLHD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(FKNGHINLLHD);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNAOGKHFFAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.ABPPMKJLBDD != 0)
		{
			ABPPMKJLBDD = FAGMGGJEEDO.ABPPMKJLBDD;
		}
		if (FAGMGGJEEDO.FKHJJNNIENF != 0)
		{
			FKHJJNNIENF = FAGMGGJEEDO.FKHJJNNIENF;
		}
		if (FAGMGGJEEDO.DCECEBIHNBH != 0)
		{
			DCECEBIHNBH = FAGMGGJEEDO.DCECEBIHNBH;
		}
		IEKIAGOPGCL.Add(FAGMGGJEEDO.IEKIAGOPGCL);
		if (FAGMGGJEEDO.EIPBHOBFGGC != null)
		{
			if (EIPBHOBFGGC == null)
			{
				EIPBHOBFGGC = new BNCGODHBJKK();
			}
			DFBOLOCDPMG.MergeFrom(FAGMGGJEEDO.DFBOLOCDPMG);
		}
		if (FAGMGGJEEDO.FKNGHINLLHD.Length != 0)
		{
			FKNGHINLLHD = FAGMGGJEEDO.FKNGHINLLHD;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNAOGKHFFAI);
	}

	[DebuggerNonUserCode]
	public KNAOGKHFFAI(KNAOGKHFFAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HIKPLMJCIKF = FAGMGGJEEDO.HIKPLMJCIKF;
		MMONLGFMBEP = FAGMGGJEEDO.MMONLGFMBEP;
		NIBCDLACBOP = FAGMGGJEEDO.NIBCDLACBOP;
		IEKIAGOPGCL = FAGMGGJEEDO.IEKIAGOPGCL.Clone();
		DFBOLOCDPMG = ((FAGMGGJEEDO.EIPBHOBFGGC != null) ? FAGMGGJEEDO.DFBOLOCDPMG.Clone() : null);
		MJLGEINNNLL = FAGMGGJEEDO.MJLGEINNNLL;
	}
}
