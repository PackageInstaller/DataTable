using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FAEHAADGHNP : FNJFJGIKAEC, IMessage<FAEHAADGHNP>, IMessage, IEquatable<FAEHAADGHNP>, IDeepCloneable<FAEHAADGHNP>
{
	private static readonly MessageParser<FAEHAADGHNP> MMNJJHHIGGP = new MessageParser<FAEHAADGHNP>(() => new FAEHAADGHNP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGJPECHFGAG = 2;

	private JPKBLHJDOAI HDIILBFGJLC;

	public const int GPCINOPCIOK = 3;

	private static readonly FieldCodec<uint> LEBJLEBEJDP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KIPIGMDDDOA = new RepeatedField<uint>();

	public const int BEIMHAKHLJH = 4;

	private uint BONNNPGGKKD;

	public const int COGNANIGNDB = 5;

	private JPKBLHJDOAI EJDJIPNHJEG;

	public const int EPBMCEAMMPM = 6;

	private static readonly FieldCodec<uint> FAMPBCLDOKF = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LFBENFKMJMF = new RepeatedField<uint>();

	public const int DJMAEEIOAGO = 7;

	private static readonly FieldCodec<uint> EFGCFPLCPGH = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> PHFMDAAPBKK = new RepeatedField<uint>();

	public const int BCCGLCPFOOH = 8;

	private uint MBKFGBKAMCE;

	[DebuggerNonUserCode]
	public static MessageParser<FAEHAADGHNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatTutorialSectionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> KEINCHJENIH => KIPIGMDDDOA;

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
	public JPKBLHJDOAI HCHBJPNFOKN
	{
		get
		{
			return EJDJIPNHJEG;
		}
		set
		{
			EJDJIPNHJEG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CFABEMEOOOI => LFBENFKMJMF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FPGIKKIDACH => PHFMDAAPBKK;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI IAIJNOLCJLE => FONDJIHJDND;

	public RepeatedField<uint> LEOHHLCKNGG => KEINCHJENIH;

	public uint EEMDJMFNIJO => NEGLGLNEHLL;

	public JPKBLHJDOAI IAAOCHAOIDE => HCHBJPNFOKN;

	public RepeatedField<uint> MJAKNLBDCNN => CFABEMEOOOI;

	public RepeatedField<uint> MGPHKNMPCNJ => FPGIKKIDACH;

	public uint EHGJCKPLDLJ => CBNBLLBHFNP;

	[DebuggerNonUserCode]
	public void MergeFrom(FAEHAADGHNP FAGMGGJEEDO)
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
		KIPIGMDDDOA.Add(FAGMGGJEEDO.KIPIGMDDDOA);
		if (FAGMGGJEEDO.NEGLGLNEHLL != 0)
		{
			NEGLGLNEHLL = FAGMGGJEEDO.NEGLGLNEHLL;
		}
		if (FAGMGGJEEDO.EJDJIPNHJEG != null)
		{
			if (EJDJIPNHJEG == null)
			{
				EJDJIPNHJEG = new JPKBLHJDOAI();
			}
			HCHBJPNFOKN.MergeFrom(FAGMGGJEEDO.HCHBJPNFOKN);
		}
		LFBENFKMJMF.Add(FAGMGGJEEDO.LFBENFKMJMF);
		PHFMDAAPBKK.Add(FAGMGGJEEDO.PHFMDAAPBKK);
		if (FAGMGGJEEDO.CBNBLLBHFNP != 0)
		{
			CBNBLLBHFNP = FAGMGGJEEDO.CBNBLLBHFNP;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FAEHAADGHNP FAGMGGJEEDO)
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
		if (!KIPIGMDDDOA.Equals(FAGMGGJEEDO.KIPIGMDDDOA))
		{
			return false;
		}
		if (NEGLGLNEHLL != FAGMGGJEEDO.NEGLGLNEHLL)
		{
			return false;
		}
		if (!object.Equals(HCHBJPNFOKN, FAGMGGJEEDO.HCHBJPNFOKN))
		{
			return false;
		}
		if (!LFBENFKMJMF.Equals(FAGMGGJEEDO.LFBENFKMJMF))
		{
			return false;
		}
		if (!PHFMDAAPBKK.Equals(FAGMGGJEEDO.PHFMDAAPBKK))
		{
			return false;
		}
		if (CBNBLLBHFNP != FAGMGGJEEDO.CBNBLLBHFNP)
		{
			return false;
		}
		return true;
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
		num ^= KIPIGMDDDOA.GetHashCode();
		if (NEGLGLNEHLL != 0)
		{
			num ^= NEGLGLNEHLL.GetHashCode();
		}
		if (EJDJIPNHJEG != null)
		{
			num ^= HCHBJPNFOKN.GetHashCode();
		}
		num ^= LFBENFKMJMF.GetHashCode();
		num ^= PHFMDAAPBKK.GetHashCode();
		if (CBNBLLBHFNP != 0)
		{
			num ^= CBNBLLBHFNP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FAEHAADGHNP(FAEHAADGHNP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FONDJIHJDND = ((FAGMGGJEEDO.HDIILBFGJLC != null) ? FAGMGGJEEDO.FONDJIHJDND.Clone() : null);
		KIPIGMDDDOA = FAGMGGJEEDO.KIPIGMDDDOA.Clone();
		BONNNPGGKKD = FAGMGGJEEDO.BONNNPGGKKD;
		HCHBJPNFOKN = ((FAGMGGJEEDO.EJDJIPNHJEG != null) ? FAGMGGJEEDO.HCHBJPNFOKN.Clone() : null);
		LFBENFKMJMF = FAGMGGJEEDO.LFBENFKMJMF.Clone();
		PHFMDAAPBKK = FAGMGGJEEDO.PHFMDAAPBKK.Clone();
		MBKFGBKAMCE = FAGMGGJEEDO.MBKFGBKAMCE;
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
		if (HDIILBFGJLC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FONDJIHJDND);
		}
		KIPIGMDDDOA.WriteTo(PIDKCNDGKEF, LEBJLEBEJDP);
		if (NEGLGLNEHLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NEGLGLNEHLL);
		}
		if (EJDJIPNHJEG != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HCHBJPNFOKN);
		}
		LFBENFKMJMF.WriteTo(PIDKCNDGKEF, FAMPBCLDOKF);
		PHFMDAAPBKK.WriteTo(PIDKCNDGKEF, EFGCFPLCPGH);
		if (CBNBLLBHFNP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CBNBLLBHFNP);
		}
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
			case 24u:
			case 26u:
				KIPIGMDDDOA.AddEntriesFrom(NJLELAOLJLP, LEBJLEBEJDP);
				break;
			case 32u:
				NEGLGLNEHLL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (EJDJIPNHJEG == null)
				{
					EJDJIPNHJEG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EJDJIPNHJEG);
				break;
			case 48u:
			case 50u:
				LFBENFKMJMF.AddEntriesFrom(NJLELAOLJLP, FAMPBCLDOKF);
				break;
			case 56u:
			case 58u:
				PHFMDAAPBKK.AddEntriesFrom(NJLELAOLJLP, EFGCFPLCPGH);
				break;
			case 64u:
				CBNBLLBHFNP = NJLELAOLJLP.ReadUInt32();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAEHAADGHNP);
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
		num += KIPIGMDDDOA.CalculateSize(LEBJLEBEJDP);
		if (NEGLGLNEHLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEGLGLNEHLL);
		}
		if (EJDJIPNHJEG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HCHBJPNFOKN);
		}
		num += LFBENFKMJMF.CalculateSize(FAMPBCLDOKF);
		num += PHFMDAAPBKK.CalculateSize(EFGCFPLCPGH);
		if (CBNBLLBHFNP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNBLLBHFNP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FAEHAADGHNP Clone()
	{
		return new FAEHAADGHNP(this);
	}

	[DebuggerNonUserCode]
	public FAEHAADGHNP()
	{
	}
}
