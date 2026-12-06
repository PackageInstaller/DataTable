using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LKIICGIDLKP : FNJFJGIKAEC, IMessage<LKIICGIDLKP>, IMessage, IEquatable<LKIICGIDLKP>, IDeepCloneable<LKIICGIDLKP>
{
	private static readonly MessageParser<LKIICGIDLKP> MMNJJHHIGGP = new MessageParser<LKIICGIDLKP>(() => new LKIICGIDLKP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HOCGLIDNLFO = 2;

	private JPKBLHJDOAI HBEPFANHKGB;

	public const int KHIIIEACDLI = 3;

	private JPKBLHJDOAI DGNFPHBNDAB;

	public const int NJDDBKCOLKP = 4;

	private uint JBMEKPMKFPP;

	public const int CIOLGMHCPAD = 5;

	private JPKBLHJDOAI PHJBDMLIJKF;

	public const int KONKNIHDDML = 6;

	private uint EGFEJMFEBAN;

	[DebuggerNonUserCode]
	public static MessageParser<LKIICGIDLKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AsmrAudioEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OCKOGBBIHKM
	{
		get
		{
			return HBEPFANHKGB;
		}
		set
		{
			HBEPFANHKGB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PAHCFOKAMDC
	{
		get
		{
			return DGNFPHBNDAB;
		}
		set
		{
			DGNFPHBNDAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FECPBDCJBKM
	{
		get
		{
			return JBMEKPMKFPP;
		}
		set
		{
			JBMEKPMKFPP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IGDCAMJNPLE
	{
		get
		{
			return PHJBDMLIJKF;
		}
		set
		{
			PHJBDMLIJKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEOODFHJOEO
	{
		get
		{
			return EGFEJMFEBAN;
		}
		set
		{
			EGFEJMFEBAN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FMNLBFPHHOA => OCKOGBBIHKM;

	public JPKBLHJDOAI DGBFHDJDNOG => PAHCFOKAMDC;

	public uint DKDMGMGNEEB => FECPBDCJBKM;

	public JPKBLHJDOAI ECOOGIAPKEP => IGDCAMJNPLE;

	public uint GBONFMILDOA => NEOODFHJOEO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HBEPFANHKGB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCKOGBBIHKM);
		}
		if (DGNFPHBNDAB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PAHCFOKAMDC);
		}
		if (FECPBDCJBKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FECPBDCJBKM);
		}
		if (PHJBDMLIJKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IGDCAMJNPLE);
		}
		if (NEOODFHJOEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEOODFHJOEO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKIICGIDLKP);
	}

	[DebuggerNonUserCode]
	public LKIICGIDLKP Clone()
	{
		return new LKIICGIDLKP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LKIICGIDLKP FAGMGGJEEDO)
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
		if (!object.Equals(OCKOGBBIHKM, FAGMGGJEEDO.OCKOGBBIHKM))
		{
			return false;
		}
		if (!object.Equals(PAHCFOKAMDC, FAGMGGJEEDO.PAHCFOKAMDC))
		{
			return false;
		}
		if (FECPBDCJBKM != FAGMGGJEEDO.FECPBDCJBKM)
		{
			return false;
		}
		if (!object.Equals(IGDCAMJNPLE, FAGMGGJEEDO.IGDCAMJNPLE))
		{
			return false;
		}
		if (NEOODFHJOEO != FAGMGGJEEDO.NEOODFHJOEO)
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
		if (HBEPFANHKGB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OCKOGBBIHKM);
		}
		if (DGNFPHBNDAB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PAHCFOKAMDC);
		}
		if (FECPBDCJBKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FECPBDCJBKM);
		}
		if (PHJBDMLIJKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(IGDCAMJNPLE);
		}
		if (NEOODFHJOEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NEOODFHJOEO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				if (HBEPFANHKGB == null)
				{
					HBEPFANHKGB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HBEPFANHKGB);
				break;
			case 26u:
				if (DGNFPHBNDAB == null)
				{
					DGNFPHBNDAB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DGNFPHBNDAB);
				break;
			case 32u:
				FECPBDCJBKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (PHJBDMLIJKF == null)
				{
					PHJBDMLIJKF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PHJBDMLIJKF);
				break;
			case 48u:
				NEOODFHJOEO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKIICGIDLKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HBEPFANHKGB != null)
		{
			if (HBEPFANHKGB == null)
			{
				HBEPFANHKGB = new JPKBLHJDOAI();
			}
			OCKOGBBIHKM.MergeFrom(FAGMGGJEEDO.OCKOGBBIHKM);
		}
		if (FAGMGGJEEDO.DGNFPHBNDAB != null)
		{
			if (DGNFPHBNDAB == null)
			{
				DGNFPHBNDAB = new JPKBLHJDOAI();
			}
			PAHCFOKAMDC.MergeFrom(FAGMGGJEEDO.PAHCFOKAMDC);
		}
		if (FAGMGGJEEDO.FECPBDCJBKM != 0)
		{
			FECPBDCJBKM = FAGMGGJEEDO.FECPBDCJBKM;
		}
		if (FAGMGGJEEDO.PHJBDMLIJKF != null)
		{
			if (PHJBDMLIJKF == null)
			{
				PHJBDMLIJKF = new JPKBLHJDOAI();
			}
			IGDCAMJNPLE.MergeFrom(FAGMGGJEEDO.IGDCAMJNPLE);
		}
		if (FAGMGGJEEDO.NEOODFHJOEO != 0)
		{
			NEOODFHJOEO = FAGMGGJEEDO.NEOODFHJOEO;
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
		if (HBEPFANHKGB != null)
		{
			num ^= OCKOGBBIHKM.GetHashCode();
		}
		if (DGNFPHBNDAB != null)
		{
			num ^= PAHCFOKAMDC.GetHashCode();
		}
		if (FECPBDCJBKM != 0)
		{
			num ^= FECPBDCJBKM.GetHashCode();
		}
		if (PHJBDMLIJKF != null)
		{
			num ^= IGDCAMJNPLE.GetHashCode();
		}
		if (NEOODFHJOEO != 0)
		{
			num ^= NEOODFHJOEO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LKIICGIDLKP(LKIICGIDLKP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OCKOGBBIHKM = ((FAGMGGJEEDO.HBEPFANHKGB != null) ? FAGMGGJEEDO.OCKOGBBIHKM.Clone() : null);
		PAHCFOKAMDC = ((FAGMGGJEEDO.DGNFPHBNDAB != null) ? FAGMGGJEEDO.PAHCFOKAMDC.Clone() : null);
		JBMEKPMKFPP = FAGMGGJEEDO.JBMEKPMKFPP;
		IGDCAMJNPLE = ((FAGMGGJEEDO.PHJBDMLIJKF != null) ? FAGMGGJEEDO.IGDCAMJNPLE.Clone() : null);
		EGFEJMFEBAN = FAGMGGJEEDO.EGFEJMFEBAN;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LKIICGIDLKP()
	{
	}
}
