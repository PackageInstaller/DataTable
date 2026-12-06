using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GFCBPIEBHMJ : FNJFJGIKAEC, IMessage<GFCBPIEBHMJ>, IMessage, IEquatable<GFCBPIEBHMJ>, IDeepCloneable<GFCBPIEBHMJ>
{
	private static readonly MessageParser<GFCBPIEBHMJ> MMNJJHHIGGP = new MessageParser<GFCBPIEBHMJ>(() => new GFCBPIEBHMJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int MNHKBEMMPEJ = 3;

	private uint AEIGIIEPBCG;

	public const int JAPKKNGKEEL = 4;

	private uint HBNEHGDAOLG;

	public const int DLIDOPPJGDH = 5;

	private uint HCBJODBMHIK;

	public const int EFIMMBADIGI = 6;

	private static readonly FieldCodec<uint> KDCKDDPBFLO = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> FGCPJIJKFMH = new RepeatedField<uint>();

	public const int BBOICFHBILH = 7;

	private string HIPACPKIOJA = "";

	public const int DOKFCIKMFNN = 8;

	private string PMKGEJILKHE = "";

	public const int JOGLCJGNDGA = 9;

	private uint BGPCGOEFFEJ;

	public const int KHJLDEGMBPK = 10;

	private uint NONADLJIBJH;

	[DebuggerNonUserCode]
	public static MessageParser<GFCBPIEBHMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttributePanelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KDJCJGALJNF
	{
		get
		{
			return AEIGIIEPBCG;
		}
		set
		{
			AEIGIIEPBCG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DAMAFFHJCHG
	{
		get
		{
			return HBNEHGDAOLG;
		}
		set
		{
			HBNEHGDAOLG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NKBMGNMIJBN => FGCPJIJKFMH;

	[DebuggerNonUserCode]
	public string NNNPJLNGELD
	{
		get
		{
			return HIPACPKIOJA;
		}
		set
		{
			HIPACPKIOJA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IJNPDBMDCNP
	{
		get
		{
			return PMKGEJILKHE;
		}
		set
		{
			PMKGEJILKHE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ACNHDPJCAEN
	{
		get
		{
			return BGPCGOEFFEJ;
		}
		set
		{
			BGPCGOEFFEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OEFMDGGFIAA => KDJCJGALJNF;

	public uint AAIBFNNFLFD => DAMAFFHJCHG;

	public uint BLBAOLKJKLI => DDFILLABJKL;

	public RepeatedField<uint> MICAMJLDEFP => NKBMGNMIJBN;

	public string LIOCHCFHAII => NNNPJLNGELD;

	public string AAEDBDFDAHH => IJNPDBMDCNP;

	public uint NFJDALMIIMK => ACNHDPJCAEN;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	[DebuggerNonUserCode]
	public GFCBPIEBHMJ(GFCBPIEBHMJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		AEIGIIEPBCG = FAGMGGJEEDO.AEIGIIEPBCG;
		HBNEHGDAOLG = FAGMGGJEEDO.HBNEHGDAOLG;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		FGCPJIJKFMH = FAGMGGJEEDO.FGCPJIJKFMH.Clone();
		HIPACPKIOJA = FAGMGGJEEDO.HIPACPKIOJA;
		PMKGEJILKHE = FAGMGGJEEDO.PMKGEJILKHE;
		BGPCGOEFFEJ = FAGMGGJEEDO.BGPCGOEFFEJ;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GFCBPIEBHMJ()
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
		if (KDJCJGALJNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDJCJGALJNF);
		}
		if (DAMAFFHJCHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAMAFFHJCHG);
		}
		if (DDFILLABJKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDFILLABJKL);
		}
		num += FGCPJIJKFMH.CalculateSize(KDCKDDPBFLO);
		if (NNNPJLNGELD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NNNPJLNGELD);
		}
		if (IJNPDBMDCNP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJNPDBMDCNP);
		}
		if (ACNHDPJCAEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACNHDPJCAEN);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		return num;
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
				KDJCJGALJNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DAMAFFHJCHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DDFILLABJKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				FGCPJIJKFMH.AddEntriesFrom(NJLELAOLJLP, KDCKDDPBFLO);
				break;
			case 58u:
				NNNPJLNGELD = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				IJNPDBMDCNP = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				ACNHDPJCAEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFCBPIEBHMJ);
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
		if (KDJCJGALJNF != 0)
		{
			num ^= KDJCJGALJNF.GetHashCode();
		}
		if (DAMAFFHJCHG != 0)
		{
			num ^= DAMAFFHJCHG.GetHashCode();
		}
		if (DDFILLABJKL != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		num ^= FGCPJIJKFMH.GetHashCode();
		if (NNNPJLNGELD.Length != 0)
		{
			num ^= NNNPJLNGELD.GetHashCode();
		}
		if (IJNPDBMDCNP.Length != 0)
		{
			num ^= IJNPDBMDCNP.GetHashCode();
		}
		if (ACNHDPJCAEN != 0)
		{
			num ^= ACNHDPJCAEN.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (KDJCJGALJNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KDJCJGALJNF);
		}
		if (DAMAFFHJCHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DAMAFFHJCHG);
		}
		if (DDFILLABJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DDFILLABJKL);
		}
		FGCPJIJKFMH.WriteTo(PIDKCNDGKEF, KDCKDDPBFLO);
		if (NNNPJLNGELD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NNNPJLNGELD);
		}
		if (IJNPDBMDCNP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IJNPDBMDCNP);
		}
		if (ACNHDPJCAEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(ACNHDPJCAEN);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GFCBPIEBHMJ FAGMGGJEEDO)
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
		if (KDJCJGALJNF != FAGMGGJEEDO.KDJCJGALJNF)
		{
			return false;
		}
		if (DAMAFFHJCHG != FAGMGGJEEDO.DAMAFFHJCHG)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (!FGCPJIJKFMH.Equals(FAGMGGJEEDO.FGCPJIJKFMH))
		{
			return false;
		}
		if (NNNPJLNGELD != FAGMGGJEEDO.NNNPJLNGELD)
		{
			return false;
		}
		if (IJNPDBMDCNP != FAGMGGJEEDO.IJNPDBMDCNP)
		{
			return false;
		}
		if (ACNHDPJCAEN != FAGMGGJEEDO.ACNHDPJCAEN)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GFCBPIEBHMJ Clone()
	{
		return new GFCBPIEBHMJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GFCBPIEBHMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.KDJCJGALJNF != 0)
			{
				KDJCJGALJNF = FAGMGGJEEDO.KDJCJGALJNF;
			}
			if (FAGMGGJEEDO.DAMAFFHJCHG != 0)
			{
				DAMAFFHJCHG = FAGMGGJEEDO.DAMAFFHJCHG;
			}
			if (FAGMGGJEEDO.DDFILLABJKL != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			FGCPJIJKFMH.Add(FAGMGGJEEDO.FGCPJIJKFMH);
			if (FAGMGGJEEDO.NNNPJLNGELD.Length != 0)
			{
				NNNPJLNGELD = FAGMGGJEEDO.NNNPJLNGELD;
			}
			if (FAGMGGJEEDO.IJNPDBMDCNP.Length != 0)
			{
				IJNPDBMDCNP = FAGMGGJEEDO.IJNPDBMDCNP;
			}
			if (FAGMGGJEEDO.ACNHDPJCAEN != 0)
			{
				ACNHDPJCAEN = FAGMGGJEEDO.ACNHDPJCAEN;
			}
			if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
			{
				IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
			}
		}
	}
}
