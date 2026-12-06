using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOGJDFAGDHG : FNJFJGIKAEC, IMessage<JOGJDFAGDHG>, IMessage, IEquatable<JOGJDFAGDHG>, IDeepCloneable<JOGJDFAGDHG>
{
	private static readonly MessageParser<JOGJDFAGDHG> MMNJJHHIGGP = new MessageParser<JOGJDFAGDHG>(() => new JOGJDFAGDHG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int DDNALKCOKHC = 3;

	private JPKBLHJDOAI KKPNHIKONEI;

	public const int KDNDIOKOEIB = 4;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int FHOCHBLECEC = 5;

	private JHCFGJPMEPJ GFMOPLOKCDM;

	[DebuggerNonUserCode]
	public static MessageParser<JOGJDFAGDHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackBoxReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MLHKAJMOIDA
	{
		get
		{
			return KKPNHIKONEI;
		}
		set
		{
			KKPNHIKONEI = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI JLEBAFHKPLE => MLHKAJMOIDA;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public JHCFGJPMEPJ MKJOGEMMELC => KMHJAMPPJBD;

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
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 26u:
				if (KKPNHIKONEI == null)
				{
					KKPNHIKONEI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KKPNHIKONEI);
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
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (KKPNHIKONEI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MLHKAJMOIDA);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (GFMOPLOKCDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMHJAMPPJBD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JOGJDFAGDHG(JOGJDFAGDHG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		MLHKAJMOIDA = ((FAGMGGJEEDO.KKPNHIKONEI != null) ? FAGMGGJEEDO.MLHKAJMOIDA.Clone() : null);
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KMHJAMPPJBD = ((FAGMGGJEEDO.GFMOPLOKCDM != null) ? FAGMGGJEEDO.KMHJAMPPJBD.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (KKPNHIKONEI != null)
		{
			num ^= MLHKAJMOIDA.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (GFMOPLOKCDM != null)
		{
			num ^= KMHJAMPPJBD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOGJDFAGDHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.KKPNHIKONEI != null)
		{
			if (KKPNHIKONEI == null)
			{
				KKPNHIKONEI = new JPKBLHJDOAI();
			}
			MLHKAJMOIDA.MergeFrom(FAGMGGJEEDO.MLHKAJMOIDA);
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
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JOGJDFAGDHG Clone()
	{
		return new JOGJDFAGDHG(this);
	}

	[DebuggerNonUserCode]
	public JOGJDFAGDHG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JOGJDFAGDHG FAGMGGJEEDO)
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
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!object.Equals(MLHKAJMOIDA, FAGMGGJEEDO.MLHKAJMOIDA))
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
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOGJDFAGDHG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (KKPNHIKONEI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MLHKAJMOIDA);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (GFMOPLOKCDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KMHJAMPPJBD);
		}
	}
}
