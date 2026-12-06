using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BAIKBMBFLNB : FNJFJGIKAEC, IMessage<BAIKBMBFLNB>, IMessage, IEquatable<BAIKBMBFLNB>, IDeepCloneable<BAIKBMBFLNB>
{
	private static readonly MessageParser<BAIKBMBFLNB> MMNJJHHIGGP = new MessageParser<BAIKBMBFLNB>(() => new BAIKBMBFLNB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int PMCJCDGEONL = 3;

	private uint KMPIAKPNIMF;

	public const int GOMINLBOKCH = 4;

	private uint OMDANLCDPAP;

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int ILODPIGIPJP = 6;

	private JPKBLHJDOAI APMJGIGHIMF;

	public const int IPLJNFDHPBN = 7;

	private static readonly FieldCodec<uint> AKLKPHGEKIA = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> EGMBMNPGPHC = new RepeatedField<uint>();

	public const int KEMIPOHLEIO = 8;

	private string KONLIMBAGJJ = "";

	public const int LLCBKPNAJHD = 9;

	private static readonly FieldCodec<uint> CMIHLIGJGFH = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> ILFEPPKDIDN = new RepeatedField<uint>();

	public const int FCDJEJDCPON = 10;

	private static readonly FieldCodec<uint> GEDFDHICAIB = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> AKIAHBNEHPB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BAIKBMBFLNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleDairybuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MHGAHHKJAFJ
	{
		get
		{
			return KMPIAKPNIMF;
		}
		set
		{
			KMPIAKPNIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CPDJOLKJDGL
	{
		get
		{
			return OMDANLCDPAP;
		}
		set
		{
			OMDANLCDPAP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MDHLAHJEJEC => EGMBMNPGPHC;

	[DebuggerNonUserCode]
	public string OFOCIOIBEPP
	{
		get
		{
			return KONLIMBAGJJ;
		}
		set
		{
			KONLIMBAGJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EJLLHPFGNBD => ILFEPPKDIDN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CGFEDPBLFGO => AKIAHBNEHPB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LLGJDPHPFBC => MHGAHHKJAFJ;

	public uint HHOBOAGDALE => CPDJOLKJDGL;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI MFDGJNDEAPN => JKHLOJHBMDD;

	public RepeatedField<uint> HNFPIKGOGBC => MDHLAHJEJEC;

	public string MBLGFAHCJKB => OFOCIOIBEPP;

	public RepeatedField<uint> NHHGOPIGBEL => EJLLHPFGNBD;

	public RepeatedField<uint> AFKJJOOPKIE => CGFEDPBLFGO;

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
		if (MHGAHHKJAFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MHGAHHKJAFJ);
		}
		if (CPDJOLKJDGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CPDJOLKJDGL);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (APMJGIGHIMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(JKHLOJHBMDD);
		}
		EGMBMNPGPHC.WriteTo(PIDKCNDGKEF, AKLKPHGEKIA);
		if (OFOCIOIBEPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(OFOCIOIBEPP);
		}
		ILFEPPKDIDN.WriteTo(PIDKCNDGKEF, CMIHLIGJGFH);
		AKIAHBNEHPB.WriteTo(PIDKCNDGKEF, GEDFDHICAIB);
	}

	[DebuggerNonUserCode]
	public BAIKBMBFLNB Clone()
	{
		return new BAIKBMBFLNB(this);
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
		if (MHGAHHKJAFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHGAHHKJAFJ);
		}
		if (CPDJOLKJDGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPDJOLKJDGL);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (APMJGIGHIMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLOJHBMDD);
		}
		num += EGMBMNPGPHC.CalculateSize(AKLKPHGEKIA);
		if (OFOCIOIBEPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OFOCIOIBEPP);
		}
		num += ILFEPPKDIDN.CalculateSize(CMIHLIGJGFH);
		return num + AKIAHBNEHPB.CalculateSize(GEDFDHICAIB);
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
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (MHGAHHKJAFJ != 0)
		{
			num ^= MHGAHHKJAFJ.GetHashCode();
		}
		if (CPDJOLKJDGL != 0)
		{
			num ^= CPDJOLKJDGL.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (APMJGIGHIMF != null)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		num ^= EGMBMNPGPHC.GetHashCode();
		if (OFOCIOIBEPP.Length != 0)
		{
			num ^= OFOCIOIBEPP.GetHashCode();
		}
		num ^= ILFEPPKDIDN.GetHashCode();
		return num ^ AKIAHBNEHPB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BAIKBMBFLNB()
	{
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MHGAHHKJAFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CPDJOLKJDGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 50u:
				if (APMJGIGHIMF == null)
				{
					APMJGIGHIMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(APMJGIGHIMF);
				break;
			case 56u:
			case 58u:
				EGMBMNPGPHC.AddEntriesFrom(NJLELAOLJLP, AKLKPHGEKIA);
				break;
			case 66u:
				OFOCIOIBEPP = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				ILFEPPKDIDN.AddEntriesFrom(NJLELAOLJLP, CMIHLIGJGFH);
				break;
			case 80u:
			case 82u:
				AKIAHBNEHPB.AddEntriesFrom(NJLELAOLJLP, GEDFDHICAIB);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(BAIKBMBFLNB FAGMGGJEEDO)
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
		if (MHGAHHKJAFJ != FAGMGGJEEDO.MHGAHHKJAFJ)
		{
			return false;
		}
		if (CPDJOLKJDGL != FAGMGGJEEDO.CPDJOLKJDGL)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(JKHLOJHBMDD, FAGMGGJEEDO.JKHLOJHBMDD))
		{
			return false;
		}
		if (!EGMBMNPGPHC.Equals(FAGMGGJEEDO.EGMBMNPGPHC))
		{
			return false;
		}
		if (OFOCIOIBEPP != FAGMGGJEEDO.OFOCIOIBEPP)
		{
			return false;
		}
		if (!ILFEPPKDIDN.Equals(FAGMGGJEEDO.ILFEPPKDIDN))
		{
			return false;
		}
		if (!AKIAHBNEHPB.Equals(FAGMGGJEEDO.AKIAHBNEHPB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BAIKBMBFLNB(BAIKBMBFLNB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KMPIAKPNIMF = FAGMGGJEEDO.KMPIAKPNIMF;
		OMDANLCDPAP = FAGMGGJEEDO.OMDANLCDPAP;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JKHLOJHBMDD = ((FAGMGGJEEDO.APMJGIGHIMF != null) ? FAGMGGJEEDO.JKHLOJHBMDD.Clone() : null);
		EGMBMNPGPHC = FAGMGGJEEDO.EGMBMNPGPHC.Clone();
		KONLIMBAGJJ = FAGMGGJEEDO.KONLIMBAGJJ;
		ILFEPPKDIDN = FAGMGGJEEDO.ILFEPPKDIDN.Clone();
		AKIAHBNEHPB = FAGMGGJEEDO.AKIAHBNEHPB.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BAIKBMBFLNB FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.MHGAHHKJAFJ != 0)
		{
			MHGAHHKJAFJ = FAGMGGJEEDO.MHGAHHKJAFJ;
		}
		if (FAGMGGJEEDO.CPDJOLKJDGL != 0)
		{
			CPDJOLKJDGL = FAGMGGJEEDO.CPDJOLKJDGL;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.APMJGIGHIMF != null)
		{
			if (APMJGIGHIMF == null)
			{
				APMJGIGHIMF = new JPKBLHJDOAI();
			}
			JKHLOJHBMDD.MergeFrom(FAGMGGJEEDO.JKHLOJHBMDD);
		}
		EGMBMNPGPHC.Add(FAGMGGJEEDO.EGMBMNPGPHC);
		if (FAGMGGJEEDO.OFOCIOIBEPP.Length != 0)
		{
			OFOCIOIBEPP = FAGMGGJEEDO.OFOCIOIBEPP;
		}
		ILFEPPKDIDN.Add(FAGMGGJEEDO.ILFEPPKDIDN);
		AKIAHBNEHPB.Add(FAGMGGJEEDO.AKIAHBNEHPB);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAIKBMBFLNB);
	}
}
