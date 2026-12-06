using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NNHOILHIOKG : FNJFJGIKAEC, IMessage<NNHOILHIOKG>, IMessage, IEquatable<NNHOILHIOKG>, IDeepCloneable<NNHOILHIOKG>
{
	private static readonly MessageParser<NNHOILHIOKG> MMNJJHHIGGP = new MessageParser<NNHOILHIOKG>(() => new NNHOILHIOKG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DHJDDEPPLML = 2;

	private JPKBLHJDOAI BJPJCLHFKDJ;

	public const int NLPPIJDEPBF = 3;

	private static readonly FieldCodec<uint> DCIJOABGJKC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DFJEFGKKOOI = new RepeatedField<uint>();

	public const int IGPHANPHAMM = 4;

	private static readonly FieldCodec<uint> NNIGBMPLGLF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HPJAJBPIHCJ = new RepeatedField<uint>();

	public const int EJLOJLKDOAI = 5;

	private static readonly FieldCodec<uint> KGNHGCPNCGF = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CEEEDLEGMGD = new RepeatedField<uint>();

	public const int LPIGOAKCCGK = 6;

	private string GKDGLPLPEGN = "";

	[DebuggerNonUserCode]
	public static MessageParser<NNHOILHIOKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonMissionDescReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI EPFKFCDCBHI
	{
		get
		{
			return BJPJCLHFKDJ;
		}
		set
		{
			BJPJCLHFKDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IGABKBBHMBO => DFJEFGKKOOI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CHKGBGNAEBA => HPJAJBPIHCJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EBHIIMFKHND => CEEEDLEGMGD;

	[DebuggerNonUserCode]
	public string AIFOEPMJJIF
	{
		get
		{
			return GKDGLPLPEGN;
		}
		set
		{
			GKDGLPLPEGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI JCIJEAJNNFF => EPFKFCDCBHI;

	public RepeatedField<uint> ELNBCDLDBCO => IGABKBBHMBO;

	public RepeatedField<uint> EPFHDHOJIJE => CHKGBGNAEBA;

	public RepeatedField<uint> IJDAOONDCAH => EBHIIMFKHND;

	public string BMCEIOJEACF => AIFOEPMJJIF;

	[DebuggerNonUserCode]
	public NNHOILHIOKG()
	{
	}

	[DebuggerNonUserCode]
	public NNHOILHIOKG(NNHOILHIOKG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EPFKFCDCBHI = ((FAGMGGJEEDO.BJPJCLHFKDJ != null) ? FAGMGGJEEDO.EPFKFCDCBHI.Clone() : null);
		DFJEFGKKOOI = FAGMGGJEEDO.DFJEFGKKOOI.Clone();
		HPJAJBPIHCJ = FAGMGGJEEDO.HPJAJBPIHCJ.Clone();
		CEEEDLEGMGD = FAGMGGJEEDO.CEEEDLEGMGD.Clone();
		GKDGLPLPEGN = FAGMGGJEEDO.GKDGLPLPEGN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJPJCLHFKDJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EPFKFCDCBHI);
		}
		num += DFJEFGKKOOI.CalculateSize(DCIJOABGJKC);
		num += HPJAJBPIHCJ.CalculateSize(NNIGBMPLGLF);
		num += CEEEDLEGMGD.CalculateSize(KGNHGCPNCGF);
		if (AIFOEPMJJIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AIFOEPMJJIF);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (BJPJCLHFKDJ == null)
				{
					BJPJCLHFKDJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BJPJCLHFKDJ);
				break;
			case 24u:
			case 26u:
				DFJEFGKKOOI.AddEntriesFrom(NJLELAOLJLP, DCIJOABGJKC);
				break;
			case 32u:
			case 34u:
				HPJAJBPIHCJ.AddEntriesFrom(NJLELAOLJLP, NNIGBMPLGLF);
				break;
			case 40u:
			case 42u:
				CEEEDLEGMGD.AddEntriesFrom(NJLELAOLJLP, KGNHGCPNCGF);
				break;
			case 50u:
				AIFOEPMJJIF = NJLELAOLJLP.ReadString();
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
		if (BJPJCLHFKDJ != null)
		{
			num ^= EPFKFCDCBHI.GetHashCode();
		}
		num ^= DFJEFGKKOOI.GetHashCode();
		num ^= HPJAJBPIHCJ.GetHashCode();
		num ^= CEEEDLEGMGD.GetHashCode();
		if (AIFOEPMJJIF.Length != 0)
		{
			num ^= AIFOEPMJJIF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNHOILHIOKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJPJCLHFKDJ != null)
		{
			if (BJPJCLHFKDJ == null)
			{
				BJPJCLHFKDJ = new JPKBLHJDOAI();
			}
			EPFKFCDCBHI.MergeFrom(FAGMGGJEEDO.EPFKFCDCBHI);
		}
		DFJEFGKKOOI.Add(FAGMGGJEEDO.DFJEFGKKOOI);
		HPJAJBPIHCJ.Add(FAGMGGJEEDO.HPJAJBPIHCJ);
		CEEEDLEGMGD.Add(FAGMGGJEEDO.CEEEDLEGMGD);
		if (FAGMGGJEEDO.AIFOEPMJJIF.Length != 0)
		{
			AIFOEPMJJIF = FAGMGGJEEDO.AIFOEPMJJIF;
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
		if (BJPJCLHFKDJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EPFKFCDCBHI);
		}
		DFJEFGKKOOI.WriteTo(PIDKCNDGKEF, DCIJOABGJKC);
		HPJAJBPIHCJ.WriteTo(PIDKCNDGKEF, NNIGBMPLGLF);
		CEEEDLEGMGD.WriteTo(PIDKCNDGKEF, KGNHGCPNCGF);
		if (AIFOEPMJJIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AIFOEPMJJIF);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NNHOILHIOKG FAGMGGJEEDO)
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
		if (!object.Equals(EPFKFCDCBHI, FAGMGGJEEDO.EPFKFCDCBHI))
		{
			return false;
		}
		if (!DFJEFGKKOOI.Equals(FAGMGGJEEDO.DFJEFGKKOOI))
		{
			return false;
		}
		if (!HPJAJBPIHCJ.Equals(FAGMGGJEEDO.HPJAJBPIHCJ))
		{
			return false;
		}
		if (!CEEEDLEGMGD.Equals(FAGMGGJEEDO.CEEEDLEGMGD))
		{
			return false;
		}
		if (AIFOEPMJJIF != FAGMGGJEEDO.AIFOEPMJJIF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NNHOILHIOKG Clone()
	{
		return new NNHOILHIOKG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NNHOILHIOKG);
	}
}
