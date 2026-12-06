using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBIFCDCECIO : FNJFJGIKAEC, IMessage<HBIFCDCECIO>, IMessage, IEquatable<HBIFCDCECIO>, IDeepCloneable<HBIFCDCECIO>
{
	private static readonly MessageParser<HBIFCDCECIO> MMNJJHHIGGP = new MessageParser<HBIFCDCECIO>(() => new HBIFCDCECIO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFJJDDOEBAP = 2;

	private uint HJPHIGGLCOB;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int DHOBHHHMEHA = 4;

	private uint GILFCOIDFON;

	public const int ONAFOLJKAMG = 5;

	private uint IGAMPBCIJCC;

	public const int CHFIOBMIEHA = 6;

	private static readonly FieldCodec<uint> OPDAAHPNNGB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> CNJAIHFNBJJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HBIFCDCECIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormFavorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANDPFPIJAN
	{
		get
		{
			return HJPHIGGLCOB;
		}
		set
		{
			HJPHIGGLCOB = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ANMHDIDKCFL
	{
		get
		{
			return GILFCOIDFON;
		}
		set
		{
			GILFCOIDFON = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJEFKJKGDNF
	{
		get
		{
			return IGAMPBCIJCC;
		}
		set
		{
			IGAMPBCIJCC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GFJJCGEKAGK => CNJAIHFNBJJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HDBIFGGEIDB => BANDPFPIJAN;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public uint IAOIKPIKMKF => ANMHDIDKCFL;

	public uint OPLOHKGPEPL => KJEFKJKGDNF;

	public RepeatedField<uint> BOIJGFAPBIJ => GFJJCGEKAGK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HBIFCDCECIO()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BANDPFPIJAN != 0)
		{
			num ^= BANDPFPIJAN.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (ANMHDIDKCFL != 0)
		{
			num ^= ANMHDIDKCFL.GetHashCode();
		}
		if (KJEFKJKGDNF != 0)
		{
			num ^= KJEFKJKGDNF.GetHashCode();
		}
		return num ^ CNJAIHFNBJJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HBIFCDCECIO(HBIFCDCECIO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJPHIGGLCOB = FAGMGGJEEDO.HJPHIGGLCOB;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		GILFCOIDFON = FAGMGGJEEDO.GILFCOIDFON;
		IGAMPBCIJCC = FAGMGGJEEDO.IGAMPBCIJCC;
		CNJAIHFNBJJ = FAGMGGJEEDO.CNJAIHFNBJJ.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (ANMHDIDKCFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANMHDIDKCFL);
		}
		if (KJEFKJKGDNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJEFKJKGDNF);
		}
		return num + CNJAIHFNBJJ.CalculateSize(OPDAAHPNNGB);
	}

	[DebuggerNonUserCode]
	public bool Equals(HBIFCDCECIO FAGMGGJEEDO)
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
		if (BANDPFPIJAN != FAGMGGJEEDO.BANDPFPIJAN)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (ANMHDIDKCFL != FAGMGGJEEDO.ANMHDIDKCFL)
		{
			return false;
		}
		if (KJEFKJKGDNF != FAGMGGJEEDO.KJEFKJKGDNF)
		{
			return false;
		}
		if (!CNJAIHFNBJJ.Equals(FAGMGGJEEDO.CNJAIHFNBJJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANDPFPIJAN);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (ANMHDIDKCFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ANMHDIDKCFL);
		}
		if (KJEFKJKGDNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KJEFKJKGDNF);
		}
		CNJAIHFNBJJ.WriteTo(PIDKCNDGKEF, OPDAAHPNNGB);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBIFCDCECIO);
	}

	[DebuggerNonUserCode]
	public HBIFCDCECIO Clone()
	{
		return new HBIFCDCECIO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBIFCDCECIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANDPFPIJAN != 0)
			{
				BANDPFPIJAN = FAGMGGJEEDO.BANDPFPIJAN;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.ANMHDIDKCFL != 0)
			{
				ANMHDIDKCFL = FAGMGGJEEDO.ANMHDIDKCFL;
			}
			if (FAGMGGJEEDO.KJEFKJKGDNF != 0)
			{
				KJEFKJKGDNF = FAGMGGJEEDO.KJEFKJKGDNF;
			}
			CNJAIHFNBJJ.Add(FAGMGGJEEDO.CNJAIHFNBJJ);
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
				BANDPFPIJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				ANMHDIDKCFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KJEFKJKGDNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				CNJAIHFNBJJ.AddEntriesFrom(NJLELAOLJLP, OPDAAHPNNGB);
				break;
			}
		}
	}
}
