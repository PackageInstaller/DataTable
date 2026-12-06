using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLNKNFCEFFF : FNJFJGIKAEC, IMessage<BLNKNFCEFFF>, IMessage, IEquatable<BLNKNFCEFFF>, IDeepCloneable<BLNKNFCEFFF>
{
	private static readonly MessageParser<BLNKNFCEFFF> MMNJJHHIGGP = new MessageParser<BLNKNFCEFFF>(() => new BLNKNFCEFFF());

	public const int IKMAALEJAJO = 1;

	private uint FHNHHMKHFDL;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int DIPOMJEAGKB = 3;

	private uint NKDONDIMNPD;

	public const int LKGKHHNLHHD = 4;

	private JPKBLHJDOAI KNHAFFLCEDL;

	public const int ABFCMNEBFBD = 5;

	private static readonly MapField<uint, uint>.Codec NMIMLFFPBAO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> LEBEIGLGKLA = new MapField<uint, uint>();

	public const int BBDJJICJJPA = 6;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 7;

	private uint ILMJGEDPJPN;

	[DebuggerNonUserCode]
	public static MessageParser<BLNKNFCEFFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameTaskReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NCJEBBJBGDG
	{
		get
		{
			return FHNHHMKHFDL;
		}
		set
		{
			FHNHHMKHFDL = value;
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
	public uint BACMBJABKBJ
	{
		get
		{
			return NKDONDIMNPD;
		}
		set
		{
			NKDONDIMNPD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ABCIJJEAHPE
	{
		get
		{
			return KNHAFFLCEDL;
		}
		set
		{
			KNHAFFLCEDL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FKPPNGABKOK => LEBEIGLGKLA;

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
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

	public uint BGDKPFLMGCN => NCJEBBJBGDG;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint AIDMMIOOJHD => BACMBJABKBJ;

	public JPKBLHJDOAI HFPGOMDKNJM => ABCIJJEAHPE;

	public MapField<uint, uint> KONGOGKNNGB => FKPPNGABKOK;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NCJEBBJBGDG != 0)
		{
			num ^= NCJEBBJBGDG.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (BACMBJABKBJ != 0)
		{
			num ^= BACMBJABKBJ.GetHashCode();
		}
		if (KNHAFFLCEDL != null)
		{
			num ^= ABCIJJEAHPE.GetHashCode();
		}
		num ^= FKPPNGABKOK.GetHashCode();
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NCJEBBJBGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCJEBBJBGDG);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (BACMBJABKBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BACMBJABKBJ);
		}
		if (KNHAFFLCEDL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABCIJJEAHPE);
		}
		num += LEBEIGLGKLA.CalculateSize(NMIMLFFPBAO);
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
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
				NCJEBBJBGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BACMBJABKBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (KNHAFFLCEDL == null)
				{
					KNHAFFLCEDL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KNHAFFLCEDL);
				break;
			case 42u:
				LEBEIGLGKLA.AddEntriesFrom(NJLELAOLJLP, NMIMLFFPBAO);
				break;
			case 48u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BLNKNFCEFFF Clone()
	{
		return new BLNKNFCEFFF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BLNKNFCEFFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NCJEBBJBGDG != FAGMGGJEEDO.NCJEBBJBGDG)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (BACMBJABKBJ != FAGMGGJEEDO.BACMBJABKBJ)
		{
			return false;
		}
		if (!object.Equals(ABCIJJEAHPE, FAGMGGJEEDO.ABCIJJEAHPE))
		{
			return false;
		}
		if (!FKPPNGABKOK.Equals(FAGMGGJEEDO.FKPPNGABKOK))
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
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
	public BLNKNFCEFFF()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NCJEBBJBGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NCJEBBJBGDG);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (BACMBJABKBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BACMBJABKBJ);
		}
		if (KNHAFFLCEDL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(ABCIJJEAHPE);
		}
		LEBEIGLGKLA.WriteTo(PIDKCNDGKEF, NMIMLFFPBAO);
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLNKNFCEFFF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NCJEBBJBGDG != 0)
		{
			NCJEBBJBGDG = FAGMGGJEEDO.NCJEBBJBGDG;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.BACMBJABKBJ != 0)
		{
			BACMBJABKBJ = FAGMGGJEEDO.BACMBJABKBJ;
		}
		if (FAGMGGJEEDO.KNHAFFLCEDL != null)
		{
			if (KNHAFFLCEDL == null)
			{
				KNHAFFLCEDL = new JPKBLHJDOAI();
			}
			ABCIJJEAHPE.MergeFrom(FAGMGGJEEDO.ABCIJJEAHPE);
		}
		LEBEIGLGKLA.Add(FAGMGGJEEDO.LEBEIGLGKLA);
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
	}

	[DebuggerNonUserCode]
	public BLNKNFCEFFF(BLNKNFCEFFF FAGMGGJEEDO)
		: this()
	{
		FHNHHMKHFDL = FAGMGGJEEDO.FHNHHMKHFDL;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		NKDONDIMNPD = FAGMGGJEEDO.NKDONDIMNPD;
		ABCIJJEAHPE = ((FAGMGGJEEDO.KNHAFFLCEDL != null) ? FAGMGGJEEDO.ABCIJJEAHPE.Clone() : null);
		LEBEIGLGKLA = FAGMGGJEEDO.LEBEIGLGKLA.Clone();
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLNKNFCEFFF);
	}

	public override long GetID()
	{
		return NCJEBBJBGDG;
	}
}
