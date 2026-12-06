using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FCDKLFMKIDL : FNJFJGIKAEC, IMessage<FCDKLFMKIDL>, IMessage, IEquatable<FCDKLFMKIDL>, IDeepCloneable<FCDKLFMKIDL>
{
	private static readonly MessageParser<FCDKLFMKIDL> MMNJJHHIGGP = new MessageParser<FCDKLFMKIDL>(() => new FCDKLFMKIDL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	public const int ICCIKMAICAD = 5;

	private uint FDPHGCHPHMP;

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PIFOHCLBJGF = 7;

	private bool MHJJIDKKMGD;

	public const int KODBACAHHNN = 8;

	private uint MMELBPOPIKE;

	public const int AEFLNCGNPNG = 9;

	private uint KFFNMHBEAIC;

	[DebuggerNonUserCode]
	public static MessageParser<FCDKLFMKIDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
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
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDMGAFIHKND
	{
		get
		{
			return FDPHGCHPHMP;
		}
		set
		{
			FDPHGCHPHMP = value;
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
	public bool AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HKNPMDEDDLE
	{
		get
		{
			return MMELBPOPIKE;
		}
		set
		{
			MMELBPOPIKE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DGHHDPMHDAG
	{
		get
		{
			return KFFNMHBEAIC;
		}
		set
		{
			KFFNMHBEAIC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint GMBGEJMOFAI => EDMGAFIHKND;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public bool KKPPGNAGBME => AOJLKMGGJCD;

	public uint HFNENAHFCDM => HKNPMDEDDLE;

	public uint NMNEGHKEJHB => DGHHDPMHDAG;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCDKLFMKIDL);
	}

	[DebuggerNonUserCode]
	public bool Equals(FCDKLFMKIDL FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (EDMGAFIHKND != FAGMGGJEEDO.EDMGAFIHKND)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (HKNPMDEDDLE != FAGMGGJEEDO.HKNPMDEDDLE)
		{
			return false;
		}
		if (DGHHDPMHDAG != FAGMGGJEEDO.DGHHDPMHDAG)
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EDMGAFIHKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 56u:
				AOJLKMGGJCD = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				HKNPMDEDDLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DGHHDPMHDAG = NJLELAOLJLP.ReadUInt32();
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
	public FCDKLFMKIDL Clone()
	{
		return new FCDKLFMKIDL(this);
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (EDMGAFIHKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EDMGAFIHKND);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (AOJLKMGGJCD)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(AOJLKMGGJCD);
		}
		if (HKNPMDEDDLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HKNPMDEDDLE);
		}
		if (DGHHDPMHDAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DGHHDPMHDAG);
		}
	}

	[DebuggerNonUserCode]
	public FCDKLFMKIDL()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (EDMGAFIHKND != 0)
		{
			num ^= EDMGAFIHKND.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (AOJLKMGGJCD)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (HKNPMDEDDLE != 0)
		{
			num ^= HKNPMDEDDLE.GetHashCode();
		}
		if (DGHHDPMHDAG != 0)
		{
			num ^= DGHHDPMHDAG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FCDKLFMKIDL(FCDKLFMKIDL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		FDPHGCHPHMP = FAGMGGJEEDO.FDPHGCHPHMP;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		MMELBPOPIKE = FAGMGGJEEDO.MMELBPOPIKE;
		KFFNMHBEAIC = FAGMGGJEEDO.KFFNMHBEAIC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (EDMGAFIHKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMGAFIHKND);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (AOJLKMGGJCD)
		{
			num += 2;
		}
		if (HKNPMDEDDLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKNPMDEDDLE);
		}
		if (DGHHDPMHDAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGHHDPMHDAG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FCDKLFMKIDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.EDMGAFIHKND != 0)
		{
			EDMGAFIHKND = FAGMGGJEEDO.EDMGAFIHKND;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.AOJLKMGGJCD)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
		if (FAGMGGJEEDO.HKNPMDEDDLE != 0)
		{
			HKNPMDEDDLE = FAGMGGJEEDO.HKNPMDEDDLE;
		}
		if (FAGMGGJEEDO.DGHHDPMHDAG != 0)
		{
			DGHHDPMHDAG = FAGMGGJEEDO.DGHHDPMHDAG;
		}
	}
}
