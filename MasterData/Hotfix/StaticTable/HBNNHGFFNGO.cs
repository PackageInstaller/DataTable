using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBNNHGFFNGO : FNJFJGIKAEC, IMessage<HBNNHGFFNGO>, IMessage, IEquatable<HBNNHGFFNGO>, IDeepCloneable<HBNNHGFFNGO>
{
	private static readonly MessageParser<HBNNHGFFNGO> MMNJJHHIGGP = new MessageParser<HBNNHGFFNGO>(() => new HBNNHGFFNGO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GDLALJFANLL = 2;

	private static readonly FieldCodec<uint> BPJMDGMCMLM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CFLOPGMDMMI = new RepeatedField<uint>();

	public const int ENKEAJJFBOI = 3;

	private string LMEHGECIPPP = "";

	public const int EOHEDGBLBHD = 4;

	private JPKBLHJDOAI EAHJFPAKIOH;

	[DebuggerNonUserCode]
	public static MessageParser<HBNNHGFFNGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildTrendsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> NNEIFGMOGNE => CFLOPGMDMMI;

	[DebuggerNonUserCode]
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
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

	public RepeatedField<uint> BFLJHPPKPFB => NNEIFGMOGNE;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	[DebuggerNonUserCode]
	public HBNNHGFFNGO(HBNNHGFFNGO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CFLOPGMDMMI = FAGMGGJEEDO.CFLOPGMDMMI.Clone();
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBNNHGFFNGO);
	}

	[DebuggerNonUserCode]
	public HBNNHGFFNGO Clone()
	{
		return new HBNNHGFFNGO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= CFLOPGMDMMI.GetHashCode();
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		CFLOPGMDMMI.WriteTo(PIDKCNDGKEF, BPJMDGMCMLM);
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(HBNNHGFFNGO FAGMGGJEEDO)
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
		if (!CFLOPGMDMMI.Equals(FAGMGGJEEDO.CFLOPGMDMMI))
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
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
	public HBNNHGFFNGO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 18u:
				CFLOPGMDMMI.AddEntriesFrom(NJLELAOLJLP, BPJMDGMCMLM);
				break;
			case 26u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += CFLOPGMDMMI.CalculateSize(BPJMDGMCMLM);
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBNNHGFFNGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		CFLOPGMDMMI.Add(FAGMGGJEEDO.CFLOPGMDMMI);
		if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
		{
			LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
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
