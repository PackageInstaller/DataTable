using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHGHDCBOGME : FNJFJGIKAEC, IMessage<JHGHDCBOGME>, IMessage, IEquatable<JHGHDCBOGME>, IDeepCloneable<JHGHDCBOGME>
{
	private static readonly MessageParser<JHGHDCBOGME> MMNJJHHIGGP = new MessageParser<JHGHDCBOGME>(() => new JHGHDCBOGME());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int OANJDNCLLAM = 4;

	private uint PHNGNDPCFFA;

	public const int LGJGEALGIBK = 5;

	private uint JCGGNJMJEHE;

	public const int KDNDIOKOEIB = 6;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int GLDMBHCJBHL = 7;

	private JHCFGJPMEPJ DKFLBDENIJJ;

	[DebuggerNonUserCode]
	public static MessageParser<JHGHDCBOGME> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarIndividualrewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint APDEAGJFCDI
	{
		get
		{
			return PHNGNDPCFFA;
		}
		set
		{
			PHNGNDPCFFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint GEGHENLENEF => APDEAGJFCDI;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public JHCFGJPMEPJ LIPOMOGFIOP => GKDKGKKGFOE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (APDEAGJFCDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APDEAGJFCDI);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (DKFLBDENIJJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GKDKGKKGFOE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHGHDCBOGME);
	}

	[DebuggerNonUserCode]
	public JHGHDCBOGME()
	{
	}

	[DebuggerNonUserCode]
	public JHGHDCBOGME(JHGHDCBOGME FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PHNGNDPCFFA = FAGMGGJEEDO.PHNGNDPCFFA;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		GKDKGKKGFOE = ((FAGMGGJEEDO.DKFLBDENIJJ != null) ? FAGMGGJEEDO.GKDKGKKGFOE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (APDEAGJFCDI != 0)
		{
			num ^= APDEAGJFCDI.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (DKFLBDENIJJ != null)
		{
			num ^= GKDKGKKGFOE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHGHDCBOGME FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
		if (FAGMGGJEEDO.APDEAGJFCDI != 0)
		{
			APDEAGJFCDI = FAGMGGJEEDO.APDEAGJFCDI;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				APDEAGJFCDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 58u:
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (APDEAGJFCDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(APDEAGJFCDI);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (DKFLBDENIJJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(GKDKGKKGFOE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JHGHDCBOGME FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (APDEAGJFCDI != FAGMGGJEEDO.APDEAGJFCDI)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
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
	public JHGHDCBOGME Clone()
	{
		return new JHGHDCBOGME(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
