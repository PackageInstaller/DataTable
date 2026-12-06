using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMFDHNJIIKM : FNJFJGIKAEC, IMessage<HMFDHNJIIKM>, IMessage, IEquatable<HMFDHNJIIKM>, IDeepCloneable<HMFDHNJIIKM>
{
	private static readonly MessageParser<HMFDHNJIIKM> MMNJJHHIGGP = new MessageParser<HMFDHNJIIKM>(() => new HMFDHNJIIKM());

	public const int KNPLGCJIAMO = 1;

	private uint FNBDIEJNGMI;

	public const int EKIKEFIKCAJ = 2;

	private static readonly FieldCodec<double> HHNCGFKLBBF = FieldCodec.ForDouble(18u);

	private readonly RepeatedField<double> GAFCECJMPLB = new RepeatedField<double>();

	public const int BGKOLIOFAJK = 3;

	private static readonly FieldCodec<double> MFKDFKPNECJ = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> LFNJFGIMFHM = new RepeatedField<double>();

	public const int OJDLDEEFHIE = 4;

	private double PPKBLKPBJNB;

	[DebuggerNonUserCode]
	public static MessageParser<HMFDHNJIIKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCommandcenterCameraReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> NHOIFJNFBBJ => GAFCECJMPLB;

	[DebuggerNonUserCode]
	public RepeatedField<double> MBBACMGANGM => LFNJFGIMFHM;

	[DebuggerNonUserCode]
	public double DAMPHEOKIEN
	{
		get
		{
			return PPKBLKPBJNB;
		}
		set
		{
			PPKBLKPBJNB = value;
		}
	}

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public RepeatedField<double> CIFGCLAPDHI => NHOIFJNFBBJ;

	public RepeatedField<double> LLKOLAIIBDB => MBBACMGANGM;

	public double LNCKHOIOCCK => DAMPHEOKIEN;

	[DebuggerNonUserCode]
	public HMFDHNJIIKM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		num += GAFCECJMPLB.CalculateSize(HHNCGFKLBBF);
		num += LFNJFGIMFHM.CalculateSize(MFKDFKPNECJ);
		if (DAMPHEOKIEN != 0.0)
		{
			num += 9;
		}
		return num;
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 17u:
			case 18u:
				GAFCECJMPLB.AddEntriesFrom(NJLELAOLJLP, HHNCGFKLBBF);
				break;
			case 25u:
			case 26u:
				LFNJFGIMFHM.AddEntriesFrom(NJLELAOLJLP, MFKDFKPNECJ);
				break;
			case 33u:
				DAMPHEOKIEN = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		GAFCECJMPLB.WriteTo(PIDKCNDGKEF, HHNCGFKLBBF);
		LFNJFGIMFHM.WriteTo(PIDKCNDGKEF, MFKDFKPNECJ);
		if (DAMPHEOKIEN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(DAMPHEOKIEN);
		}
	}

	public override long GetID()
	{
		return IDCDOBMGOKG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		num ^= GAFCECJMPLB.GetHashCode();
		num ^= LFNJFGIMFHM.GetHashCode();
		if (DAMPHEOKIEN != 0.0)
		{
			num ^= DAMPHEOKIEN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HMFDHNJIIKM(HMFDHNJIIKM FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB.Clone();
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM.Clone();
		PPKBLKPBJNB = FAGMGGJEEDO.PPKBLKPBJNB;
	}

	[DebuggerNonUserCode]
	public HMFDHNJIIKM Clone()
	{
		return new HMFDHNJIIKM(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMFDHNJIIKM);
	}

	[DebuggerNonUserCode]
	public bool Equals(HMFDHNJIIKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (!GAFCECJMPLB.Equals(FAGMGGJEEDO.GAFCECJMPLB))
		{
			return false;
		}
		if (!LFNJFGIMFHM.Equals(FAGMGGJEEDO.LFNJFGIMFHM))
		{
			return false;
		}
		if (DAMPHEOKIEN != FAGMGGJEEDO.DAMPHEOKIEN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMFDHNJIIKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			GAFCECJMPLB.Add(FAGMGGJEEDO.GAFCECJMPLB);
			LFNJFGIMFHM.Add(FAGMGGJEEDO.LFNJFGIMFHM);
			if (FAGMGGJEEDO.DAMPHEOKIEN != 0.0)
			{
				DAMPHEOKIEN = FAGMGGJEEDO.DAMPHEOKIEN;
			}
		}
	}
}
