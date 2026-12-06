using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GPHNCAAAFNL : FNJFJGIKAEC, IMessage<GPHNCAAAFNL>, IMessage, IEquatable<GPHNCAAAFNL>, IDeepCloneable<GPHNCAAAFNL>
{
	private static readonly MessageParser<GPHNCAAAFNL> MMNJJHHIGGP = new MessageParser<GPHNCAAAFNL>(() => new GPHNCAAAFNL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGJPECHFGAG = 2;

	private JPKBLHJDOAI HDIILBFGJLC;

	public const int EPBMCEAMMPM = 3;

	private static readonly MapField<uint, uint>.Codec MOGCFEDNLIC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> LFBENFKMJMF = new MapField<uint, uint>();

	public const int BEIMHAKHLJH = 4;

	private uint BONNNPGGKKD;

	public const int BCCGLCPFOOH = 5;

	private uint MBKFGBKAMCE;

	public const int ENKEAJJFBOI = 6;

	private JPKBLHJDOAI LMEHGECIPPP;

	[DebuggerNonUserCode]
	public static MessageParser<GPHNCAAAFNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTrainingChaptersReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI FONDJIHJDND
	{
		get
		{
			return HDIILBFGJLC;
		}
		set
		{
			HDIILBFGJLC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CFABEMEOOOI => LFBENFKMJMF;

	[DebuggerNonUserCode]
	public uint NEGLGLNEHLL
	{
		get
		{
			return BONNNPGGKKD;
		}
		set
		{
			BONNNPGGKKD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBNBLLBHFNP
	{
		get
		{
			return MBKFGBKAMCE;
		}
		set
		{
			MBKFGBKAMCE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI IAIJNOLCJLE => FONDJIHJDND;

	public MapField<uint, uint> MJAKNLBDCNN => CFABEMEOOOI;

	public uint EEMDJMFNIJO => NEGLGLNEHLL;

	public uint EHGJCKPLDLJ => CBNBLLBHFNP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	[DebuggerNonUserCode]
	public bool Equals(GPHNCAAAFNL FAGMGGJEEDO)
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
		if (!object.Equals(FONDJIHJDND, FAGMGGJEEDO.FONDJIHJDND))
		{
			return false;
		}
		if (!CFABEMEOOOI.Equals(FAGMGGJEEDO.CFABEMEOOOI))
		{
			return false;
		}
		if (NEGLGLNEHLL != FAGMGGJEEDO.NEGLGLNEHLL)
		{
			return false;
		}
		if (CBNBLLBHFNP != FAGMGGJEEDO.CBNBLLBHFNP)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GPHNCAAAFNL Clone()
	{
		return new GPHNCAAAFNL(this);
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
			case 18u:
				if (HDIILBFGJLC == null)
				{
					HDIILBFGJLC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HDIILBFGJLC);
				break;
			case 26u:
				LFBENFKMJMF.AddEntriesFrom(NJLELAOLJLP, MOGCFEDNLIC);
				break;
			case 32u:
				NEGLGLNEHLL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CBNBLLBHFNP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GPHNCAAAFNL(GPHNCAAAFNL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FONDJIHJDND = ((FAGMGGJEEDO.HDIILBFGJLC != null) ? FAGMGGJEEDO.FONDJIHJDND.Clone() : null);
		LFBENFKMJMF = FAGMGGJEEDO.LFBENFKMJMF.Clone();
		BONNNPGGKKD = FAGMGGJEEDO.BONNNPGGKKD;
		MBKFGBKAMCE = FAGMGGJEEDO.MBKFGBKAMCE;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPHNCAAAFNL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HDIILBFGJLC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FONDJIHJDND);
		}
		LFBENFKMJMF.WriteTo(PIDKCNDGKEF, MOGCFEDNLIC);
		if (NEGLGLNEHLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NEGLGLNEHLL);
		}
		if (CBNBLLBHFNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBNBLLBHFNP);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GPHNCAAAFNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HDIILBFGJLC != null)
		{
			if (HDIILBFGJLC == null)
			{
				HDIILBFGJLC = new JPKBLHJDOAI();
			}
			FONDJIHJDND.MergeFrom(FAGMGGJEEDO.FONDJIHJDND);
		}
		LFBENFKMJMF.Add(FAGMGGJEEDO.LFBENFKMJMF);
		if (FAGMGGJEEDO.NEGLGLNEHLL != 0)
		{
			NEGLGLNEHLL = FAGMGGJEEDO.NEGLGLNEHLL;
		}
		if (FAGMGGJEEDO.CBNBLLBHFNP != 0)
		{
			CBNBLLBHFNP = FAGMGGJEEDO.CBNBLLBHFNP;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
	}

	[DebuggerNonUserCode]
	public GPHNCAAAFNL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HDIILBFGJLC != null)
		{
			num ^= FONDJIHJDND.GetHashCode();
		}
		num ^= CFABEMEOOOI.GetHashCode();
		if (NEGLGLNEHLL != 0)
		{
			num ^= NEGLGLNEHLL.GetHashCode();
		}
		if (CBNBLLBHFNP != 0)
		{
			num ^= CBNBLLBHFNP.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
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
		if (HDIILBFGJLC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FONDJIHJDND);
		}
		num += LFBENFKMJMF.CalculateSize(MOGCFEDNLIC);
		if (NEGLGLNEHLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEGLGLNEHLL);
		}
		if (CBNBLLBHFNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNBLLBHFNP);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		return num;
	}
}
