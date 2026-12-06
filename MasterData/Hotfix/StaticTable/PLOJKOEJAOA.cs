using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PLOJKOEJAOA : FNJFJGIKAEC, IMessage<PLOJKOEJAOA>, IMessage, IEquatable<PLOJKOEJAOA>, IDeepCloneable<PLOJKOEJAOA>
{
	private static readonly MessageParser<PLOJKOEJAOA> MMNJJHHIGGP = new MessageParser<PLOJKOEJAOA>(() => new PLOJKOEJAOA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JPKHNJDDFIF = 2;

	private uint AKHGFEKJFDE;

	public const int IIKELDLOOFM = 3;

	private uint IHHBEMMENOH;

	public const int AEFLNCGNPNG = 4;

	private uint KFFNMHBEAIC;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ECAIIFFHGKB = 6;

	private uint PCBKOEMFCAH;

	public const int MJBPDGNDJGN = 7;

	private uint HEGLOHLJPIK;

	[DebuggerNonUserCode]
	public static MessageParser<PLOJKOEJAOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandBgmReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EOODMNGPLBG
	{
		get
		{
			return AKHGFEKJFDE;
		}
		set
		{
			AKHGFEKJFDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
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
	public uint KGFHPBMADND
	{
		get
		{
			return PCBKOEMFCAH;
		}
		set
		{
			PCBKOEMFCAH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CEHCLFNIAGB
	{
		get
		{
			return HEGLOHLJPIK;
		}
		set
		{
			HEGLOHLJPIK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GCGALJKGBCI => EOODMNGPLBG;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint NMNEGHKEJHB => DGHHDPMHDAG;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint IGFMMBDNPIB => KGFHPBMADND;

	public uint DJDIEELCCBG => CEHCLFNIAGB;

	[DebuggerNonUserCode]
	public PLOJKOEJAOA Clone()
	{
		return new PLOJKOEJAOA(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EOODMNGPLBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EOODMNGPLBG);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (DGHHDPMHDAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DGHHDPMHDAG);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KGFHPBMADND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KGFHPBMADND);
		}
		if (CEHCLFNIAGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CEHCLFNIAGB);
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
				EOODMNGPLBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DGHHDPMHDAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
				KGFHPBMADND = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				CEHCLFNIAGB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLOJKOEJAOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EOODMNGPLBG != 0)
		{
			EOODMNGPLBG = FAGMGGJEEDO.EOODMNGPLBG;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.DGHHDPMHDAG != 0)
		{
			DGHHDPMHDAG = FAGMGGJEEDO.DGHHDPMHDAG;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KGFHPBMADND != 0)
		{
			KGFHPBMADND = FAGMGGJEEDO.KGFHPBMADND;
		}
		if (FAGMGGJEEDO.CEHCLFNIAGB != 0)
		{
			CEHCLFNIAGB = FAGMGGJEEDO.CEHCLFNIAGB;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PLOJKOEJAOA FAGMGGJEEDO)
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
		if (EOODMNGPLBG != FAGMGGJEEDO.EOODMNGPLBG)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (DGHHDPMHDAG != FAGMGGJEEDO.DGHHDPMHDAG)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (KGFHPBMADND != FAGMGGJEEDO.KGFHPBMADND)
		{
			return false;
		}
		if (CEHCLFNIAGB != FAGMGGJEEDO.CEHCLFNIAGB)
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
		if (EOODMNGPLBG != 0)
		{
			num ^= EOODMNGPLBG.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (DGHHDPMHDAG != 0)
		{
			num ^= DGHHDPMHDAG.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KGFHPBMADND != 0)
		{
			num ^= KGFHPBMADND.GetHashCode();
		}
		if (CEHCLFNIAGB != 0)
		{
			num ^= CEHCLFNIAGB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLOJKOEJAOA);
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
		if (EOODMNGPLBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOODMNGPLBG);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (DGHHDPMHDAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGHHDPMHDAG);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KGFHPBMADND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGFHPBMADND);
		}
		if (CEHCLFNIAGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEHCLFNIAGB);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PLOJKOEJAOA()
	{
	}

	[DebuggerNonUserCode]
	public PLOJKOEJAOA(PLOJKOEJAOA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AKHGFEKJFDE = FAGMGGJEEDO.AKHGFEKJFDE;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		KFFNMHBEAIC = FAGMGGJEEDO.KFFNMHBEAIC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PCBKOEMFCAH = FAGMGGJEEDO.PCBKOEMFCAH;
		HEGLOHLJPIK = FAGMGGJEEDO.HEGLOHLJPIK;
	}
}
