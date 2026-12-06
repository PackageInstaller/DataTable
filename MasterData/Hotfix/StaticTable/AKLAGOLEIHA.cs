using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AKLAGOLEIHA : FNJFJGIKAEC, IMessage<AKLAGOLEIHA>, IMessage, IEquatable<AKLAGOLEIHA>, IDeepCloneable<AKLAGOLEIHA>
{
	private static readonly MessageParser<AKLAGOLEIHA> MMNJJHHIGGP = new MessageParser<AKLAGOLEIHA>(() => new AKLAGOLEIHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FPINEPKBIFP = 2;

	private uint KOHAKACCJDI;

	public const int LBKODDEHIGI = 3;

	private uint GNNOAAIABIM;

	public const int NMMLHEHFHCA = 4;

	private uint MFOGFIMNNMF;

	public const int PODGOPLACMA = 5;

	private string PAFDJAHGGJO = "";

	public const int JEKMJPNHDAO = 6;

	private string FPGHCDIPBKJ = "";

	public const int JONFPLPMCNP = 7;

	private uint AGNMOICABDK;

	public const int LGKECKGDHDH = 8;

	private uint HBFEKFNBGIP;

	public const int NONDJMNAOFN = 9;

	private uint EKLCIKMHEMO;

	[DebuggerNonUserCode]
	public static MessageParser<AKLAGOLEIHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnemySoundConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MENHPFLOHJK
	{
		get
		{
			return KOHAKACCJDI;
		}
		set
		{
			KOHAKACCJDI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KLGCFADCCBG
	{
		get
		{
			return GNNOAAIABIM;
		}
		set
		{
			GNNOAAIABIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DPFPHJINHEI
	{
		get
		{
			return MFOGFIMNNMF;
		}
		set
		{
			MFOGFIMNNMF = value;
		}
	}

	[DebuggerNonUserCode]
	public string JPALPFOIJHJ
	{
		get
		{
			return PAFDJAHGGJO;
		}
		set
		{
			PAFDJAHGGJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PBPGCACEGOA
	{
		get
		{
			return FPGHCDIPBKJ;
		}
		set
		{
			FPGHCDIPBKJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LDJOBJNGMCG
	{
		get
		{
			return AGNMOICABDK;
		}
		set
		{
			AGNMOICABDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GNIAIGEJIID
	{
		get
		{
			return HBFEKFNBGIP;
		}
		set
		{
			HBFEKFNBGIP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCANIEALAAN
	{
		get
		{
			return EKLCIKMHEMO;
		}
		set
		{
			EKLCIKMHEMO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HGMIMMEAJFN => MENHPFLOHJK;

	public uint ODLJOOJNHME => KLGCFADCCBG;

	public uint FEKNLMGLIBG => DPFPHJINHEI;

	public string KBEPBBADHGN => JPALPFOIJHJ;

	public string MJOCEGMKOED => PBPGCACEGOA;

	public uint EMFCEOJGBLJ => LDJOBJNGMCG;

	public uint APODKHFALKK => GNIAIGEJIID;

	public uint IAMOHFJIFFH => NCANIEALAAN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AKLAGOLEIHA(AKLAGOLEIHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KOHAKACCJDI = FAGMGGJEEDO.KOHAKACCJDI;
		GNNOAAIABIM = FAGMGGJEEDO.GNNOAAIABIM;
		MFOGFIMNNMF = FAGMGGJEEDO.MFOGFIMNNMF;
		PAFDJAHGGJO = FAGMGGJEEDO.PAFDJAHGGJO;
		FPGHCDIPBKJ = FAGMGGJEEDO.FPGHCDIPBKJ;
		AGNMOICABDK = FAGMGGJEEDO.AGNMOICABDK;
		HBFEKFNBGIP = FAGMGGJEEDO.HBFEKFNBGIP;
		EKLCIKMHEMO = FAGMGGJEEDO.EKLCIKMHEMO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MENHPFLOHJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MENHPFLOHJK);
		}
		if (KLGCFADCCBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KLGCFADCCBG);
		}
		if (DPFPHJINHEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPFPHJINHEI);
		}
		if (JPALPFOIJHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JPALPFOIJHJ);
		}
		if (PBPGCACEGOA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PBPGCACEGOA);
		}
		if (LDJOBJNGMCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDJOBJNGMCG);
		}
		if (GNIAIGEJIID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNIAIGEJIID);
		}
		if (NCANIEALAAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCANIEALAAN);
		}
		return num;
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
		if (MENHPFLOHJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MENHPFLOHJK);
		}
		if (KLGCFADCCBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KLGCFADCCBG);
		}
		if (DPFPHJINHEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DPFPHJINHEI);
		}
		if (JPALPFOIJHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JPALPFOIJHJ);
		}
		if (PBPGCACEGOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(PBPGCACEGOA);
		}
		if (LDJOBJNGMCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LDJOBJNGMCG);
		}
		if (GNIAIGEJIID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GNIAIGEJIID);
		}
		if (NCANIEALAAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NCANIEALAAN);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKLAGOLEIHA);
	}

	[DebuggerNonUserCode]
	public AKLAGOLEIHA Clone()
	{
		return new AKLAGOLEIHA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MENHPFLOHJK != 0)
		{
			num ^= MENHPFLOHJK.GetHashCode();
		}
		if (KLGCFADCCBG != 0)
		{
			num ^= KLGCFADCCBG.GetHashCode();
		}
		if (DPFPHJINHEI != 0)
		{
			num ^= DPFPHJINHEI.GetHashCode();
		}
		if (JPALPFOIJHJ.Length != 0)
		{
			num ^= JPALPFOIJHJ.GetHashCode();
		}
		if (PBPGCACEGOA.Length != 0)
		{
			num ^= PBPGCACEGOA.GetHashCode();
		}
		if (LDJOBJNGMCG != 0)
		{
			num ^= LDJOBJNGMCG.GetHashCode();
		}
		if (GNIAIGEJIID != 0)
		{
			num ^= GNIAIGEJIID.GetHashCode();
		}
		if (NCANIEALAAN != 0)
		{
			num ^= NCANIEALAAN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AKLAGOLEIHA FAGMGGJEEDO)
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
		if (MENHPFLOHJK != FAGMGGJEEDO.MENHPFLOHJK)
		{
			return false;
		}
		if (KLGCFADCCBG != FAGMGGJEEDO.KLGCFADCCBG)
		{
			return false;
		}
		if (DPFPHJINHEI != FAGMGGJEEDO.DPFPHJINHEI)
		{
			return false;
		}
		if (JPALPFOIJHJ != FAGMGGJEEDO.JPALPFOIJHJ)
		{
			return false;
		}
		if (PBPGCACEGOA != FAGMGGJEEDO.PBPGCACEGOA)
		{
			return false;
		}
		if (LDJOBJNGMCG != FAGMGGJEEDO.LDJOBJNGMCG)
		{
			return false;
		}
		if (GNIAIGEJIID != FAGMGGJEEDO.GNIAIGEJIID)
		{
			return false;
		}
		if (NCANIEALAAN != FAGMGGJEEDO.NCANIEALAAN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKLAGOLEIHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MENHPFLOHJK != 0)
			{
				MENHPFLOHJK = FAGMGGJEEDO.MENHPFLOHJK;
			}
			if (FAGMGGJEEDO.KLGCFADCCBG != 0)
			{
				KLGCFADCCBG = FAGMGGJEEDO.KLGCFADCCBG;
			}
			if (FAGMGGJEEDO.DPFPHJINHEI != 0)
			{
				DPFPHJINHEI = FAGMGGJEEDO.DPFPHJINHEI;
			}
			if (FAGMGGJEEDO.JPALPFOIJHJ.Length != 0)
			{
				JPALPFOIJHJ = FAGMGGJEEDO.JPALPFOIJHJ;
			}
			if (FAGMGGJEEDO.PBPGCACEGOA.Length != 0)
			{
				PBPGCACEGOA = FAGMGGJEEDO.PBPGCACEGOA;
			}
			if (FAGMGGJEEDO.LDJOBJNGMCG != 0)
			{
				LDJOBJNGMCG = FAGMGGJEEDO.LDJOBJNGMCG;
			}
			if (FAGMGGJEEDO.GNIAIGEJIID != 0)
			{
				GNIAIGEJIID = FAGMGGJEEDO.GNIAIGEJIID;
			}
			if (FAGMGGJEEDO.NCANIEALAAN != 0)
			{
				NCANIEALAAN = FAGMGGJEEDO.NCANIEALAAN;
			}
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
				MENHPFLOHJK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KLGCFADCCBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DPFPHJINHEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				JPALPFOIJHJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				PBPGCACEGOA = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				LDJOBJNGMCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GNIAIGEJIID = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NCANIEALAAN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AKLAGOLEIHA()
	{
	}
}
