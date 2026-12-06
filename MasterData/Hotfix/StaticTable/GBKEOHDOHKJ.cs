using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GBKEOHDOHKJ : FNJFJGIKAEC, IMessage<GBKEOHDOHKJ>, IMessage, IEquatable<GBKEOHDOHKJ>, IDeepCloneable<GBKEOHDOHKJ>
{
	private static readonly MessageParser<GBKEOHDOHKJ> MMNJJHHIGGP = new MessageParser<GBKEOHDOHKJ>(() => new GBKEOHDOHKJ());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int EAKNGFNGDOK = 2;

	private int APPDDHMKCCA;

	public const int OCGHPKAEPFL = 3;

	private int AADOIBGMNHK;

	public const int LDELDLAKBAO = 4;

	private int CMNPKINCANH;

	public const int ALODGGAHKGK = 5;

	private int DCFJIMINKBC;

	public const int MPGMFAECONF = 6;

	private int LFEBDCIHCLK;

	[DebuggerNonUserCode]
	public static MessageParser<GBKEOHDOHKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageCounterReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public int AEFLADLJGKA
	{
		get
		{
			return APPDDHMKCCA;
		}
		set
		{
			APPDDHMKCCA = value;
		}
	}

	[DebuggerNonUserCode]
	public int DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	public int KFEFLBLFLHH
	{
		get
		{
			return CMNPKINCANH;
		}
		set
		{
			CMNPKINCANH = value;
		}
	}

	[DebuggerNonUserCode]
	public int GILJCABHHDL
	{
		get
		{
			return DCFJIMINKBC;
		}
		set
		{
			DCFJIMINKBC = value;
		}
	}

	[DebuggerNonUserCode]
	public int EPNLOMLHANN
	{
		get
		{
			return LFEBDCIHCLK;
		}
		set
		{
			LFEBDCIHCLK = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public int NANGHCGIOBE => AEFLADLJGKA;

	public int IMBDBDFDNLH => DNKINNAGKKE;

	public int NGEGALFKFAK => KFEFLBLFLHH;

	public int LAHLKNPGAEJ => GILJCABHHDL;

	public int LFCJNICELOF => EPNLOMLHANN;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (AEFLADLJGKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AEFLADLJGKA);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
		}
		if (KFEFLBLFLHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KFEFLBLFLHH);
		}
		if (GILJCABHHDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GILJCABHHDL);
		}
		if (EPNLOMLHANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EPNLOMLHANN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBKEOHDOHKJ);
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
		if (AEFLADLJGKA != 0)
		{
			num ^= AEFLADLJGKA.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (KFEFLBLFLHH != 0)
		{
			num ^= KFEFLBLFLHH.GetHashCode();
		}
		if (GILJCABHHDL != 0)
		{
			num ^= GILJCABHHDL.GetHashCode();
		}
		if (EPNLOMLHANN != 0)
		{
			num ^= EPNLOMLHANN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GBKEOHDOHKJ FAGMGGJEEDO)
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
		if (AEFLADLJGKA != FAGMGGJEEDO.AEFLADLJGKA)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (KFEFLBLFLHH != FAGMGGJEEDO.KFEFLBLFLHH)
		{
			return false;
		}
		if (GILJCABHHDL != FAGMGGJEEDO.GILJCABHHDL)
		{
			return false;
		}
		if (EPNLOMLHANN != FAGMGGJEEDO.EPNLOMLHANN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GBKEOHDOHKJ()
	{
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				AEFLADLJGKA = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				KFEFLBLFLHH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				GILJCABHHDL = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				EPNLOMLHANN = NJLELAOLJLP.ReadInt32();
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
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (AEFLADLJGKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(AEFLADLJGKA);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
		}
		if (KFEFLBLFLHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(KFEFLBLFLHH);
		}
		if (GILJCABHHDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(GILJCABHHDL);
		}
		if (EPNLOMLHANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(EPNLOMLHANN);
		}
	}

	[DebuggerNonUserCode]
	public GBKEOHDOHKJ(GBKEOHDOHKJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APPDDHMKCCA = FAGMGGJEEDO.APPDDHMKCCA;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		CMNPKINCANH = FAGMGGJEEDO.CMNPKINCANH;
		DCFJIMINKBC = FAGMGGJEEDO.DCFJIMINKBC;
		LFEBDCIHCLK = FAGMGGJEEDO.LFEBDCIHCLK;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBKEOHDOHKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AEFLADLJGKA != 0)
			{
				AEFLADLJGKA = FAGMGGJEEDO.AEFLADLJGKA;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			if (FAGMGGJEEDO.KFEFLBLFLHH != 0)
			{
				KFEFLBLFLHH = FAGMGGJEEDO.KFEFLBLFLHH;
			}
			if (FAGMGGJEEDO.GILJCABHHDL != 0)
			{
				GILJCABHHDL = FAGMGGJEEDO.GILJCABHHDL;
			}
			if (FAGMGGJEEDO.EPNLOMLHANN != 0)
			{
				EPNLOMLHANN = FAGMGGJEEDO.EPNLOMLHANN;
			}
		}
	}

	[DebuggerNonUserCode]
	public GBKEOHDOHKJ Clone()
	{
		return new GBKEOHDOHKJ(this);
	}
}
