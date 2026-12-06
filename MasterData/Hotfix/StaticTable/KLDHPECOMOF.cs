using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KLDHPECOMOF : FNJFJGIKAEC, IMessage<KLDHPECOMOF>, IMessage, IEquatable<KLDHPECOMOF>, IDeepCloneable<KLDHPECOMOF>
{
	private static readonly MessageParser<KLDHPECOMOF> MMNJJHHIGGP = new MessageParser<KLDHPECOMOF>(() => new KLDHPECOMOF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int LLNOEJGJFGM = 3;

	private uint NGHJKABBABC;

	public const int KDNDIOKOEIB = 4;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int FHOCHBLECEC = 5;

	private JHCFGJPMEPJ GFMOPLOKCDM;

	public const int BPFAFKDDEBD = 6;

	private JPKBLHJDOAI MEFEIBMOODE;

	public const int ADOMIMJPHNE = 7;

	private uint FOAMBMDHMOD;

	public const int AKJNFJMFPNM = 8;

	private string GPIACIHCNIA = "";

	[DebuggerNonUserCode]
	public static MessageParser<KLDHPECOMOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackLoginReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KBNKKBJPLHF
	{
		get
		{
			return NGHJKABBABC;
		}
		set
		{
			NGHJKABBABC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ KMHJAMPPJBD
	{
		get
		{
			return GFMOPLOKCDM;
		}
		set
		{
			GFMOPLOKCDM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MMCPJIMNFPP
	{
		get
		{
			return MEFEIBMOODE;
		}
		set
		{
			MEFEIBMOODE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIABAKDFDMN
	{
		get
		{
			return FOAMBMDHMOD;
		}
		set
		{
			FOAMBMDHMOD = value;
		}
	}

	[DebuggerNonUserCode]
	public string CNPCBMAIIGG
	{
		get
		{
			return GPIACIHCNIA;
		}
		set
		{
			GPIACIHCNIA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OAFDODKIJFG => KBNKKBJPLHF;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public JHCFGJPMEPJ MKJOGEMMELC => KMHJAMPPJBD;

	public JPKBLHJDOAI HLKLAPDKCLH => MMCPJIMNFPP;

	public uint HFEHAIICHFN => CIABAKDFDMN;

	public string AMAOCFJCGKA => CNPCBMAIIGG;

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
		if (KBNKKBJPLHF != 0)
		{
			num ^= KBNKKBJPLHF.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (GFMOPLOKCDM != null)
		{
			num ^= KMHJAMPPJBD.GetHashCode();
		}
		if (MEFEIBMOODE != null)
		{
			num ^= MMCPJIMNFPP.GetHashCode();
		}
		if (CIABAKDFDMN != 0)
		{
			num ^= CIABAKDFDMN.GetHashCode();
		}
		if (CNPCBMAIIGG.Length != 0)
		{
			num ^= CNPCBMAIIGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KLDHPECOMOF(KLDHPECOMOF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NGHJKABBABC = FAGMGGJEEDO.NGHJKABBABC;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KMHJAMPPJBD = ((FAGMGGJEEDO.GFMOPLOKCDM != null) ? FAGMGGJEEDO.KMHJAMPPJBD.Clone() : null);
		MMCPJIMNFPP = ((FAGMGGJEEDO.MEFEIBMOODE != null) ? FAGMGGJEEDO.MMCPJIMNFPP.Clone() : null);
		FOAMBMDHMOD = FAGMGGJEEDO.FOAMBMDHMOD;
		GPIACIHCNIA = FAGMGGJEEDO.GPIACIHCNIA;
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
				KBNKKBJPLHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 42u:
				if (GFMOPLOKCDM == null)
				{
					GFMOPLOKCDM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GFMOPLOKCDM);
				break;
			case 50u:
				if (MEFEIBMOODE == null)
				{
					MEFEIBMOODE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MEFEIBMOODE);
				break;
			case 56u:
				CIABAKDFDMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				CNPCBMAIIGG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLDHPECOMOF);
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
		if (KBNKKBJPLHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBNKKBJPLHF);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (GFMOPLOKCDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMHJAMPPJBD);
		}
		if (MEFEIBMOODE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMCPJIMNFPP);
		}
		if (CIABAKDFDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIABAKDFDMN);
		}
		if (CNPCBMAIIGG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CNPCBMAIIGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KLDHPECOMOF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KLDHPECOMOF FAGMGGJEEDO)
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
		if (KBNKKBJPLHF != FAGMGGJEEDO.KBNKKBJPLHF)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!object.Equals(KMHJAMPPJBD, FAGMGGJEEDO.KMHJAMPPJBD))
		{
			return false;
		}
		if (!object.Equals(MMCPJIMNFPP, FAGMGGJEEDO.MMCPJIMNFPP))
		{
			return false;
		}
		if (CIABAKDFDMN != FAGMGGJEEDO.CIABAKDFDMN)
		{
			return false;
		}
		if (CNPCBMAIIGG != FAGMGGJEEDO.CNPCBMAIIGG)
		{
			return false;
		}
		return true;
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
		if (KBNKKBJPLHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KBNKKBJPLHF);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (GFMOPLOKCDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KMHJAMPPJBD);
		}
		if (MEFEIBMOODE != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MMCPJIMNFPP);
		}
		if (CIABAKDFDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CIABAKDFDMN);
		}
		if (CNPCBMAIIGG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(CNPCBMAIIGG);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KLDHPECOMOF FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.KBNKKBJPLHF != 0)
		{
			KBNKKBJPLHF = FAGMGGJEEDO.KBNKKBJPLHF;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.GFMOPLOKCDM != null)
		{
			if (GFMOPLOKCDM == null)
			{
				GFMOPLOKCDM = new JHCFGJPMEPJ();
			}
			KMHJAMPPJBD.MergeFrom(FAGMGGJEEDO.KMHJAMPPJBD);
		}
		if (FAGMGGJEEDO.MEFEIBMOODE != null)
		{
			if (MEFEIBMOODE == null)
			{
				MEFEIBMOODE = new JPKBLHJDOAI();
			}
			MMCPJIMNFPP.MergeFrom(FAGMGGJEEDO.MMCPJIMNFPP);
		}
		if (FAGMGGJEEDO.CIABAKDFDMN != 0)
		{
			CIABAKDFDMN = FAGMGGJEEDO.CIABAKDFDMN;
		}
		if (FAGMGGJEEDO.CNPCBMAIIGG.Length != 0)
		{
			CNPCBMAIIGG = FAGMGGJEEDO.CNPCBMAIIGG;
		}
	}

	[DebuggerNonUserCode]
	public KLDHPECOMOF Clone()
	{
		return new KLDHPECOMOF(this);
	}
}
