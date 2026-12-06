using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EHNIBHBBONK : FNJFJGIKAEC, IMessage<EHNIBHBBONK>, IMessage, IEquatable<EHNIBHBBONK>, IDeepCloneable<EHNIBHBBONK>
{
	private static readonly MessageParser<EHNIBHBBONK> MMNJJHHIGGP = new MessageParser<EHNIBHBBONK>(() => new EHNIBHBBONK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int LAJALFJENKH = 4;

	private uint PIHDDFKBLJN;

	public const int EBBJPDBBFPL = 5;

	private uint PBMCNJAFJFJ;

	public const int MEGDKAHJMCL = 6;

	private string PHGOIPCELJJ = "";

	public const int MMPCKMLGDIM = 7;

	private uint OOBOALPJFJL;

	public const int PEOPDMMIBAK = 8;

	private uint LNPLFMEMKML;

	public const int GMDKECAOKOC = 9;

	private uint CNGKBBODJBJ;

	[DebuggerNonUserCode]
	public static MessageParser<EHNIBHBBONK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PluginReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PKCGOFDNHPM
	{
		get
		{
			return PBMCNJAFJFJ;
		}
		set
		{
			PBMCNJAFJFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string KELCKCNKEKC
	{
		get
		{
			return PHGOIPCELJJ;
		}
		set
		{
			PHGOIPCELJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HPHOFOJHEGL
	{
		get
		{
			return OOBOALPJFJL;
		}
		set
		{
			OOBOALPJFJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPDGKAJHJJA
	{
		get
		{
			return LNPLFMEMKML;
		}
		set
		{
			LNPLFMEMKML = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LFJCBGAHFPD
	{
		get
		{
			return CNGKBBODJBJ;
		}
		set
		{
			CNGKBBODJBJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint LHJCAHEMOJK => PKCGOFDNHPM;

	public string GFDCPKOEEAL => KELCKCNKEKC;

	public uint GLDCNCJDOPL => HPHOFOJHEGL;

	public uint HJNPLNDLLAD => PPDGKAJHJJA;

	public uint GDEAAFPCFAC => LFJCBGAHFPD;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EHNIBHBBONK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EHNIBHBBONK FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (PKCGOFDNHPM != FAGMGGJEEDO.PKCGOFDNHPM)
		{
			return false;
		}
		if (KELCKCNKEKC != FAGMGGJEEDO.KELCKCNKEKC)
		{
			return false;
		}
		if (HPHOFOJHEGL != FAGMGGJEEDO.HPHOFOJHEGL)
		{
			return false;
		}
		if (PPDGKAJHJJA != FAGMGGJEEDO.PPDGKAJHJJA)
		{
			return false;
		}
		if (LFJCBGAHFPD != FAGMGGJEEDO.LFJCBGAHFPD)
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (PKCGOFDNHPM != 0)
		{
			num ^= PKCGOFDNHPM.GetHashCode();
		}
		if (KELCKCNKEKC.Length != 0)
		{
			num ^= KELCKCNKEKC.GetHashCode();
		}
		if (HPHOFOJHEGL != 0)
		{
			num ^= HPHOFOJHEGL.GetHashCode();
		}
		if (PPDGKAJHJJA != 0)
		{
			num ^= PPDGKAJHJJA.GetHashCode();
		}
		if (LFJCBGAHFPD != 0)
		{
			num ^= LFJCBGAHFPD.GetHashCode();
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PKCGOFDNHPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				KELCKCNKEKC = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				HPHOFOJHEGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PPDGKAJHJJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LFJCBGAHFPD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EHNIBHBBONK Clone()
	{
		return new EHNIBHBBONK(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EHNIBHBBONK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.PKCGOFDNHPM != 0)
		{
			PKCGOFDNHPM = FAGMGGJEEDO.PKCGOFDNHPM;
		}
		if (FAGMGGJEEDO.KELCKCNKEKC.Length != 0)
		{
			KELCKCNKEKC = FAGMGGJEEDO.KELCKCNKEKC;
		}
		if (FAGMGGJEEDO.HPHOFOJHEGL != 0)
		{
			HPHOFOJHEGL = FAGMGGJEEDO.HPHOFOJHEGL;
		}
		if (FAGMGGJEEDO.PPDGKAJHJJA != 0)
		{
			PPDGKAJHJJA = FAGMGGJEEDO.PPDGKAJHJJA;
		}
		if (FAGMGGJEEDO.LFJCBGAHFPD != 0)
		{
			LFJCBGAHFPD = FAGMGGJEEDO.LFJCBGAHFPD;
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (PKCGOFDNHPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PKCGOFDNHPM);
		}
		if (KELCKCNKEKC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KELCKCNKEKC);
		}
		if (HPHOFOJHEGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HPHOFOJHEGL);
		}
		if (PPDGKAJHJJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PPDGKAJHJJA);
		}
		if (LFJCBGAHFPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LFJCBGAHFPD);
		}
	}

	[DebuggerNonUserCode]
	public EHNIBHBBONK(EHNIBHBBONK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		PBMCNJAFJFJ = FAGMGGJEEDO.PBMCNJAFJFJ;
		PHGOIPCELJJ = FAGMGGJEEDO.PHGOIPCELJJ;
		OOBOALPJFJL = FAGMGGJEEDO.OOBOALPJFJL;
		LNPLFMEMKML = FAGMGGJEEDO.LNPLFMEMKML;
		CNGKBBODJBJ = FAGMGGJEEDO.CNGKBBODJBJ;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (PKCGOFDNHPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKCGOFDNHPM);
		}
		if (KELCKCNKEKC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KELCKCNKEKC);
		}
		if (HPHOFOJHEGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPHOFOJHEGL);
		}
		if (PPDGKAJHJJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPDGKAJHJJA);
		}
		if (LFJCBGAHFPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFJCBGAHFPD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHNIBHBBONK);
	}
}
