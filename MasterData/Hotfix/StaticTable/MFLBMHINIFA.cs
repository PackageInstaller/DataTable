using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFLBMHINIFA : FNJFJGIKAEC, IMessage<MFLBMHINIFA>, IMessage, IEquatable<MFLBMHINIFA>, IDeepCloneable<MFLBMHINIFA>
{
	private static readonly MessageParser<MFLBMHINIFA> MMNJJHHIGGP = new MessageParser<MFLBMHINIFA>(() => new MFLBMHINIFA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OMECNDNCMKH = 2;

	private uint OBGKAFIDPIH;

	public const int FFJICOELCMI = 3;

	private uint GDNNKIADOEE;

	public const int CHOOMINDBNE = 4;

	private uint BIFFDOMCEDD;

	public const int EKIKEFIKCAJ = 5;

	private static readonly FieldCodec<double> HHNCGFKLBBF = FieldCodec.ForDouble(42u);

	private readonly RepeatedField<double> GAFCECJMPLB = new RepeatedField<double>();

	public const int BGKOLIOFAJK = 6;

	private double LFNJFGIMFHM;

	[DebuggerNonUserCode]
	public static MessageParser<MFLBMHINIFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitPileReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AKKJJBIMBAF
	{
		get
		{
			return OBGKAFIDPIH;
		}
		set
		{
			OBGKAFIDPIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCKPDPHDGPE
	{
		get
		{
			return GDNNKIADOEE;
		}
		set
		{
			GDNNKIADOEE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MJKGBIBNEHC
	{
		get
		{
			return BIFFDOMCEDD;
		}
		set
		{
			BIFFDOMCEDD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> NHOIFJNFBBJ => GAFCECJMPLB;

	[DebuggerNonUserCode]
	public double MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DBBILEEFMPI => AKKJJBIMBAF;

	public uint EMFLAKIJLKP => MCKPDPHDGPE;

	public uint NMMILDIJDLE => MJKGBIBNEHC;

	public RepeatedField<double> CIFGCLAPDHI => NHOIFJNFBBJ;

	public double LLKOLAIIBDB => MBBACMGANGM;

	[DebuggerNonUserCode]
	public MFLBMHINIFA(MFLBMHINIFA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OBGKAFIDPIH = FAGMGGJEEDO.OBGKAFIDPIH;
		GDNNKIADOEE = FAGMGGJEEDO.GDNNKIADOEE;
		BIFFDOMCEDD = FAGMGGJEEDO.BIFFDOMCEDD;
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB.Clone();
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
	}

	[DebuggerNonUserCode]
	public MFLBMHINIFA()
	{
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
				AKKJJBIMBAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MCKPDPHDGPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MJKGBIBNEHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 41u:
			case 42u:
				GAFCECJMPLB.AddEntriesFrom(NJLELAOLJLP, HHNCGFKLBBF);
				break;
			case 49u:
				MBBACMGANGM = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFLBMHINIFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AKKJJBIMBAF != 0)
			{
				AKKJJBIMBAF = FAGMGGJEEDO.AKKJJBIMBAF;
			}
			if (FAGMGGJEEDO.MCKPDPHDGPE != 0)
			{
				MCKPDPHDGPE = FAGMGGJEEDO.MCKPDPHDGPE;
			}
			if (FAGMGGJEEDO.MJKGBIBNEHC != 0)
			{
				MJKGBIBNEHC = FAGMGGJEEDO.MJKGBIBNEHC;
			}
			GAFCECJMPLB.Add(FAGMGGJEEDO.GAFCECJMPLB);
			if (FAGMGGJEEDO.MBBACMGANGM != 0.0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AKKJJBIMBAF != 0)
		{
			num ^= AKKJJBIMBAF.GetHashCode();
		}
		if (MCKPDPHDGPE != 0)
		{
			num ^= MCKPDPHDGPE.GetHashCode();
		}
		if (MJKGBIBNEHC != 0)
		{
			num ^= MJKGBIBNEHC.GetHashCode();
		}
		num ^= GAFCECJMPLB.GetHashCode();
		if (MBBACMGANGM != 0.0)
		{
			num ^= MBBACMGANGM.GetHashCode();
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
		if (AKKJJBIMBAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKKJJBIMBAF);
		}
		if (MCKPDPHDGPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCKPDPHDGPE);
		}
		if (MJKGBIBNEHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJKGBIBNEHC);
		}
		num += GAFCECJMPLB.CalculateSize(HHNCGFKLBBF);
		if (MBBACMGANGM != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFLBMHINIFA);
	}

	[DebuggerNonUserCode]
	public bool Equals(MFLBMHINIFA FAGMGGJEEDO)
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
		if (AKKJJBIMBAF != FAGMGGJEEDO.AKKJJBIMBAF)
		{
			return false;
		}
		if (MCKPDPHDGPE != FAGMGGJEEDO.MCKPDPHDGPE)
		{
			return false;
		}
		if (MJKGBIBNEHC != FAGMGGJEEDO.MJKGBIBNEHC)
		{
			return false;
		}
		if (!GAFCECJMPLB.Equals(FAGMGGJEEDO.GAFCECJMPLB))
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AKKJJBIMBAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AKKJJBIMBAF);
		}
		if (MCKPDPHDGPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCKPDPHDGPE);
		}
		if (MJKGBIBNEHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MJKGBIBNEHC);
		}
		GAFCECJMPLB.WriteTo(PIDKCNDGKEF, HHNCGFKLBBF);
		if (MBBACMGANGM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(MBBACMGANGM);
		}
	}

	[DebuggerNonUserCode]
	public MFLBMHINIFA Clone()
	{
		return new MFLBMHINIFA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
