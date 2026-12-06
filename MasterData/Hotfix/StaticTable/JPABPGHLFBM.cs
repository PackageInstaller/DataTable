using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JPABPGHLFBM : FNJFJGIKAEC, IMessage<JPABPGHLFBM>, IMessage, IEquatable<JPABPGHLFBM>, IDeepCloneable<JPABPGHLFBM>
{
	private static readonly MessageParser<JPABPGHLFBM> MMNJJHHIGGP = new MessageParser<JPABPGHLFBM>(() => new JPABPGHLFBM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMIGGNHABNL = 2;

	private JPKBLHJDOAI INNBAPKFEKP;

	public const int MBJMKAHLJEJ = 3;

	private string BFAPIMHKDFP = "";

	public const int GCBECAIJCIA = 4;

	private string FAAPOEHKKDF = "";

	[DebuggerNonUserCode]
	public static MessageParser<JPABPGHLFBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionLevelRankReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ABNDEFIIAIK
	{
		get
		{
			return INNBAPKFEKP;
		}
		set
		{
			INNBAPKFEKP = value;
		}
	}

	[DebuggerNonUserCode]
	public string CFCHKOBDLLJ
	{
		get
		{
			return BFAPIMHKDFP;
		}
		set
		{
			BFAPIMHKDFP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LCJAPKFDELL
	{
		get
		{
			return FAAPOEHKKDF;
		}
		set
		{
			FAAPOEHKKDF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NHFCKBIMINK => ABNDEFIIAIK;

	public string HHOIIPEDMKN => CFCHKOBDLLJ;

	public string EKDFJJFFLFP => LCJAPKFDELL;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (INNBAPKFEKP != null)
		{
			num ^= ABNDEFIIAIK.GetHashCode();
		}
		if (CFCHKOBDLLJ.Length != 0)
		{
			num ^= CFCHKOBDLLJ.GetHashCode();
		}
		if (LCJAPKFDELL.Length != 0)
		{
			num ^= LCJAPKFDELL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPABPGHLFBM);
	}

	[DebuggerNonUserCode]
	public JPABPGHLFBM()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (INNBAPKFEKP == null)
				{
					INNBAPKFEKP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(INNBAPKFEKP);
				break;
			case 26u:
				CFCHKOBDLLJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				LCJAPKFDELL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPABPGHLFBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.INNBAPKFEKP != null)
		{
			if (INNBAPKFEKP == null)
			{
				INNBAPKFEKP = new JPKBLHJDOAI();
			}
			ABNDEFIIAIK.MergeFrom(FAGMGGJEEDO.ABNDEFIIAIK);
		}
		if (FAGMGGJEEDO.CFCHKOBDLLJ.Length != 0)
		{
			CFCHKOBDLLJ = FAGMGGJEEDO.CFCHKOBDLLJ;
		}
		if (FAGMGGJEEDO.LCJAPKFDELL.Length != 0)
		{
			LCJAPKFDELL = FAGMGGJEEDO.LCJAPKFDELL;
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
		if (INNBAPKFEKP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABNDEFIIAIK);
		}
		if (CFCHKOBDLLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CFCHKOBDLLJ);
		}
		if (LCJAPKFDELL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LCJAPKFDELL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (INNBAPKFEKP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ABNDEFIIAIK);
		}
		if (CFCHKOBDLLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CFCHKOBDLLJ);
		}
		if (LCJAPKFDELL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(LCJAPKFDELL);
		}
	}

	[DebuggerNonUserCode]
	public JPABPGHLFBM(JPABPGHLFBM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABNDEFIIAIK = ((FAGMGGJEEDO.INNBAPKFEKP != null) ? FAGMGGJEEDO.ABNDEFIIAIK.Clone() : null);
		BFAPIMHKDFP = FAGMGGJEEDO.BFAPIMHKDFP;
		FAAPOEHKKDF = FAGMGGJEEDO.FAAPOEHKKDF;
	}

	[DebuggerNonUserCode]
	public bool Equals(JPABPGHLFBM FAGMGGJEEDO)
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
		if (!object.Equals(ABNDEFIIAIK, FAGMGGJEEDO.ABNDEFIIAIK))
		{
			return false;
		}
		if (CFCHKOBDLLJ != FAGMGGJEEDO.CFCHKOBDLLJ)
		{
			return false;
		}
		if (LCJAPKFDELL != FAGMGGJEEDO.LCJAPKFDELL)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JPABPGHLFBM Clone()
	{
		return new JPABPGHLFBM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
