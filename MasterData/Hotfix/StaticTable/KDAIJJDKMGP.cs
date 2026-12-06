using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDAIJJDKMGP : FNJFJGIKAEC, IMessage<KDAIJJDKMGP>, IMessage, IEquatable<KDAIJJDKMGP>, IDeepCloneable<KDAIJJDKMGP>
{
	private static readonly MessageParser<KDAIJJDKMGP> MMNJJHHIGGP = new MessageParser<KDAIJJDKMGP>(() => new KDAIJJDKMGP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int POPBNGHFJEA = 3;

	private uint LCDGECCFEAC;

	public const int EKHPHEFNLIL = 4;

	private static readonly FieldCodec<uint> AAKIEPCDPPG = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> MEAMNCPHPBE = new RepeatedField<uint>();

	public const int AJFCHHFPGDI = 5;

	private long DFEEDFJNKBI;

	public const int EOHEDGBLBHD = 6;

	private JPKBLHJDOAI EAHJFPAKIOH;

	[DebuggerNonUserCode]
	public static MessageParser<KDAIJJDKMGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityHintReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OGBLPOGMMJM
	{
		get
		{
			return LCDGECCFEAC;
		}
		set
		{
			LCDGECCFEAC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PEBPMDBFIEK => MEAMNCPHPBE;

	[DebuggerNonUserCode]
	public long NAFCCLINFFN
	{
		get
		{
			return DFEEDFJNKBI;
		}
		set
		{
			DFEEDFJNKBI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint MLMEHAOFLAP => OGBLPOGMMJM;

	public RepeatedField<uint> FEDOOBAEPIJ => PEBPMDBFIEK;

	public long GMNPCIKKFFC => NAFCCLINFFN;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	[DebuggerNonUserCode]
	public KDAIJJDKMGP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDAIJJDKMGP);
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
		if (OGBLPOGMMJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGBLPOGMMJM);
		}
		num += MEAMNCPHPBE.CalculateSize(AAKIEPCDPPG);
		if (NAFCCLINFFN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NAFCCLINFFN);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OGBLPOGMMJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				MEAMNCPHPBE.AddEntriesFrom(NJLELAOLJLP, AAKIEPCDPPG);
				break;
			case 40u:
				NAFCCLINFFN = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			}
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
		if (OGBLPOGMMJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OGBLPOGMMJM);
		}
		MEAMNCPHPBE.WriteTo(PIDKCNDGKEF, AAKIEPCDPPG);
		if (NAFCCLINFFN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(NAFCCLINFFN);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KDAIJJDKMGP FAGMGGJEEDO)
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
		if (OGBLPOGMMJM != FAGMGGJEEDO.OGBLPOGMMJM)
		{
			return false;
		}
		if (!MEAMNCPHPBE.Equals(FAGMGGJEEDO.MEAMNCPHPBE))
		{
			return false;
		}
		if (NAFCCLINFFN != FAGMGGJEEDO.NAFCCLINFFN)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KDAIJJDKMGP Clone()
	{
		return new KDAIJJDKMGP(this);
	}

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
		if (OGBLPOGMMJM != 0)
		{
			num ^= OGBLPOGMMJM.GetHashCode();
		}
		num ^= MEAMNCPHPBE.GetHashCode();
		if (NAFCCLINFFN != 0L)
		{
			num ^= NAFCCLINFFN.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDAIJJDKMGP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.OGBLPOGMMJM != 0)
		{
			OGBLPOGMMJM = FAGMGGJEEDO.OGBLPOGMMJM;
		}
		MEAMNCPHPBE.Add(FAGMGGJEEDO.MEAMNCPHPBE);
		if (FAGMGGJEEDO.NAFCCLINFFN != 0L)
		{
			NAFCCLINFFN = FAGMGGJEEDO.NAFCCLINFFN;
		}
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
	}

	[DebuggerNonUserCode]
	public KDAIJJDKMGP(KDAIJJDKMGP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		LCDGECCFEAC = FAGMGGJEEDO.LCDGECCFEAC;
		MEAMNCPHPBE = FAGMGGJEEDO.MEAMNCPHPBE.Clone();
		DFEEDFJNKBI = FAGMGGJEEDO.DFEEDFJNKBI;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
	}
}
