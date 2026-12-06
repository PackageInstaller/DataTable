using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EELCEOMCCKL : FNJFJGIKAEC, IMessage<EELCEOMCCKL>, IMessage, IEquatable<EELCEOMCCKL>, IDeepCloneable<EELCEOMCCKL>
{
	private static readonly MessageParser<EELCEOMCCKL> MMNJJHHIGGP = new MessageParser<EELCEOMCCKL>(() => new EELCEOMCCKL());

	public const int EPCGKEKMDMM = 1;

	private uint OGMAJDNJMNA;

	public const int EIBNOKIEGOO = 2;

	private uint ECKEDHKAGCD;

	public const int FNMLIHHKIKD = 3;

	private uint DAGIJBCFKBE;

	public const int DJODFEEABHP = 4;

	private uint MJFJINGOGLA;

	public const int ENBPMPHGCAM = 5;

	private uint HDLDEEKDHBK;

	public const int PNLFLFIAOBA = 6;

	private uint AODODPCENAG;

	public const int AOINFKHMFCO = 7;

	private static readonly MapField<uint, uint>.Codec LHGLAOIDFCF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> CMJJAJEHGFH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EELCEOMCCKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IGGMNNILBPO
	{
		get
		{
			return OGMAJDNJMNA;
		}
		set
		{
			OGMAJDNJMNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FDLONCPJKKI
	{
		get
		{
			return ECKEDHKAGCD;
		}
		set
		{
			ECKEDHKAGCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CNCLHIDICFE
	{
		get
		{
			return DAGIJBCFKBE;
		}
		set
		{
			DAGIJBCFKBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HKFDBADMANB
	{
		get
		{
			return MJFJINGOGLA;
		}
		set
		{
			MJFJINGOGLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCJAKECHCHL
	{
		get
		{
			return HDLDEEKDHBK;
		}
		set
		{
			HDLDEEKDHBK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHFFALFMPLD
	{
		get
		{
			return AODODPCENAG;
		}
		set
		{
			AODODPCENAG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JEHOPHKDJLF => CMJJAJEHGFH;

	[DebuggerNonUserCode]
	public bool Equals(EELCEOMCCKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IGGMNNILBPO != FAGMGGJEEDO.IGGMNNILBPO)
		{
			return false;
		}
		if (FDLONCPJKKI != FAGMGGJEEDO.FDLONCPJKKI)
		{
			return false;
		}
		if (CNCLHIDICFE != FAGMGGJEEDO.CNCLHIDICFE)
		{
			return false;
		}
		if (HKFDBADMANB != FAGMGGJEEDO.HKFDBADMANB)
		{
			return false;
		}
		if (GCJAKECHCHL != FAGMGGJEEDO.GCJAKECHCHL)
		{
			return false;
		}
		if (MHFFALFMPLD != FAGMGGJEEDO.MHFFALFMPLD)
		{
			return false;
		}
		if (!JEHOPHKDJLF.Equals(FAGMGGJEEDO.JEHOPHKDJLF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EELCEOMCCKL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IGGMNNILBPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGGMNNILBPO);
		}
		if (FDLONCPJKKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDLONCPJKKI);
		}
		if (CNCLHIDICFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNCLHIDICFE);
		}
		if (HKFDBADMANB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKFDBADMANB);
		}
		if (GCJAKECHCHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCJAKECHCHL);
		}
		if (MHFFALFMPLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHFFALFMPLD);
		}
		return num + CMJJAJEHGFH.CalculateSize(LHGLAOIDFCF);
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
				IGGMNNILBPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FDLONCPJKKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CNCLHIDICFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HKFDBADMANB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GCJAKECHCHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MHFFALFMPLD = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				CMJJAJEHGFH.AddEntriesFrom(NJLELAOLJLP, LHGLAOIDFCF);
				break;
			}
		}
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IGGMNNILBPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IGGMNNILBPO);
		}
		if (FDLONCPJKKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FDLONCPJKKI);
		}
		if (CNCLHIDICFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CNCLHIDICFE);
		}
		if (HKFDBADMANB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HKFDBADMANB);
		}
		if (GCJAKECHCHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GCJAKECHCHL);
		}
		if (MHFFALFMPLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MHFFALFMPLD);
		}
		CMJJAJEHGFH.WriteTo(PIDKCNDGKEF, LHGLAOIDFCF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EELCEOMCCKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IGGMNNILBPO != 0)
			{
				IGGMNNILBPO = FAGMGGJEEDO.IGGMNNILBPO;
			}
			if (FAGMGGJEEDO.FDLONCPJKKI != 0)
			{
				FDLONCPJKKI = FAGMGGJEEDO.FDLONCPJKKI;
			}
			if (FAGMGGJEEDO.CNCLHIDICFE != 0)
			{
				CNCLHIDICFE = FAGMGGJEEDO.CNCLHIDICFE;
			}
			if (FAGMGGJEEDO.HKFDBADMANB != 0)
			{
				HKFDBADMANB = FAGMGGJEEDO.HKFDBADMANB;
			}
			if (FAGMGGJEEDO.GCJAKECHCHL != 0)
			{
				GCJAKECHCHL = FAGMGGJEEDO.GCJAKECHCHL;
			}
			if (FAGMGGJEEDO.MHFFALFMPLD != 0)
			{
				MHFFALFMPLD = FAGMGGJEEDO.MHFFALFMPLD;
			}
			CMJJAJEHGFH.Add(FAGMGGJEEDO.CMJJAJEHGFH);
		}
	}

	[DebuggerNonUserCode]
	public EELCEOMCCKL Clone()
	{
		return new EELCEOMCCKL(this);
	}

	[DebuggerNonUserCode]
	public EELCEOMCCKL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IGGMNNILBPO != 0)
		{
			num ^= IGGMNNILBPO.GetHashCode();
		}
		if (FDLONCPJKKI != 0)
		{
			num ^= FDLONCPJKKI.GetHashCode();
		}
		if (CNCLHIDICFE != 0)
		{
			num ^= CNCLHIDICFE.GetHashCode();
		}
		if (HKFDBADMANB != 0)
		{
			num ^= HKFDBADMANB.GetHashCode();
		}
		if (GCJAKECHCHL != 0)
		{
			num ^= GCJAKECHCHL.GetHashCode();
		}
		if (MHFFALFMPLD != 0)
		{
			num ^= MHFFALFMPLD.GetHashCode();
		}
		return num ^ JEHOPHKDJLF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EELCEOMCCKL(EELCEOMCCKL FAGMGGJEEDO)
		: this()
	{
		OGMAJDNJMNA = FAGMGGJEEDO.OGMAJDNJMNA;
		ECKEDHKAGCD = FAGMGGJEEDO.ECKEDHKAGCD;
		DAGIJBCFKBE = FAGMGGJEEDO.DAGIJBCFKBE;
		MJFJINGOGLA = FAGMGGJEEDO.MJFJINGOGLA;
		HDLDEEKDHBK = FAGMGGJEEDO.HDLDEEKDHBK;
		AODODPCENAG = FAGMGGJEEDO.AODODPCENAG;
		CMJJAJEHGFH = FAGMGGJEEDO.CMJJAJEHGFH.Clone();
	}
}
