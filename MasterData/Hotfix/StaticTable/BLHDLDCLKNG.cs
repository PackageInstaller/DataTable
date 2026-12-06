using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLHDLDCLKNG : FNJFJGIKAEC, IMessage<BLHDLDCLKNG>, IMessage, IEquatable<BLHDLDCLKNG>, IDeepCloneable<BLHDLDCLKNG>
{
	private static readonly MessageParser<BLHDLDCLKNG> MMNJJHHIGGP = new MessageParser<BLHDLDCLKNG>(() => new BLHDLDCLKNG());

	public const int JEMEHILIADL = 1;

	private uint HBLGHHKJIFE;

	public const int MEAIBBJIBMK = 2;

	private uint KLCCAHBKDID;

	public const int JNDOEKCODLE = 3;

	private JPKBLHJDOAI DDGJIFPGMDL;

	public const int DACPKBFJEJK = 4;

	private static readonly FieldCodec<uint> IGJGAJNDEKL = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BFPKBMJMIMO = new RepeatedField<uint>();

	public const int NKEPCFJAMND = 5;

	private uint OKCHCNNDCKI;

	public const int GDHDEDOJMNB = 6;

	private uint BIFOIGICGJG;

	public const int DMGNCBKJCDN = 7;

	private uint DCEOINDBGKM;

	public const int JOAEMLEEGOL = 8;

	private double CKCOHHMOCOI;

	public const int FNBKKPNCEBP = 9;

	private uint HPAGEFJIOGL;

	public const int PECLFEMNJLK = 10;

	private uint LOPIJCHKGBN;

	[DebuggerNonUserCode]
	public static MessageParser<BLHDLDCLKNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UpActivityReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GPNFDGAOIBF
	{
		get
		{
			return HBLGHHKJIFE;
		}
		set
		{
			HBLGHHKJIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKIFPMCEPHE
	{
		get
		{
			return KLCCAHBKDID;
		}
		set
		{
			KLCCAHBKDID = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCMGAOGMOKB
	{
		get
		{
			return DDGJIFPGMDL;
		}
		set
		{
			DDGJIFPGMDL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JOFKANPGNHN => BFPKBMJMIMO;

	[DebuggerNonUserCode]
	public uint JMGNAHEIBLN
	{
		get
		{
			return OKCHCNNDCKI;
		}
		set
		{
			OKCHCNNDCKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MFBIJCHNECN
	{
		get
		{
			return BIFOIGICGJG;
		}
		set
		{
			BIFOIGICGJG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JPMFLLACCNO
	{
		get
		{
			return DCEOINDBGKM;
		}
		set
		{
			DCEOINDBGKM = value;
		}
	}

	[DebuggerNonUserCode]
	public double KKECBFCCMDL
	{
		get
		{
			return CKCOHHMOCOI;
		}
		set
		{
			CKCOHHMOCOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GGMHCKOAKEI
	{
		get
		{
			return HPAGEFJIOGL;
		}
		set
		{
			HPAGEFJIOGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODHGAFCDHAA
	{
		get
		{
			return LOPIJCHKGBN;
		}
		set
		{
			LOPIJCHKGBN = value;
		}
	}

	public uint AMDJDDPDGED => GPNFDGAOIBF;

	public uint PEMIMIAJHNG => EKIFPMCEPHE;

	public JPKBLHJDOAI CENOKJAJNFD => MCMGAOGMOKB;

	public RepeatedField<uint> BHOIKAIOJIH => JOFKANPGNHN;

	public uint NHEMKDMMPNI => JMGNAHEIBLN;

	public uint HLMNJGHCPKJ => MFBIJCHNECN;

	public uint JFFFKCKCICL => JPMFLLACCNO;

	public double BMJLJNHIICJ => KKECBFCCMDL;

	public uint LIEJAKDPGMJ => GGMHCKOAKEI;

	public uint CHKOKOCIADJ => ODHGAFCDHAA;

	[DebuggerNonUserCode]
	public BLHDLDCLKNG(BLHDLDCLKNG FAGMGGJEEDO)
		: this()
	{
		HBLGHHKJIFE = FAGMGGJEEDO.HBLGHHKJIFE;
		KLCCAHBKDID = FAGMGGJEEDO.KLCCAHBKDID;
		MCMGAOGMOKB = ((FAGMGGJEEDO.DDGJIFPGMDL != null) ? FAGMGGJEEDO.MCMGAOGMOKB.Clone() : null);
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO.Clone();
		OKCHCNNDCKI = FAGMGGJEEDO.OKCHCNNDCKI;
		BIFOIGICGJG = FAGMGGJEEDO.BIFOIGICGJG;
		DCEOINDBGKM = FAGMGGJEEDO.DCEOINDBGKM;
		CKCOHHMOCOI = FAGMGGJEEDO.CKCOHHMOCOI;
		HPAGEFJIOGL = FAGMGGJEEDO.HPAGEFJIOGL;
		LOPIJCHKGBN = FAGMGGJEEDO.LOPIJCHKGBN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLHDLDCLKNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNFDGAOIBF != 0)
		{
			GPNFDGAOIBF = FAGMGGJEEDO.GPNFDGAOIBF;
		}
		if (FAGMGGJEEDO.EKIFPMCEPHE != 0)
		{
			EKIFPMCEPHE = FAGMGGJEEDO.EKIFPMCEPHE;
		}
		if (FAGMGGJEEDO.DDGJIFPGMDL != null)
		{
			if (DDGJIFPGMDL == null)
			{
				DDGJIFPGMDL = new JPKBLHJDOAI();
			}
			MCMGAOGMOKB.MergeFrom(FAGMGGJEEDO.MCMGAOGMOKB);
		}
		BFPKBMJMIMO.Add(FAGMGGJEEDO.BFPKBMJMIMO);
		if (FAGMGGJEEDO.JMGNAHEIBLN != 0)
		{
			JMGNAHEIBLN = FAGMGGJEEDO.JMGNAHEIBLN;
		}
		if (FAGMGGJEEDO.MFBIJCHNECN != 0)
		{
			MFBIJCHNECN = FAGMGGJEEDO.MFBIJCHNECN;
		}
		if (FAGMGGJEEDO.JPMFLLACCNO != 0)
		{
			JPMFLLACCNO = FAGMGGJEEDO.JPMFLLACCNO;
		}
		if (FAGMGGJEEDO.KKECBFCCMDL != 0.0)
		{
			KKECBFCCMDL = FAGMGGJEEDO.KKECBFCCMDL;
		}
		if (FAGMGGJEEDO.GGMHCKOAKEI != 0)
		{
			GGMHCKOAKEI = FAGMGGJEEDO.GGMHCKOAKEI;
		}
		if (FAGMGGJEEDO.ODHGAFCDHAA != 0)
		{
			ODHGAFCDHAA = FAGMGGJEEDO.ODHGAFCDHAA;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLHDLDCLKNG);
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
				GPNFDGAOIBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EKIFPMCEPHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (DDGJIFPGMDL == null)
				{
					DDGJIFPGMDL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DDGJIFPGMDL);
				break;
			case 32u:
			case 34u:
				BFPKBMJMIMO.AddEntriesFrom(NJLELAOLJLP, IGJGAJNDEKL);
				break;
			case 40u:
				JMGNAHEIBLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MFBIJCHNECN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JPMFLLACCNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 65u:
				KKECBFCCMDL = NJLELAOLJLP.ReadDouble();
				break;
			case 72u:
				GGMHCKOAKEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				ODHGAFCDHAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BLHDLDCLKNG Clone()
	{
		return new BLHDLDCLKNG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BLHDLDCLKNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNFDGAOIBF != FAGMGGJEEDO.GPNFDGAOIBF)
		{
			return false;
		}
		if (EKIFPMCEPHE != FAGMGGJEEDO.EKIFPMCEPHE)
		{
			return false;
		}
		if (!object.Equals(MCMGAOGMOKB, FAGMGGJEEDO.MCMGAOGMOKB))
		{
			return false;
		}
		if (!BFPKBMJMIMO.Equals(FAGMGGJEEDO.BFPKBMJMIMO))
		{
			return false;
		}
		if (JMGNAHEIBLN != FAGMGGJEEDO.JMGNAHEIBLN)
		{
			return false;
		}
		if (MFBIJCHNECN != FAGMGGJEEDO.MFBIJCHNECN)
		{
			return false;
		}
		if (JPMFLLACCNO != FAGMGGJEEDO.JPMFLLACCNO)
		{
			return false;
		}
		if (KKECBFCCMDL != FAGMGGJEEDO.KKECBFCCMDL)
		{
			return false;
		}
		if (GGMHCKOAKEI != FAGMGGJEEDO.GGMHCKOAKEI)
		{
			return false;
		}
		if (ODHGAFCDHAA != FAGMGGJEEDO.ODHGAFCDHAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNFDGAOIBF != 0)
		{
			num ^= GPNFDGAOIBF.GetHashCode();
		}
		if (EKIFPMCEPHE != 0)
		{
			num ^= EKIFPMCEPHE.GetHashCode();
		}
		if (DDGJIFPGMDL != null)
		{
			num ^= MCMGAOGMOKB.GetHashCode();
		}
		num ^= BFPKBMJMIMO.GetHashCode();
		if (JMGNAHEIBLN != 0)
		{
			num ^= JMGNAHEIBLN.GetHashCode();
		}
		if (MFBIJCHNECN != 0)
		{
			num ^= MFBIJCHNECN.GetHashCode();
		}
		if (JPMFLLACCNO != 0)
		{
			num ^= JPMFLLACCNO.GetHashCode();
		}
		if (KKECBFCCMDL != 0.0)
		{
			num ^= KKECBFCCMDL.GetHashCode();
		}
		if (GGMHCKOAKEI != 0)
		{
			num ^= GGMHCKOAKEI.GetHashCode();
		}
		if (ODHGAFCDHAA != 0)
		{
			num ^= ODHGAFCDHAA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNFDGAOIBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPNFDGAOIBF);
		}
		if (EKIFPMCEPHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKIFPMCEPHE);
		}
		if (DDGJIFPGMDL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCMGAOGMOKB);
		}
		num += BFPKBMJMIMO.CalculateSize(IGJGAJNDEKL);
		if (JMGNAHEIBLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMGNAHEIBLN);
		}
		if (MFBIJCHNECN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFBIJCHNECN);
		}
		if (JPMFLLACCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPMFLLACCNO);
		}
		if (KKECBFCCMDL != 0.0)
		{
			num += 9;
		}
		if (GGMHCKOAKEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGMHCKOAKEI);
		}
		if (ODHGAFCDHAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODHGAFCDHAA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GPNFDGAOIBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GPNFDGAOIBF);
		}
		if (EKIFPMCEPHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EKIFPMCEPHE);
		}
		if (DDGJIFPGMDL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MCMGAOGMOKB);
		}
		BFPKBMJMIMO.WriteTo(PIDKCNDGKEF, IGJGAJNDEKL);
		if (JMGNAHEIBLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JMGNAHEIBLN);
		}
		if (MFBIJCHNECN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MFBIJCHNECN);
		}
		if (JPMFLLACCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JPMFLLACCNO);
		}
		if (KKECBFCCMDL != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(KKECBFCCMDL);
		}
		if (GGMHCKOAKEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GGMHCKOAKEI);
		}
		if (ODHGAFCDHAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ODHGAFCDHAA);
		}
	}

	public override long GetID()
	{
		return GPNFDGAOIBF;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BLHDLDCLKNG()
	{
	}
}
