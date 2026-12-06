using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHEPKEMFDEH : FNJFJGIKAEC, IMessage<JHEPKEMFDEH>, IMessage, IEquatable<JHEPKEMFDEH>, IDeepCloneable<JHEPKEMFDEH>
{
	private static readonly MessageParser<JHEPKEMFDEH> MMNJJHHIGGP = new MessageParser<JHEPKEMFDEH>(() => new JHEPKEMFDEH());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int KIMGIBOPKNH = 2;

	private uint IAFEAACLHCK;

	public const int PGDLIJDNDLH = 3;

	private uint NEBIKDFLBLC;

	public const int PCEOMEMGBFI = 4;

	private static readonly MapField<uint, uint>.Codec NHLJEFLDGFA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> EDBICNOCBMC = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JHEPKEMFDEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKHBJHLEMNL
	{
		get
		{
			return IAFEAACLHCK;
		}
		set
		{
			IAFEAACLHCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LOJILHMOOMC
	{
		get
		{
			return NEBIKDFLBLC;
		}
		set
		{
			NEBIKDFLBLC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DHFGHBJBBDI => EDBICNOCBMC;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint MGKMNPILIHJ => EKHBJHLEMNL;

	public uint ONHBCDADION => LOJILHMOOMC;

	public MapField<uint, uint> LPJGALKPCOI => DHFGHBJBBDI;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHEPKEMFDEH);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EKHBJHLEMNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LOJILHMOOMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				EDBICNOCBMC.AddEntriesFrom(NJLELAOLJLP, NHLJEFLDGFA);
				break;
			}
		}
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public JHEPKEMFDEH Clone()
	{
		return new JHEPKEMFDEH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (EKHBJHLEMNL != 0)
		{
			num ^= EKHBJHLEMNL.GetHashCode();
		}
		if (LOJILHMOOMC != 0)
		{
			num ^= LOJILHMOOMC.GetHashCode();
		}
		return num ^ DHFGHBJBBDI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (EKHBJHLEMNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EKHBJHLEMNL);
		}
		if (LOJILHMOOMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LOJILHMOOMC);
		}
		EDBICNOCBMC.WriteTo(PIDKCNDGKEF, NHLJEFLDGFA);
	}

	[DebuggerNonUserCode]
	public JHEPKEMFDEH(JHEPKEMFDEH FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		IAFEAACLHCK = FAGMGGJEEDO.IAFEAACLHCK;
		NEBIKDFLBLC = FAGMGGJEEDO.NEBIKDFLBLC;
		EDBICNOCBMC = FAGMGGJEEDO.EDBICNOCBMC.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JHEPKEMFDEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (EKHBJHLEMNL != FAGMGGJEEDO.EKHBJHLEMNL)
		{
			return false;
		}
		if (LOJILHMOOMC != FAGMGGJEEDO.LOJILHMOOMC)
		{
			return false;
		}
		if (!DHFGHBJBBDI.Equals(FAGMGGJEEDO.DHFGHBJBBDI))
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
	public JHEPKEMFDEH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (EKHBJHLEMNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKHBJHLEMNL);
		}
		if (LOJILHMOOMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOJILHMOOMC);
		}
		return num + EDBICNOCBMC.CalculateSize(NHLJEFLDGFA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHEPKEMFDEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.EKHBJHLEMNL != 0)
			{
				EKHBJHLEMNL = FAGMGGJEEDO.EKHBJHLEMNL;
			}
			if (FAGMGGJEEDO.LOJILHMOOMC != 0)
			{
				LOJILHMOOMC = FAGMGGJEEDO.LOJILHMOOMC;
			}
			EDBICNOCBMC.Add(FAGMGGJEEDO.EDBICNOCBMC);
		}
	}
}
