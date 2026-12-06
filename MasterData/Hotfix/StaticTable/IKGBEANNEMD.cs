using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IKGBEANNEMD : FNJFJGIKAEC, IMessage<IKGBEANNEMD>, IMessage, IEquatable<IKGBEANNEMD>, IDeepCloneable<IKGBEANNEMD>
{
	private static readonly MessageParser<IKGBEANNEMD> MMNJJHHIGGP = new MessageParser<IKGBEANNEMD>(() => new IKGBEANNEMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GLGGBJGIKME = 2;

	private JPKBLHJDOAI GJNBFPHEIFC;

	public const int EOGKKOLBPDK = 3;

	private string JOHCOENLJLP = "";

	[DebuggerNonUserCode]
	public static MessageParser<IKGBEANNEMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapPinIconReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI PHKKOOMJEGL
	{
		get
		{
			return GJNBFPHEIFC;
		}
		set
		{
			GJNBFPHEIFC = value;
		}
	}

	[DebuggerNonUserCode]
	public string KEILGAKEFCM
	{
		get
		{
			return JOHCOENLJLP;
		}
		set
		{
			JOHCOENLJLP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI MFNHMPNOLAG => PHKKOOMJEGL;

	public string NOKBAEAGAHG => KEILGAKEFCM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GJNBFPHEIFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PHKKOOMJEGL);
		}
		if (KEILGAKEFCM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KEILGAKEFCM);
		}
	}

	[DebuggerNonUserCode]
	public IKGBEANNEMD Clone()
	{
		return new IKGBEANNEMD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKGBEANNEMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GJNBFPHEIFC != null)
		{
			if (GJNBFPHEIFC == null)
			{
				GJNBFPHEIFC = new JPKBLHJDOAI();
			}
			PHKKOOMJEGL.MergeFrom(FAGMGGJEEDO.PHKKOOMJEGL);
		}
		if (FAGMGGJEEDO.KEILGAKEFCM.Length != 0)
		{
			KEILGAKEFCM = FAGMGGJEEDO.KEILGAKEFCM;
		}
	}

	[DebuggerNonUserCode]
	public IKGBEANNEMD(IKGBEANNEMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PHKKOOMJEGL = ((FAGMGGJEEDO.GJNBFPHEIFC != null) ? FAGMGGJEEDO.PHKKOOMJEGL.Clone() : null);
		JOHCOENLJLP = FAGMGGJEEDO.JOHCOENLJLP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IKGBEANNEMD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKGBEANNEMD);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(IKGBEANNEMD FAGMGGJEEDO)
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
		if (!object.Equals(PHKKOOMJEGL, FAGMGGJEEDO.PHKKOOMJEGL))
		{
			return false;
		}
		if (KEILGAKEFCM != FAGMGGJEEDO.KEILGAKEFCM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GJNBFPHEIFC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PHKKOOMJEGL);
		}
		if (KEILGAKEFCM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEILGAKEFCM);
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
				if (GJNBFPHEIFC == null)
				{
					GJNBFPHEIFC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GJNBFPHEIFC);
				break;
			case 26u:
				KEILGAKEFCM = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (GJNBFPHEIFC != null)
		{
			num ^= PHKKOOMJEGL.GetHashCode();
		}
		if (KEILGAKEFCM.Length != 0)
		{
			num ^= KEILGAKEFCM.GetHashCode();
		}
		return num;
	}
}
