using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPEDLMPGEDD : FNJFJGIKAEC, IMessage<IPEDLMPGEDD>, IMessage, IEquatable<IPEDLMPGEDD>, IDeepCloneable<IPEDLMPGEDD>
{
	private static readonly MessageParser<IPEDLMPGEDD> MMNJJHHIGGP = new MessageParser<IPEDLMPGEDD>(() => new IPEDLMPGEDD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int MPAOKNIKBNE = 3;

	private uint KLIPMEOMKAH;

	public const int OKMLHDAHKMB = 4;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int PEDCMCEFEKA = 5;

	private static readonly MapField<uint, uint>.Codec OMFGFIKHGGI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> OBGMNHKJDAF = new MapField<uint, uint>();

	public const int KAPAPMMHINJ = 6;

	private bool PEABPKDOIBH;

	public const int KBGJKCNGGPF = 7;

	private JHCFGJPMEPJ FPIHJNFPHEJ;

	public const int FCNPAPJGCGN = 8;

	private JHCFGJPMEPJ DPBPGLCNLEO;

	[DebuggerNonUserCode]
	public static MessageParser<IPEDLMPGEDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySigninBpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EBBAPBKCNFJ
	{
		get
		{
			return KLIPMEOMKAH;
		}
		set
		{
			KLIPMEOMKAH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	public MapField<uint, uint> IIOPPPJGMBJ => OBGMNHKJDAF;

	[DebuggerNonUserCode]
	public bool IADNFNMCMFF
	{
		get
		{
			return PEABPKDOIBH;
		}
		set
		{
			PEABPKDOIBH = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GBGOOONMEOA
	{
		get
		{
			return FPIHJNFPHEJ;
		}
		set
		{
			FPIHJNFPHEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ AAMNMMJNANN
	{
		get
		{
			return DPBPGLCNLEO;
		}
		set
		{
			DPBPGLCNLEO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint IKBMOKLIMMA => EBBAPBKCNFJ;

	public MapField<uint, uint> MJBEIBBKNIN => CDLGLPAMBLK;

	public MapField<uint, uint> POOOBKONOND => IIOPPPJGMBJ;

	public bool HOPGLKDFBHC => IADNFNMCMFF;

	public JHCFGJPMEPJ MOEKFEKGDAE => GBGOOONMEOA;

	public JHCFGJPMEPJ OFFPECALHAC => AAMNMMJNANN;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (EBBAPBKCNFJ != 0)
		{
			num ^= EBBAPBKCNFJ.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		num ^= IIOPPPJGMBJ.GetHashCode();
		if (IADNFNMCMFF)
		{
			num ^= IADNFNMCMFF.GetHashCode();
		}
		if (FPIHJNFPHEJ != null)
		{
			num ^= GBGOOONMEOA.GetHashCode();
		}
		if (DPBPGLCNLEO != null)
		{
			num ^= AAMNMMJNANN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IPEDLMPGEDD Clone()
	{
		return new IPEDLMPGEDD(this);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EBBAPBKCNFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NGCHFKAFNBN.AddEntriesFrom(NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 42u:
				OBGMNHKJDAF.AddEntriesFrom(NJLELAOLJLP, OMFGFIKHGGI);
				break;
			case 48u:
				IADNFNMCMFF = NJLELAOLJLP.ReadBool();
				break;
			case 58u:
				if (FPIHJNFPHEJ == null)
				{
					FPIHJNFPHEJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(FPIHJNFPHEJ);
				break;
			case 66u:
				if (DPBPGLCNLEO == null)
				{
					DPBPGLCNLEO = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(DPBPGLCNLEO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IPEDLMPGEDD FAGMGGJEEDO)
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
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (EBBAPBKCNFJ != FAGMGGJEEDO.EBBAPBKCNFJ)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!IIOPPPJGMBJ.Equals(FAGMGGJEEDO.IIOPPPJGMBJ))
		{
			return false;
		}
		if (IADNFNMCMFF != FAGMGGJEEDO.IADNFNMCMFF)
		{
			return false;
		}
		if (!object.Equals(GBGOOONMEOA, FAGMGGJEEDO.GBGOOONMEOA))
		{
			return false;
		}
		if (!object.Equals(AAMNMMJNANN, FAGMGGJEEDO.AAMNMMJNANN))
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (EBBAPBKCNFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EBBAPBKCNFJ);
		}
		NGCHFKAFNBN.WriteTo(PIDKCNDGKEF, JEHNMJICHEL);
		OBGMNHKJDAF.WriteTo(PIDKCNDGKEF, OMFGFIKHGGI);
		if (IADNFNMCMFF)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(IADNFNMCMFF);
		}
		if (FPIHJNFPHEJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(GBGOOONMEOA);
		}
		if (DPBPGLCNLEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(AAMNMMJNANN);
		}
	}

	[DebuggerNonUserCode]
	public IPEDLMPGEDD(IPEDLMPGEDD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		KLIPMEOMKAH = FAGMGGJEEDO.KLIPMEOMKAH;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		OBGMNHKJDAF = FAGMGGJEEDO.OBGMNHKJDAF.Clone();
		PEABPKDOIBH = FAGMGGJEEDO.PEABPKDOIBH;
		GBGOOONMEOA = ((FAGMGGJEEDO.FPIHJNFPHEJ != null) ? FAGMGGJEEDO.GBGOOONMEOA.Clone() : null);
		AAMNMMJNANN = ((FAGMGGJEEDO.DPBPGLCNLEO != null) ? FAGMGGJEEDO.AAMNMMJNANN.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (EBBAPBKCNFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBBAPBKCNFJ);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		num += OBGMNHKJDAF.CalculateSize(OMFGFIKHGGI);
		if (IADNFNMCMFF)
		{
			num += 2;
		}
		if (FPIHJNFPHEJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GBGOOONMEOA);
		}
		if (DPBPGLCNLEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AAMNMMJNANN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPEDLMPGEDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.EBBAPBKCNFJ != 0)
		{
			EBBAPBKCNFJ = FAGMGGJEEDO.EBBAPBKCNFJ;
		}
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
		OBGMNHKJDAF.Add(FAGMGGJEEDO.OBGMNHKJDAF);
		if (FAGMGGJEEDO.IADNFNMCMFF)
		{
			IADNFNMCMFF = FAGMGGJEEDO.IADNFNMCMFF;
		}
		if (FAGMGGJEEDO.FPIHJNFPHEJ != null)
		{
			if (FPIHJNFPHEJ == null)
			{
				FPIHJNFPHEJ = new JHCFGJPMEPJ();
			}
			GBGOOONMEOA.MergeFrom(FAGMGGJEEDO.GBGOOONMEOA);
		}
		if (FAGMGGJEEDO.DPBPGLCNLEO != null)
		{
			if (DPBPGLCNLEO == null)
			{
				DPBPGLCNLEO = new JHCFGJPMEPJ();
			}
			AAMNMMJNANN.MergeFrom(FAGMGGJEEDO.AAMNMMJNANN);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IPEDLMPGEDD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPEDLMPGEDD);
	}
}
