using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIFDANJGOBA : FNJFJGIKAEC, IMessage<KIFDANJGOBA>, IMessage, IEquatable<KIFDANJGOBA>, IDeepCloneable<KIFDANJGOBA>
{
	private static readonly MessageParser<KIFDANJGOBA> MMNJJHHIGGP = new MessageParser<KIFDANJGOBA>(() => new KIFDANJGOBA());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int PAFPEPPBKHG = 3;

	private JHCFGJPMEPJ IPGGAHHACHJ;

	public const int AFEAHIPMPBE = 4;

	private double EKGNJCBEODN;

	public const int JCIPFEJKBOH = 5;

	private uint OAFLJPPIHPA;

	public const int HKLELLBJJIJ = 6;

	private uint EFNPLDPDBEL;

	public const int GPLMNEPMPMM = 7;

	private static readonly MapField<uint, uint>.Codec INALDHOMJOB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> KIAAIJLEDDC = new MapField<uint, uint>();

	public const int LAMFCBJODKC = 8;

	private static readonly MapField<uint, uint>.Codec NFMBKIKFGIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> NBOLMBIOPFP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KIFDANJGOBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JHCFGJPMEPJ LFMLJDALFEK
	{
		get
		{
			return IPGGAHHACHJ;
		}
		set
		{
			IPGGAHHACHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public double KLLOGGBEBPP
	{
		get
		{
			return EKGNJCBEODN;
		}
		set
		{
			EKGNJCBEODN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LEJPEFGJFLJ
	{
		get
		{
			return OAFLJPPIHPA;
		}
		set
		{
			OAFLJPPIHPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OPPJLAANDMD
	{
		get
		{
			return EFNPLDPDBEL;
		}
		set
		{
			EFNPLDPDBEL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ADOOCEBCAIC => KIAAIJLEDDC;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GIEADEKHNJG => NBOLMBIOPFP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public JHCFGJPMEPJ OPALIHJECHF => LFMLJDALFEK;

	public double MCPDEKIHDHG => KLLOGGBEBPP;

	public uint BJBKKCKJEGE => LEJPEFGJFLJ;

	public uint EFKLPICPEEE => OPPJLAANDMD;

	public MapField<uint, uint> BPGLKMJMMJL => ADOOCEBCAIC;

	public MapField<uint, uint> KOGMLIGIJCJ => GIEADEKHNJG;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (IPGGAHHACHJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFMLJDALFEK);
		}
		if (KLLOGGBEBPP != 0.0)
		{
			num += 9;
		}
		if (LEJPEFGJFLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEJPEFGJFLJ);
		}
		if (OPPJLAANDMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPPJLAANDMD);
		}
		num += KIAAIJLEDDC.CalculateSize(INALDHOMJOB);
		return num + NBOLMBIOPFP.CalculateSize(NFMBKIKFGIF);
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
				if (IPGGAHHACHJ == null)
				{
					IPGGAHHACHJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(IPGGAHHACHJ);
				break;
			case 33u:
				KLLOGGBEBPP = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				LEJPEFGJFLJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OPPJLAANDMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				KIAAIJLEDDC.AddEntriesFrom(NJLELAOLJLP, INALDHOMJOB);
				break;
			case 66u:
				NBOLMBIOPFP.AddEntriesFrom(NJLELAOLJLP, NFMBKIKFGIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KIFDANJGOBA FAGMGGJEEDO)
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
		if (!object.Equals(LFMLJDALFEK, FAGMGGJEEDO.LFMLJDALFEK))
		{
			return false;
		}
		if (KLLOGGBEBPP != FAGMGGJEEDO.KLLOGGBEBPP)
		{
			return false;
		}
		if (LEJPEFGJFLJ != FAGMGGJEEDO.LEJPEFGJFLJ)
		{
			return false;
		}
		if (OPPJLAANDMD != FAGMGGJEEDO.OPPJLAANDMD)
		{
			return false;
		}
		if (!ADOOCEBCAIC.Equals(FAGMGGJEEDO.ADOOCEBCAIC))
		{
			return false;
		}
		if (!GIEADEKHNJG.Equals(FAGMGGJEEDO.GIEADEKHNJG))
		{
			return false;
		}
		return true;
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
		if (IPGGAHHACHJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFMLJDALFEK);
		}
		if (KLLOGGBEBPP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(KLLOGGBEBPP);
		}
		if (LEJPEFGJFLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LEJPEFGJFLJ);
		}
		if (OPPJLAANDMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OPPJLAANDMD);
		}
		KIAAIJLEDDC.WriteTo(PIDKCNDGKEF, INALDHOMJOB);
		NBOLMBIOPFP.WriteTo(PIDKCNDGKEF, NFMBKIKFGIF);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIFDANJGOBA);
	}

	[DebuggerNonUserCode]
	public KIFDANJGOBA(KIFDANJGOBA FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		LFMLJDALFEK = ((FAGMGGJEEDO.IPGGAHHACHJ != null) ? FAGMGGJEEDO.LFMLJDALFEK.Clone() : null);
		EKGNJCBEODN = FAGMGGJEEDO.EKGNJCBEODN;
		OAFLJPPIHPA = FAGMGGJEEDO.OAFLJPPIHPA;
		EFNPLDPDBEL = FAGMGGJEEDO.EFNPLDPDBEL;
		KIAAIJLEDDC = FAGMGGJEEDO.KIAAIJLEDDC.Clone();
		NBOLMBIOPFP = FAGMGGJEEDO.NBOLMBIOPFP.Clone();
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
		if (IPGGAHHACHJ != null)
		{
			num ^= LFMLJDALFEK.GetHashCode();
		}
		if (KLLOGGBEBPP != 0.0)
		{
			num ^= KLLOGGBEBPP.GetHashCode();
		}
		if (LEJPEFGJFLJ != 0)
		{
			num ^= LEJPEFGJFLJ.GetHashCode();
		}
		if (OPPJLAANDMD != 0)
		{
			num ^= OPPJLAANDMD.GetHashCode();
		}
		num ^= ADOOCEBCAIC.GetHashCode();
		return num ^ GIEADEKHNJG.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIFDANJGOBA FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IPGGAHHACHJ != null)
		{
			if (IPGGAHHACHJ == null)
			{
				IPGGAHHACHJ = new JHCFGJPMEPJ();
			}
			LFMLJDALFEK.MergeFrom(FAGMGGJEEDO.LFMLJDALFEK);
		}
		if (FAGMGGJEEDO.KLLOGGBEBPP != 0.0)
		{
			KLLOGGBEBPP = FAGMGGJEEDO.KLLOGGBEBPP;
		}
		if (FAGMGGJEEDO.LEJPEFGJFLJ != 0)
		{
			LEJPEFGJFLJ = FAGMGGJEEDO.LEJPEFGJFLJ;
		}
		if (FAGMGGJEEDO.OPPJLAANDMD != 0)
		{
			OPPJLAANDMD = FAGMGGJEEDO.OPPJLAANDMD;
		}
		KIAAIJLEDDC.Add(FAGMGGJEEDO.KIAAIJLEDDC);
		NBOLMBIOPFP.Add(FAGMGGJEEDO.NBOLMBIOPFP);
	}

	[DebuggerNonUserCode]
	public KIFDANJGOBA()
	{
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public KIFDANJGOBA Clone()
	{
		return new KIFDANJGOBA(this);
	}
}
