using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CEKPGDENBDN : FNJFJGIKAEC, IMessage<CEKPGDENBDN>, IMessage, IEquatable<CEKPGDENBDN>, IDeepCloneable<CEKPGDENBDN>
{
	private static readonly MessageParser<CEKPGDENBDN> MMNJJHHIGGP = new MessageParser<CEKPGDENBDN>(() => new CEKPGDENBDN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFCLMABCHHB = 2;

	private uint GLFCJHNHMDG;

	public const int NGOKHJKGGKG = 3;

	private string OHIGJCMBPID = "";

	public const int BHIDLDJICNP = 4;

	private JPKBLHJDOAI ILHFJLKEPAD;

	public const int KGDDMJMMBNB = 5;

	private JPKBLHJDOAI IBGEMKNHCPA;

	public const int PFOMKEOOAJD = 6;

	private uint KCOBGCMHKBC;

	[DebuggerNonUserCode]
	public static MessageParser<CEKPGDENBDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpineReactionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DFDGMMHKHGI
	{
		get
		{
			return GLFCJHNHMDG;
		}
		set
		{
			GLFCJHNHMDG = value;
		}
	}

	[DebuggerNonUserCode]
	public string EGDDDCFCMDC
	{
		get
		{
			return OHIGJCMBPID;
		}
		set
		{
			OHIGJCMBPID = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PDOMEFEJNJJ
	{
		get
		{
			return ILHFJLKEPAD;
		}
		set
		{
			ILHFJLKEPAD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KPCIPFMNKDG
	{
		get
		{
			return IBGEMKNHCPA;
		}
		set
		{
			IBGEMKNHCPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INMIDMPEBPE
	{
		get
		{
			return KCOBGCMHKBC;
		}
		set
		{
			KCOBGCMHKBC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BGKLMAGPOJP => DFDGMMHKHGI;

	public string HLOEDAGAFCJ => EGDDDCFCMDC;

	public JPKBLHJDOAI ACLMDDNGJMK => PDOMEFEJNJJ;

	public JPKBLHJDOAI HHMOPNJJFGP => KPCIPFMNKDG;

	public uint OMHDIAKOOJC => INMIDMPEBPE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DFDGMMHKHGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFDGMMHKHGI);
		}
		if (EGDDDCFCMDC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EGDDDCFCMDC);
		}
		if (ILHFJLKEPAD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PDOMEFEJNJJ);
		}
		if (IBGEMKNHCPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KPCIPFMNKDG);
		}
		if (INMIDMPEBPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INMIDMPEBPE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEKPGDENBDN);
	}

	[DebuggerNonUserCode]
	public CEKPGDENBDN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CEKPGDENBDN(CEKPGDENBDN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GLFCJHNHMDG = FAGMGGJEEDO.GLFCJHNHMDG;
		OHIGJCMBPID = FAGMGGJEEDO.OHIGJCMBPID;
		PDOMEFEJNJJ = ((FAGMGGJEEDO.ILHFJLKEPAD != null) ? FAGMGGJEEDO.PDOMEFEJNJJ.Clone() : null);
		KPCIPFMNKDG = ((FAGMGGJEEDO.IBGEMKNHCPA != null) ? FAGMGGJEEDO.KPCIPFMNKDG.Clone() : null);
		KCOBGCMHKBC = FAGMGGJEEDO.KCOBGCMHKBC;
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
				DFDGMMHKHGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				EGDDDCFCMDC = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (ILHFJLKEPAD == null)
				{
					ILHFJLKEPAD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ILHFJLKEPAD);
				break;
			case 42u:
				if (IBGEMKNHCPA == null)
				{
					IBGEMKNHCPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IBGEMKNHCPA);
				break;
			case 48u:
				INMIDMPEBPE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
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
		if (DFDGMMHKHGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DFDGMMHKHGI);
		}
		if (EGDDDCFCMDC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(EGDDDCFCMDC);
		}
		if (ILHFJLKEPAD != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PDOMEFEJNJJ);
		}
		if (IBGEMKNHCPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KPCIPFMNKDG);
		}
		if (INMIDMPEBPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(INMIDMPEBPE);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CEKPGDENBDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DFDGMMHKHGI != 0)
		{
			DFDGMMHKHGI = FAGMGGJEEDO.DFDGMMHKHGI;
		}
		if (FAGMGGJEEDO.EGDDDCFCMDC.Length != 0)
		{
			EGDDDCFCMDC = FAGMGGJEEDO.EGDDDCFCMDC;
		}
		if (FAGMGGJEEDO.ILHFJLKEPAD != null)
		{
			if (ILHFJLKEPAD == null)
			{
				ILHFJLKEPAD = new JPKBLHJDOAI();
			}
			PDOMEFEJNJJ.MergeFrom(FAGMGGJEEDO.PDOMEFEJNJJ);
		}
		if (FAGMGGJEEDO.IBGEMKNHCPA != null)
		{
			if (IBGEMKNHCPA == null)
			{
				IBGEMKNHCPA = new JPKBLHJDOAI();
			}
			KPCIPFMNKDG.MergeFrom(FAGMGGJEEDO.KPCIPFMNKDG);
		}
		if (FAGMGGJEEDO.INMIDMPEBPE != 0)
		{
			INMIDMPEBPE = FAGMGGJEEDO.INMIDMPEBPE;
		}
	}

	[DebuggerNonUserCode]
	public CEKPGDENBDN Clone()
	{
		return new CEKPGDENBDN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CEKPGDENBDN FAGMGGJEEDO)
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
		if (DFDGMMHKHGI != FAGMGGJEEDO.DFDGMMHKHGI)
		{
			return false;
		}
		if (EGDDDCFCMDC != FAGMGGJEEDO.EGDDDCFCMDC)
		{
			return false;
		}
		if (!object.Equals(PDOMEFEJNJJ, FAGMGGJEEDO.PDOMEFEJNJJ))
		{
			return false;
		}
		if (!object.Equals(KPCIPFMNKDG, FAGMGGJEEDO.KPCIPFMNKDG))
		{
			return false;
		}
		if (INMIDMPEBPE != FAGMGGJEEDO.INMIDMPEBPE)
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
		if (DFDGMMHKHGI != 0)
		{
			num ^= DFDGMMHKHGI.GetHashCode();
		}
		if (EGDDDCFCMDC.Length != 0)
		{
			num ^= EGDDDCFCMDC.GetHashCode();
		}
		if (ILHFJLKEPAD != null)
		{
			num ^= PDOMEFEJNJJ.GetHashCode();
		}
		if (IBGEMKNHCPA != null)
		{
			num ^= KPCIPFMNKDG.GetHashCode();
		}
		if (INMIDMPEBPE != 0)
		{
			num ^= INMIDMPEBPE.GetHashCode();
		}
		return num;
	}
}
