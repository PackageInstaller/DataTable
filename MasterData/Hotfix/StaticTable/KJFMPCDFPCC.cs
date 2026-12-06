using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KJFMPCDFPCC : FNJFJGIKAEC, IMessage<KJFMPCDFPCC>, IMessage, IEquatable<KJFMPCDFPCC>, IDeepCloneable<KJFMPCDFPCC>
{
	private static readonly MessageParser<KJFMPCDFPCC> MMNJJHHIGGP = new MessageParser<KJFMPCDFPCC>(() => new KJFMPCDFPCC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JPOFJABLOBG = 2;

	private uint IONCKIEELOJ;

	public const int HAKCKCHLDBN = 3;

	private uint LGEDGGKOJGB;

	public const int AIHPEJNHOGK = 4;

	private uint CKJKOJAEIHB;

	public const int EOHEDGBLBHD = 5;

	private JPKBLHJDOAI EAHJFPAKIOH;

	[DebuggerNonUserCode]
	public static MessageParser<KJFMPCDFPCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsItemCheckReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DBJFJKONELH
	{
		get
		{
			return IONCKIEELOJ;
		}
		set
		{
			IONCKIEELOJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ANMNMAIBHPE
	{
		get
		{
			return LGEDGGKOJGB;
		}
		set
		{
			LGEDGGKOJGB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FHLAKKLAHNB
	{
		get
		{
			return CKJKOJAEIHB;
		}
		set
		{
			CKJKOJAEIHB = value;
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

	public uint AIBPIBLBJCO => DBJFJKONELH;

	public uint BCJEDBBAJND => ANMNMAIBHPE;

	public uint ACLPHDJLBDE => FHLAKKLAHNB;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	[DebuggerNonUserCode]
	public bool Equals(KJFMPCDFPCC FAGMGGJEEDO)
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
		if (DBJFJKONELH != FAGMGGJEEDO.DBJFJKONELH)
		{
			return false;
		}
		if (ANMNMAIBHPE != FAGMGGJEEDO.ANMNMAIBHPE)
		{
			return false;
		}
		if (FHLAKKLAHNB != FAGMGGJEEDO.FHLAKKLAHNB)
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
	public KJFMPCDFPCC Clone()
	{
		return new KJFMPCDFPCC(this);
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DBJFJKONELH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBJFJKONELH);
		}
		if (ANMNMAIBHPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANMNMAIBHPE);
		}
		if (FHLAKKLAHNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHLAKKLAHNB);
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
				DBJFJKONELH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ANMNMAIBHPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHLAKKLAHNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJFMPCDFPCC);
	}

	[DebuggerNonUserCode]
	public KJFMPCDFPCC(KJFMPCDFPCC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IONCKIEELOJ = FAGMGGJEEDO.IONCKIEELOJ;
		LGEDGGKOJGB = FAGMGGJEEDO.LGEDGGKOJGB;
		CKJKOJAEIHB = FAGMGGJEEDO.CKJKOJAEIHB;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DBJFJKONELH != 0)
		{
			num ^= DBJFJKONELH.GetHashCode();
		}
		if (ANMNMAIBHPE != 0)
		{
			num ^= ANMNMAIBHPE.GetHashCode();
		}
		if (FHLAKKLAHNB != 0)
		{
			num ^= FHLAKKLAHNB.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KJFMPCDFPCC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DBJFJKONELH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DBJFJKONELH);
		}
		if (ANMNMAIBHPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ANMNMAIBHPE);
		}
		if (FHLAKKLAHNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHLAKKLAHNB);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KJFMPCDFPCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DBJFJKONELH != 0)
		{
			DBJFJKONELH = FAGMGGJEEDO.DBJFJKONELH;
		}
		if (FAGMGGJEEDO.ANMNMAIBHPE != 0)
		{
			ANMNMAIBHPE = FAGMGGJEEDO.ANMNMAIBHPE;
		}
		if (FAGMGGJEEDO.FHLAKKLAHNB != 0)
		{
			FHLAKKLAHNB = FAGMGGJEEDO.FHLAKKLAHNB;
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
}
