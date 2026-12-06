using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PPJAGEJCPIF : FNJFJGIKAEC, IMessage<PPJAGEJCPIF>, IMessage, IEquatable<PPJAGEJCPIF>, IDeepCloneable<PPJAGEJCPIF>
{
	private static readonly MessageParser<PPJAGEJCPIF> MMNJJHHIGGP = new MessageParser<PPJAGEJCPIF>(() => new PPJAGEJCPIF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HNJFGBJLDCO = 2;

	private static readonly FieldCodec<uint> GIFDFKAHMNC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NPDLPHKEBBE = new RepeatedField<uint>();

	public const int MKMKBMDJKKP = 3;

	private uint IKJIFBABEII;

	public const int PHPCEEHHABB = 4;

	private uint KHFEKJECMBM;

	public const int CKJEBPODJJN = 5;

	private uint JJHMJACJCKA;

	public const int EOHEDGBLBHD = 6;

	private JPKBLHJDOAI EAHJFPAKIOH;

	[DebuggerNonUserCode]
	public static MessageParser<PPJAGEJCPIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerSpGunReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> IDHGHNBOIFI => NPDLPHKEBBE;

	[DebuggerNonUserCode]
	public uint OMNHFFMDFHJ
	{
		get
		{
			return IKJIFBABEII;
		}
		set
		{
			IKJIFBABEII = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KPMGJMHBCMF
	{
		get
		{
			return KHFEKJECMBM;
		}
		set
		{
			KHFEKJECMBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCLGOOBPDPJ
	{
		get
		{
			return JJHMJACJCKA;
		}
		set
		{
			JJHMJACJCKA = value;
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

	public RepeatedField<uint> OPCODGCHFKO => IDHGHNBOIFI;

	public uint BDEDEGOKOHJ => OMNHFFMDFHJ;

	public uint NMPGFCJKAOC => KPMGJMHBCMF;

	public uint GHINBJLHILN => GCLGOOBPDPJ;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PPJAGEJCPIF(PPJAGEJCPIF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NPDLPHKEBBE = FAGMGGJEEDO.NPDLPHKEBBE.Clone();
		IKJIFBABEII = FAGMGGJEEDO.IKJIFBABEII;
		KHFEKJECMBM = FAGMGGJEEDO.KHFEKJECMBM;
		JJHMJACJCKA = FAGMGGJEEDO.JJHMJACJCKA;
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
		num ^= NPDLPHKEBBE.GetHashCode();
		if (OMNHFFMDFHJ != 0)
		{
			num ^= OMNHFFMDFHJ.GetHashCode();
		}
		if (KPMGJMHBCMF != 0)
		{
			num ^= KPMGJMHBCMF.GetHashCode();
		}
		if (GCLGOOBPDPJ != 0)
		{
			num ^= GCLGOOBPDPJ.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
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
			case 18u:
				NPDLPHKEBBE.AddEntriesFrom(NJLELAOLJLP, GIFDFKAHMNC);
				break;
			case 24u:
				OMNHFFMDFHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KPMGJMHBCMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GCLGOOBPDPJ = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	public PPJAGEJCPIF Clone()
	{
		return new PPJAGEJCPIF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		NPDLPHKEBBE.WriteTo(PIDKCNDGKEF, GIFDFKAHMNC);
		if (OMNHFFMDFHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMNHFFMDFHJ);
		}
		if (KPMGJMHBCMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KPMGJMHBCMF);
		}
		if (GCLGOOBPDPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GCLGOOBPDPJ);
		}
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPJAGEJCPIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		NPDLPHKEBBE.Add(FAGMGGJEEDO.NPDLPHKEBBE);
		if (FAGMGGJEEDO.OMNHFFMDFHJ != 0)
		{
			OMNHFFMDFHJ = FAGMGGJEEDO.OMNHFFMDFHJ;
		}
		if (FAGMGGJEEDO.KPMGJMHBCMF != 0)
		{
			KPMGJMHBCMF = FAGMGGJEEDO.KPMGJMHBCMF;
		}
		if (FAGMGGJEEDO.GCLGOOBPDPJ != 0)
		{
			GCLGOOBPDPJ = FAGMGGJEEDO.GCLGOOBPDPJ;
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
		num += NPDLPHKEBBE.CalculateSize(GIFDFKAHMNC);
		if (OMNHFFMDFHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMNHFFMDFHJ);
		}
		if (KPMGJMHBCMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPMGJMHBCMF);
		}
		if (GCLGOOBPDPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCLGOOBPDPJ);
		}
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPJAGEJCPIF);
	}

	[DebuggerNonUserCode]
	public PPJAGEJCPIF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PPJAGEJCPIF FAGMGGJEEDO)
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
		if (!NPDLPHKEBBE.Equals(FAGMGGJEEDO.NPDLPHKEBBE))
		{
			return false;
		}
		if (OMNHFFMDFHJ != FAGMGGJEEDO.OMNHFFMDFHJ)
		{
			return false;
		}
		if (KPMGJMHBCMF != FAGMGGJEEDO.KPMGJMHBCMF)
		{
			return false;
		}
		if (GCLGOOBPDPJ != FAGMGGJEEDO.GCLGOOBPDPJ)
		{
			return false;
		}
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		return true;
	}
}
