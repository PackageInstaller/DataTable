using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MCNEBNEPDEA : FNJFJGIKAEC, IMessage<MCNEBNEPDEA>, IMessage, IEquatable<MCNEBNEPDEA>, IDeepCloneable<MCNEBNEPDEA>
{
	private static readonly MessageParser<MCNEBNEPDEA> MMNJJHHIGGP = new MessageParser<MCNEBNEPDEA>(() => new MCNEBNEPDEA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPFHIFBOMON = 2;

	private uint MPDGFGNCCCF;

	public const int OJHLCIJBAKP = 3;

	private uint ADEEBBNAEJE;

	public const int KONLBBJILLL = 4;

	private uint NOFGHPGMGED;

	[DebuggerNonUserCode]
	public static MessageParser<MCNEBNEPDEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ActConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJDGFOJPJCL
	{
		get
		{
			return ADEEBBNAEJE;
		}
		set
		{
			ADEEBBNAEJE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMAPAFHFMIK
	{
		get
		{
			return NOFGHPGMGED;
		}
		set
		{
			NOFGHPGMGED = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ALHBKKJKIEO => NDOJOCLFNJM;

	public uint OAECAMNLCID => KJDGFOJPJCL;

	public uint OBLCBPDOBOI => OMAPAFHFMIK;

	[DebuggerNonUserCode]
	public void MergeFrom(MCNEBNEPDEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.KJDGFOJPJCL != 0)
			{
				KJDGFOJPJCL = FAGMGGJEEDO.KJDGFOJPJCL;
			}
			if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
			{
				OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
			}
		}
	}

	[DebuggerNonUserCode]
	public MCNEBNEPDEA Clone()
	{
		return new MCNEBNEPDEA(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MCNEBNEPDEA()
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
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (KJDGFOJPJCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJDGFOJPJCL);
		}
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MCNEBNEPDEA FAGMGGJEEDO)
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
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (KJDGFOJPJCL != FAGMGGJEEDO.KJDGFOJPJCL)
		{
			return false;
		}
		if (OMAPAFHFMIK != FAGMGGJEEDO.OMAPAFHFMIK)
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
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KJDGFOJPJCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OMAPAFHFMIK = NJLELAOLJLP.ReadUInt32();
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
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (KJDGFOJPJCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KJDGFOJPJCL);
		}
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
	}

	[DebuggerNonUserCode]
	public MCNEBNEPDEA(MCNEBNEPDEA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		ADEEBBNAEJE = FAGMGGJEEDO.ADEEBBNAEJE;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCNEBNEPDEA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (KJDGFOJPJCL != 0)
		{
			num ^= KJDGFOJPJCL.GetHashCode();
		}
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
