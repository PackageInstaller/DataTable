using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGJFNNLNFCH : FNJFJGIKAEC, IMessage<GGJFNNLNFCH>, IMessage, IEquatable<GGJFNNLNFCH>, IDeepCloneable<GGJFNNLNFCH>
{
	private static readonly MessageParser<GGJFNNLNFCH> MMNJJHHIGGP = new MessageParser<GGJFNNLNFCH>(() => new GGJFNNLNFCH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KDNDIOKOEIB = 2;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int FHOCHBLECEC = 3;

	private JHCFGJPMEPJ GFMOPLOKCDM;

	public const int KLMBHFGGBGL = 4;

	private uint ILMJGEDPJPN;

	[DebuggerNonUserCode]
	public static MessageParser<GGJFNNLNFCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRankReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public JHCFGJPMEPJ MKJOGEMMELC => KMHJAMPPJBD;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGJFNNLNFCH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (GFMOPLOKCDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KMHJAMPPJBD);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GGJFNNLNFCH FAGMGGJEEDO)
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
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!object.Equals(KMHJAMPPJBD, FAGMGGJEEDO.KMHJAMPPJBD))
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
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
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 26u:
				if (GFMOPLOKCDM == null)
				{
					GFMOPLOKCDM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GFMOPLOKCDM);
				break;
			case 32u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GGJFNNLNFCH()
	{
	}

	[DebuggerNonUserCode]
	public GGJFNNLNFCH Clone()
	{
		return new GGJFNNLNFCH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGJFNNLNFCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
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
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (GFMOPLOKCDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KMHJAMPPJBD);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (GFMOPLOKCDM != null)
		{
			num ^= KMHJAMPPJBD.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GGJFNNLNFCH(GGJFNNLNFCH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KMHJAMPPJBD = ((FAGMGGJEEDO.GFMOPLOKCDM != null) ? FAGMGGJEEDO.KMHJAMPPJBD.Clone() : null);
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
	}
}
