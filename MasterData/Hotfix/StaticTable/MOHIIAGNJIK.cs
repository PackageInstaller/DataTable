using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MOHIIAGNJIK : FNJFJGIKAEC, IMessage<MOHIIAGNJIK>, IMessage, IEquatable<MOHIIAGNJIK>, IDeepCloneable<MOHIIAGNJIK>
{
	private static readonly MessageParser<MOHIIAGNJIK> MMNJJHHIGGP = new MessageParser<MOHIIAGNJIK>(() => new MOHIIAGNJIK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BMAMHMJOHBL = 2;

	private uint KEDGLHMJMIG;

	public const int BNHBCMCFBKE = 3;

	private uint NPLKAHPIHMF;

	public const int MPFPFJELJJH = 4;

	private JPKBLHJDOAI BNOOJBHDDJP;

	public const int GBNEOFNMADH = 5;

	private string GJKLLEJFKLH = "";

	public const int BEKCBDIJDDH = 6;

	private JPKBLHJDOAI LMHCMLBPGCF;

	public const int EIAKMJNNJPM = 7;

	private static readonly FieldCodec<uint> MBHHOHPOKAH = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> EBMFMJACMMI = new RepeatedField<uint>();

	public const int GGKFBHKANLA = 8;

	private uint ANIGEPFCIAD;

	[DebuggerNonUserCode]
	public static MessageParser<MOHIIAGNJIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GKKGIDAEMFK
	{
		get
		{
			return KEDGLHMJMIG;
		}
		set
		{
			KEDGLHMJMIG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFJIDLHCHBK
	{
		get
		{
			return NPLKAHPIHMF;
		}
		set
		{
			NPLKAHPIHMF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MLHNADDFDIM
	{
		get
		{
			return BNOOJBHDDJP;
		}
		set
		{
			BNOOJBHDDJP = value;
		}
	}

	[DebuggerNonUserCode]
	public string CENAGJLJABO
	{
		get
		{
			return GJKLLEJFKLH;
		}
		set
		{
			GJKLLEJFKLH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FGBIEOJLMIM
	{
		get
		{
			return LMHCMLBPGCF;
		}
		set
		{
			LMHCMLBPGCF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AKFBPHIKGDJ => EBMFMJACMMI;

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MOCPBJJIDNB => GKKGIDAEMFK;

	public uint OODHMOFIMHO => PFJIDLHCHBK;

	public JPKBLHJDOAI KLBBPLLAAOO => MLHNADDFDIM;

	public string NAIFMGHBAOK => CENAGJLJABO;

	public JPKBLHJDOAI EAOFEBCIPEO => FGBIEOJLMIM;

	public RepeatedField<uint> OHOBGIGFMNL => AKFBPHIKGDJ;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	[DebuggerNonUserCode]
	public bool Equals(MOHIIAGNJIK FAGMGGJEEDO)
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
		if (GKKGIDAEMFK != FAGMGGJEEDO.GKKGIDAEMFK)
		{
			return false;
		}
		if (PFJIDLHCHBK != FAGMGGJEEDO.PFJIDLHCHBK)
		{
			return false;
		}
		if (!object.Equals(MLHNADDFDIM, FAGMGGJEEDO.MLHNADDFDIM))
		{
			return false;
		}
		if (CENAGJLJABO != FAGMGGJEEDO.CENAGJLJABO)
		{
			return false;
		}
		if (!object.Equals(FGBIEOJLMIM, FAGMGGJEEDO.FGBIEOJLMIM))
		{
			return false;
		}
		if (!EBMFMJACMMI.Equals(FAGMGGJEEDO.EBMFMJACMMI))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MOHIIAGNJIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GKKGIDAEMFK != 0)
		{
			GKKGIDAEMFK = FAGMGGJEEDO.GKKGIDAEMFK;
		}
		if (FAGMGGJEEDO.PFJIDLHCHBK != 0)
		{
			PFJIDLHCHBK = FAGMGGJEEDO.PFJIDLHCHBK;
		}
		if (FAGMGGJEEDO.BNOOJBHDDJP != null)
		{
			if (BNOOJBHDDJP == null)
			{
				BNOOJBHDDJP = new JPKBLHJDOAI();
			}
			MLHNADDFDIM.MergeFrom(FAGMGGJEEDO.MLHNADDFDIM);
		}
		if (FAGMGGJEEDO.CENAGJLJABO.Length != 0)
		{
			CENAGJLJABO = FAGMGGJEEDO.CENAGJLJABO;
		}
		if (FAGMGGJEEDO.LMHCMLBPGCF != null)
		{
			if (LMHCMLBPGCF == null)
			{
				LMHCMLBPGCF = new JPKBLHJDOAI();
			}
			FGBIEOJLMIM.MergeFrom(FAGMGGJEEDO.FGBIEOJLMIM);
		}
		EBMFMJACMMI.Add(FAGMGGJEEDO.EBMFMJACMMI);
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GKKGIDAEMFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GKKGIDAEMFK);
		}
		if (PFJIDLHCHBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PFJIDLHCHBK);
		}
		if (BNOOJBHDDJP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MLHNADDFDIM);
		}
		if (CENAGJLJABO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CENAGJLJABO);
		}
		if (LMHCMLBPGCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FGBIEOJLMIM);
		}
		EBMFMJACMMI.WriteTo(PIDKCNDGKEF, MBHHOHPOKAH);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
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
			case 16u:
				GKKGIDAEMFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PFJIDLHCHBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BNOOJBHDDJP == null)
				{
					BNOOJBHDDJP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BNOOJBHDDJP);
				break;
			case 42u:
				CENAGJLJABO = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (LMHCMLBPGCF == null)
				{
					LMHCMLBPGCF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMHCMLBPGCF);
				break;
			case 56u:
			case 58u:
				EBMFMJACMMI.AddEntriesFrom(NJLELAOLJLP, MBHHOHPOKAH);
				break;
			case 64u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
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
		if (GKKGIDAEMFK != 0)
		{
			num ^= GKKGIDAEMFK.GetHashCode();
		}
		if (PFJIDLHCHBK != 0)
		{
			num ^= PFJIDLHCHBK.GetHashCode();
		}
		if (BNOOJBHDDJP != null)
		{
			num ^= MLHNADDFDIM.GetHashCode();
		}
		if (CENAGJLJABO.Length != 0)
		{
			num ^= CENAGJLJABO.GetHashCode();
		}
		if (LMHCMLBPGCF != null)
		{
			num ^= FGBIEOJLMIM.GetHashCode();
		}
		num ^= EBMFMJACMMI.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MOHIIAGNJIK(MOHIIAGNJIK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KEDGLHMJMIG = FAGMGGJEEDO.KEDGLHMJMIG;
		NPLKAHPIHMF = FAGMGGJEEDO.NPLKAHPIHMF;
		MLHNADDFDIM = ((FAGMGGJEEDO.BNOOJBHDDJP != null) ? FAGMGGJEEDO.MLHNADDFDIM.Clone() : null);
		GJKLLEJFKLH = FAGMGGJEEDO.GJKLLEJFKLH;
		FGBIEOJLMIM = ((FAGMGGJEEDO.LMHCMLBPGCF != null) ? FAGMGGJEEDO.FGBIEOJLMIM.Clone() : null);
		EBMFMJACMMI = FAGMGGJEEDO.EBMFMJACMMI.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MOHIIAGNJIK);
	}

	[DebuggerNonUserCode]
	public MOHIIAGNJIK Clone()
	{
		return new MOHIIAGNJIK(this);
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
	public MOHIIAGNJIK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GKKGIDAEMFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKKGIDAEMFK);
		}
		if (PFJIDLHCHBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFJIDLHCHBK);
		}
		if (BNOOJBHDDJP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MLHNADDFDIM);
		}
		if (CENAGJLJABO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CENAGJLJABO);
		}
		if (LMHCMLBPGCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FGBIEOJLMIM);
		}
		num += EBMFMJACMMI.CalculateSize(MBHHOHPOKAH);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		return num;
	}
}
