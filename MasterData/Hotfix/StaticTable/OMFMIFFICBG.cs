using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMFMIFFICBG : FNJFJGIKAEC, IMessage<OMFMIFFICBG>, IMessage, IEquatable<OMFMIFFICBG>, IDeepCloneable<OMFMIFFICBG>
{
	private static readonly MessageParser<OMFMIFFICBG> MMNJJHHIGGP = new MessageParser<OMFMIFFICBG>(() => new OMFMIFFICBG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int KILBMNAFLDG = 3;

	private static readonly MapField<uint, uint>.Codec JEHLDMHLLED = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> PMJHMCLBOEB = new MapField<uint, uint>();

	public const int DFKNMNIHFFI = 4;

	private uint OGHDGNEHCFO;

	public const int HCLLKDMIALL = 5;

	private static readonly MapField<uint, uint>.Codec BFHOCOLEEIC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> LGFKGBCOFNK = new MapField<uint, uint>();

	public const int HKLGPGBBGEP = 6;

	private uint MJPGMLOANAB;

	public const int PHEAKBMKAII = 7;

	private uint HNNNJHBEOPO;

	[DebuggerNonUserCode]
	public static MessageParser<OMFMIFFICBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> JPIFFCGHOOJ => PMJHMCLBOEB;

	[DebuggerNonUserCode]
	public uint PHKHLMHPKGO
	{
		get
		{
			return OGHDGNEHCFO;
		}
		set
		{
			OGHDGNEHCFO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DCKHJEPAPOG => LGFKGBCOFNK;

	[DebuggerNonUserCode]
	public uint CDKIMPJAELO
	{
		get
		{
			return MJPGMLOANAB;
		}
		set
		{
			MJPGMLOANAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJBKNKILCPL
	{
		get
		{
			return HNNNJHBEOPO;
		}
		set
		{
			HNNNJHBEOPO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public MapField<uint, uint> AKBNDKPFJAK => JPIFFCGHOOJ;

	public uint NBLKFGBEEOP => PHKHLMHPKGO;

	public MapField<uint, uint> BJCLDOAMCNB => DCKHJEPAPOG;

	public uint MNGMKIDOFDP => CDKIMPJAELO;

	public uint DBPAPJMNOAH => AJBKNKILCPL;

	[DebuggerNonUserCode]
	public bool Equals(OMFMIFFICBG FAGMGGJEEDO)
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
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (!JPIFFCGHOOJ.Equals(FAGMGGJEEDO.JPIFFCGHOOJ))
		{
			return false;
		}
		if (PHKHLMHPKGO != FAGMGGJEEDO.PHKHLMHPKGO)
		{
			return false;
		}
		if (!DCKHJEPAPOG.Equals(FAGMGGJEEDO.DCKHJEPAPOG))
		{
			return false;
		}
		if (CDKIMPJAELO != FAGMGGJEEDO.CDKIMPJAELO)
		{
			return false;
		}
		if (AJBKNKILCPL != FAGMGGJEEDO.AJBKNKILCPL)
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
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		PMJHMCLBOEB.WriteTo(PIDKCNDGKEF, JEHLDMHLLED);
		if (PHKHLMHPKGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PHKHLMHPKGO);
		}
		LGFKGBCOFNK.WriteTo(PIDKCNDGKEF, BFHOCOLEEIC);
		if (CDKIMPJAELO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CDKIMPJAELO);
		}
		if (AJBKNKILCPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AJBKNKILCPL);
		}
	}

	[DebuggerNonUserCode]
	public OMFMIFFICBG()
	{
	}

	[DebuggerNonUserCode]
	public OMFMIFFICBG Clone()
	{
		return new OMFMIFFICBG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		num ^= JPIFFCGHOOJ.GetHashCode();
		if (PHKHLMHPKGO != 0)
		{
			num ^= PHKHLMHPKGO.GetHashCode();
		}
		num ^= DCKHJEPAPOG.GetHashCode();
		if (CDKIMPJAELO != 0)
		{
			num ^= CDKIMPJAELO.GetHashCode();
		}
		if (AJBKNKILCPL != 0)
		{
			num ^= AJBKNKILCPL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		num += PMJHMCLBOEB.CalculateSize(JEHLDMHLLED);
		if (PHKHLMHPKGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHKHLMHPKGO);
		}
		num += LGFKGBCOFNK.CalculateSize(BFHOCOLEEIC);
		if (CDKIMPJAELO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDKIMPJAELO);
		}
		if (AJBKNKILCPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJBKNKILCPL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMFMIFFICBG);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public OMFMIFFICBG(OMFMIFFICBG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		PMJHMCLBOEB = FAGMGGJEEDO.PMJHMCLBOEB.Clone();
		OGHDGNEHCFO = FAGMGGJEEDO.OGHDGNEHCFO;
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK.Clone();
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		HNNNJHBEOPO = FAGMGGJEEDO.HNNNJHBEOPO;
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
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				PMJHMCLBOEB.AddEntriesFrom(NJLELAOLJLP, JEHLDMHLLED);
				break;
			case 32u:
				PHKHLMHPKGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				LGFKGBCOFNK.AddEntriesFrom(NJLELAOLJLP, BFHOCOLEEIC);
				break;
			case 48u:
				CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AJBKNKILCPL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMFMIFFICBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
			{
				LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
			}
			PMJHMCLBOEB.Add(FAGMGGJEEDO.PMJHMCLBOEB);
			if (FAGMGGJEEDO.PHKHLMHPKGO != 0)
			{
				PHKHLMHPKGO = FAGMGGJEEDO.PHKHLMHPKGO;
			}
			LGFKGBCOFNK.Add(FAGMGGJEEDO.LGFKGBCOFNK);
			if (FAGMGGJEEDO.CDKIMPJAELO != 0)
			{
				CDKIMPJAELO = FAGMGGJEEDO.CDKIMPJAELO;
			}
			if (FAGMGGJEEDO.AJBKNKILCPL != 0)
			{
				AJBKNKILCPL = FAGMGGJEEDO.AJBKNKILCPL;
			}
		}
	}
}
