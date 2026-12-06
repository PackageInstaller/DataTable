using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKIKFKDOLOF : FNJFJGIKAEC, IMessage<AKIKFKDOLOF>, IMessage, IEquatable<AKIKFKDOLOF>, IDeepCloneable<AKIKFKDOLOF>
{
	private static readonly MessageParser<AKIKFKDOLOF> MMNJJHHIGGP = new MessageParser<AKIKFKDOLOF>(() => new AKIKFKDOLOF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ADJBPFMOIBG = 2;

	private uint GKINFPBIHFL;

	public const int CCBNAFCODNB = 3;

	private static readonly FieldCodec<uint> JAPMGMOHLAF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EAGHOAJIIFB = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 5;

	private JPKBLHJDOAI KCBCLDAGKAK;

	[DebuggerNonUserCode]
	public static MessageParser<AKIKFKDOLOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BNDEJBEBNNH
	{
		get
		{
			return GKINFPBIHFL;
		}
		set
		{
			GKINFPBIHFL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACHCCCDNPPM => EAGHOAJIIFB;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OBEPKIONOOC => BNDEJBEBNNH;

	public RepeatedField<uint> OLJNLKIMMFB => ACHCCCDNPPM;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKIKFKDOLOF);
	}

	[DebuggerNonUserCode]
	public bool Equals(AKIKFKDOLOF FAGMGGJEEDO)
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
		if (BNDEJBEBNNH != FAGMGGJEEDO.BNDEJBEBNNH)
		{
			return false;
		}
		if (!EAGHOAJIIFB.Equals(FAGMGGJEEDO.EAGHOAJIIFB))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		return true;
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
				BNDEJBEBNNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				EAGHOAJIIFB.AddEntriesFrom(NJLELAOLJLP, JAPMGMOHLAF);
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			}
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
		if (BNDEJBEBNNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BNDEJBEBNNH);
		}
		EAGHOAJIIFB.WriteTo(PIDKCNDGKEF, JAPMGMOHLAF);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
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
		if (BNDEJBEBNNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNDEJBEBNNH);
		}
		num += EAGHOAJIIFB.CalculateSize(JAPMGMOHLAF);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AKIKFKDOLOF()
	{
	}

	[DebuggerNonUserCode]
	public AKIKFKDOLOF(AKIKFKDOLOF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GKINFPBIHFL = FAGMGGJEEDO.GKINFPBIHFL;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BNDEJBEBNNH != 0)
		{
			num ^= BNDEJBEBNNH.GetHashCode();
		}
		num ^= EAGHOAJIIFB.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKIKFKDOLOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BNDEJBEBNNH != 0)
		{
			BNDEJBEBNNH = FAGMGGJEEDO.BNDEJBEBNNH;
		}
		EAGHOAJIIFB.Add(FAGMGGJEEDO.EAGHOAJIIFB);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
	}

	[DebuggerNonUserCode]
	public AKIKFKDOLOF Clone()
	{
		return new AKIKFKDOLOF(this);
	}
}
