using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LMDBDNCIKCM : FNJFJGIKAEC, IMessage<LMDBDNCIKCM>, IMessage, IEquatable<LMDBDNCIKCM>, IDeepCloneable<LMDBDNCIKCM>
{
	private static readonly MessageParser<LMDBDNCIKCM> MMNJJHHIGGP = new MessageParser<LMDBDNCIKCM>(() => new LMDBDNCIKCM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ALDEEKIPABG = 2;

	private int DKIANOJEEND;

	public const int GPLMGMOAJAI = 3;

	private int MNAPKLHFOLO;

	public const int BOKCKHMLJOP = 4;

	private JPKBLHJDOAI HLJGLHCBBEJ;

	[DebuggerNonUserCode]
	public static MessageParser<LMDBDNCIKCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SummaryBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FMDKCDIEPOO
	{
		get
		{
			return DKIANOJEEND;
		}
		set
		{
			DKIANOJEEND = value;
		}
	}

	[DebuggerNonUserCode]
	public int GKOPLGKCDBC
	{
		get
		{
			return MNAPKLHFOLO;
		}
		set
		{
			MNAPKLHFOLO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DPHKCMOODCB
	{
		get
		{
			return HLJGLHCBBEJ;
		}
		set
		{
			HLJGLHCBBEJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int LGLCDJHBCHF => FMDKCDIEPOO;

	public int PJKCOOPBFDN => GKOPLGKCDBC;

	public JPKBLHJDOAI JOKHMAMFOPF => DPHKCMOODCB;

	[DebuggerNonUserCode]
	public void MergeFrom(LMDBDNCIKCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FMDKCDIEPOO != 0)
		{
			FMDKCDIEPOO = FAGMGGJEEDO.FMDKCDIEPOO;
		}
		if (FAGMGGJEEDO.GKOPLGKCDBC != 0)
		{
			GKOPLGKCDBC = FAGMGGJEEDO.GKOPLGKCDBC;
		}
		if (FAGMGGJEEDO.HLJGLHCBBEJ != null)
		{
			if (HLJGLHCBBEJ == null)
			{
				HLJGLHCBBEJ = new JPKBLHJDOAI();
			}
			DPHKCMOODCB.MergeFrom(FAGMGGJEEDO.DPHKCMOODCB);
		}
	}

	[DebuggerNonUserCode]
	public LMDBDNCIKCM Clone()
	{
		return new LMDBDNCIKCM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LMDBDNCIKCM(LMDBDNCIKCM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DKIANOJEEND = FAGMGGJEEDO.DKIANOJEEND;
		MNAPKLHFOLO = FAGMGGJEEDO.MNAPKLHFOLO;
		DPHKCMOODCB = ((FAGMGGJEEDO.HLJGLHCBBEJ != null) ? FAGMGGJEEDO.DPHKCMOODCB.Clone() : null);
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
				FMDKCDIEPOO = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				GKOPLGKCDBC = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				if (HLJGLHCBBEJ == null)
				{
					HLJGLHCBBEJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HLJGLHCBBEJ);
				break;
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
		if (FMDKCDIEPOO != 0)
		{
			num ^= FMDKCDIEPOO.GetHashCode();
		}
		if (GKOPLGKCDBC != 0)
		{
			num ^= GKOPLGKCDBC.GetHashCode();
		}
		if (HLJGLHCBBEJ != null)
		{
			num ^= DPHKCMOODCB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMDBDNCIKCM FAGMGGJEEDO)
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
		if (FMDKCDIEPOO != FAGMGGJEEDO.FMDKCDIEPOO)
		{
			return false;
		}
		if (GKOPLGKCDBC != FAGMGGJEEDO.GKOPLGKCDBC)
		{
			return false;
		}
		if (!object.Equals(DPHKCMOODCB, FAGMGGJEEDO.DPHKCMOODCB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FMDKCDIEPOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FMDKCDIEPOO);
		}
		if (GKOPLGKCDBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GKOPLGKCDBC);
		}
		if (HLJGLHCBBEJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPHKCMOODCB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMDBDNCIKCM);
	}

	[DebuggerNonUserCode]
	public LMDBDNCIKCM()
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
		if (FMDKCDIEPOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FMDKCDIEPOO);
		}
		if (GKOPLGKCDBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(GKOPLGKCDBC);
		}
		if (HLJGLHCBBEJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(DPHKCMOODCB);
		}
	}
}
