using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KALEEBNAGFK : FNJFJGIKAEC, IMessage<KALEEBNAGFK>, IMessage, IEquatable<KALEEBNAGFK>, IDeepCloneable<KALEEBNAGFK>
{
	private static readonly MessageParser<KALEEBNAGFK> MMNJJHHIGGP = new MessageParser<KALEEBNAGFK>(() => new KALEEBNAGFK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GJMGGOIGAFI = 4;

	private string NDAKMKEHOCD = "";

	public const int JAOIGEHPEBA = 5;

	private uint JCMNBBFPCEH;

	[DebuggerNonUserCode]
	public static MessageParser<KALEEBNAGFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EntryLibraryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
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
	public string NJIOALAMHLN
	{
		get
		{
			return NDAKMKEHOCD;
		}
		set
		{
			NDAKMKEHOCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BDLBHBFBKBO
	{
		get
		{
			return JCMNBBFPCEH;
		}
		set
		{
			JCMNBBFPCEH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string GGBCCJIJBPC => NJIOALAMHLN;

	public uint MMIACFKGCAG => BDLBHBFBKBO;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (NJIOALAMHLN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NJIOALAMHLN);
		}
		if (BDLBHBFBKBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDLBHBFBKBO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KALEEBNAGFK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (NJIOALAMHLN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NJIOALAMHLN);
		}
		if (BDLBHBFBKBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BDLBHBFBKBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KALEEBNAGFK FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (NJIOALAMHLN != FAGMGGJEEDO.NJIOALAMHLN)
		{
			return false;
		}
		if (BDLBHBFBKBO != FAGMGGJEEDO.BDLBHBFBKBO)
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
			case 18u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NJIOALAMHLN = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				BDLBHBFBKBO = NJLELAOLJLP.ReadUInt32();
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
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NJIOALAMHLN.Length != 0)
		{
			num ^= NJIOALAMHLN.GetHashCode();
		}
		if (BDLBHBFBKBO != 0)
		{
			num ^= BDLBHBFBKBO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KALEEBNAGFK);
	}

	[DebuggerNonUserCode]
	public KALEEBNAGFK(KALEEBNAGFK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NDAKMKEHOCD = FAGMGGJEEDO.NDAKMKEHOCD;
		JCMNBBFPCEH = FAGMGGJEEDO.JCMNBBFPCEH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KALEEBNAGFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.NJIOALAMHLN.Length != 0)
		{
			NJIOALAMHLN = FAGMGGJEEDO.NJIOALAMHLN;
		}
		if (FAGMGGJEEDO.BDLBHBFBKBO != 0)
		{
			BDLBHBFBKBO = FAGMGGJEEDO.BDLBHBFBKBO;
		}
	}

	[DebuggerNonUserCode]
	public KALEEBNAGFK Clone()
	{
		return new KALEEBNAGFK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
