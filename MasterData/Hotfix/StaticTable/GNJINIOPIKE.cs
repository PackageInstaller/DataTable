using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GNJINIOPIKE : FNJFJGIKAEC, IMessage<GNJINIOPIKE>, IMessage, IEquatable<GNJINIOPIKE>, IDeepCloneable<GNJINIOPIKE>
{
	private static readonly MessageParser<GNJINIOPIKE> MMNJJHHIGGP = new MessageParser<GNJINIOPIKE>(() => new GNJINIOPIKE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int HKKKCBGPEBO = 5;

	private uint FEJJBALAEIF;

	public const int LONHGJKMKJD = 6;

	private uint AGIMDGJEJKA;

	public const int HIKJNHBNOCN = 7;

	private uint JGJBNJIKJAM;

	public const int NMJPMOBPHMC = 8;

	private JHCFGJPMEPJ APHJIJPFOMO;

	public const int BDHDLNKPCPB = 9;

	private JHCFGJPMEPJ INDJIDNJAHD;

	[DebuggerNonUserCode]
	public static MessageParser<GNJINIOPIKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportAmmunitionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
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
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMHAPAIODCD
	{
		get
		{
			return AGIMDGJEJKA;
		}
		set
		{
			AGIMDGJEJKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGPJDBOOCFF
	{
		get
		{
			return JGJBNJIKJAM;
		}
		set
		{
			JGJBNJIKJAM = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ JEPNNFODFBA
	{
		get
		{
			return APHJIJPFOMO;
		}
		set
		{
			APHJIJPFOMO = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NMLNFDPIDBB
	{
		get
		{
			return INDJIDNJAHD;
		}
		set
		{
			INDJIDNJAHD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public uint LPMDCBCEILG => GMHAPAIODCD;

	public uint JGAEACFOCNA => NGPJDBOOCFF;

	public JHCFGJPMEPJ OOKMHHBCBEI => JEPNNFODFBA;

	public JHCFGJPMEPJ DNHKFKHNIAL => NMLNFDPIDBB;

	[DebuggerNonUserCode]
	public bool Equals(GNJINIOPIKE FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (GMHAPAIODCD != FAGMGGJEEDO.GMHAPAIODCD)
		{
			return false;
		}
		if (NGPJDBOOCFF != FAGMGGJEEDO.NGPJDBOOCFF)
		{
			return false;
		}
		if (!object.Equals(JEPNNFODFBA, FAGMGGJEEDO.JEPNNFODFBA))
		{
			return false;
		}
		if (!object.Equals(NMLNFDPIDBB, FAGMGGJEEDO.NMLNFDPIDBB))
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (GMHAPAIODCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMHAPAIODCD);
		}
		if (NGPJDBOOCFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGPJDBOOCFF);
		}
		if (APHJIJPFOMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEPNNFODFBA);
		}
		if (INDJIDNJAHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMLNFDPIDBB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GNJINIOPIKE Clone()
	{
		return new GNJINIOPIKE(this);
	}

	[DebuggerNonUserCode]
	public GNJINIOPIKE(GNJINIOPIKE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		AGIMDGJEJKA = FAGMGGJEEDO.AGIMDGJEJKA;
		JGJBNJIKJAM = FAGMGGJEEDO.JGJBNJIKJAM;
		JEPNNFODFBA = ((FAGMGGJEEDO.APHJIJPFOMO != null) ? FAGMGGJEEDO.JEPNNFODFBA.Clone() : null);
		NMLNFDPIDBB = ((FAGMGGJEEDO.INDJIDNJAHD != null) ? FAGMGGJEEDO.NMLNFDPIDBB.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNJINIOPIKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
		{
			GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
		}
		if (FAGMGGJEEDO.GMHAPAIODCD != 0)
		{
			GMHAPAIODCD = FAGMGGJEEDO.GMHAPAIODCD;
		}
		if (FAGMGGJEEDO.NGPJDBOOCFF != 0)
		{
			NGPJDBOOCFF = FAGMGGJEEDO.NGPJDBOOCFF;
		}
		if (FAGMGGJEEDO.APHJIJPFOMO != null)
		{
			if (APHJIJPFOMO == null)
			{
				APHJIJPFOMO = new JHCFGJPMEPJ();
			}
			JEPNNFODFBA.MergeFrom(FAGMGGJEEDO.JEPNNFODFBA);
		}
		if (FAGMGGJEEDO.INDJIDNJAHD != null)
		{
			if (INDJIDNJAHD == null)
			{
				INDJIDNJAHD = new JHCFGJPMEPJ();
			}
			NMLNFDPIDBB.MergeFrom(FAGMGGJEEDO.NMLNFDPIDBB);
		}
	}

	[DebuggerNonUserCode]
	public GNJINIOPIKE()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (GMHAPAIODCD != 0)
		{
			num ^= GMHAPAIODCD.GetHashCode();
		}
		if (NGPJDBOOCFF != 0)
		{
			num ^= NGPJDBOOCFF.GetHashCode();
		}
		if (APHJIJPFOMO != null)
		{
			num ^= JEPNNFODFBA.GetHashCode();
		}
		if (INDJIDNJAHD != null)
		{
			num ^= NMLNFDPIDBB.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (GMHAPAIODCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GMHAPAIODCD);
		}
		if (NGPJDBOOCFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NGPJDBOOCFF);
		}
		if (APHJIJPFOMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(JEPNNFODFBA);
		}
		if (INDJIDNJAHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(NMLNFDPIDBB);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNJINIOPIKE);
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GMHAPAIODCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NGPJDBOOCFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (APHJIJPFOMO == null)
				{
					APHJIJPFOMO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(APHJIJPFOMO);
				break;
			case 74u:
				if (INDJIDNJAHD == null)
				{
					INDJIDNJAHD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(INDJIDNJAHD);
				break;
			}
		}
	}
}
