using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EHPBDFIEFEO : FNJFJGIKAEC, IMessage<EHPBDFIEFEO>, IMessage, IEquatable<EHPBDFIEFEO>, IDeepCloneable<EHPBDFIEFEO>
{
	private static readonly MessageParser<EHPBDFIEFEO> MMNJJHHIGGP = new MessageParser<EHPBDFIEFEO>(() => new EHPBDFIEFEO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EGPDIPKHAAE = 2;

	private uint KLCDNJDDNBP;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int LJGMONLGCCF = 4;

	private uint NHPIBFNCMLG;

	public const int DPFDPANKCPK = 5;

	private JHCFGJPMEPJ HJBDMFEPMLA;

	[DebuggerNonUserCode]
	public static MessageParser<EHPBDFIEFEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityGachaRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HAKJIMACJMN
	{
		get
		{
			return KLCDNJDDNBP;
		}
		set
		{
			KLCDNJDDNBP = value;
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
	public uint DLOAGIMEPDF
	{
		get
		{
			return NHPIBFNCMLG;
		}
		set
		{
			NHPIBFNCMLG = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ IEJMHKIGCLA
	{
		get
		{
			return HJBDMFEPMLA;
		}
		set
		{
			HJBDMFEPMLA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JGCLALCNDOH => HAKJIMACJMN;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint COABMBEAKKN => DLOAGIMEPDF;

	public JHCFGJPMEPJ INKFIDIJJPN => IEJMHKIGCLA;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HAKJIMACJMN != 0)
		{
			num ^= HAKJIMACJMN.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DLOAGIMEPDF != 0)
		{
			num ^= DLOAGIMEPDF.GetHashCode();
		}
		if (HJBDMFEPMLA != null)
		{
			num ^= IEJMHKIGCLA.GetHashCode();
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
		if (HAKJIMACJMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HAKJIMACJMN);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (DLOAGIMEPDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DLOAGIMEPDF);
		}
		if (HJBDMFEPMLA != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(IEJMHKIGCLA);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EHPBDFIEFEO(EHPBDFIEFEO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KLCDNJDDNBP = FAGMGGJEEDO.KLCDNJDDNBP;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NHPIBFNCMLG = FAGMGGJEEDO.NHPIBFNCMLG;
		IEJMHKIGCLA = ((FAGMGGJEEDO.HJBDMFEPMLA != null) ? FAGMGGJEEDO.IEJMHKIGCLA.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(EHPBDFIEFEO FAGMGGJEEDO)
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
		if (HAKJIMACJMN != FAGMGGJEEDO.HAKJIMACJMN)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (DLOAGIMEPDF != FAGMGGJEEDO.DLOAGIMEPDF)
		{
			return false;
		}
		if (!object.Equals(IEJMHKIGCLA, FAGMGGJEEDO.IEJMHKIGCLA))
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
				HAKJIMACJMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DLOAGIMEPDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (HJBDMFEPMLA == null)
				{
					HJBDMFEPMLA = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HJBDMFEPMLA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EHPBDFIEFEO Clone()
	{
		return new EHPBDFIEFEO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EHPBDFIEFEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HAKJIMACJMN != 0)
		{
			HAKJIMACJMN = FAGMGGJEEDO.HAKJIMACJMN;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.DLOAGIMEPDF != 0)
		{
			DLOAGIMEPDF = FAGMGGJEEDO.DLOAGIMEPDF;
		}
		if (FAGMGGJEEDO.HJBDMFEPMLA != null)
		{
			if (HJBDMFEPMLA == null)
			{
				HJBDMFEPMLA = new JHCFGJPMEPJ();
			}
			IEJMHKIGCLA.MergeFrom(FAGMGGJEEDO.IEJMHKIGCLA);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHPBDFIEFEO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HAKJIMACJMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAKJIMACJMN);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DLOAGIMEPDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLOAGIMEPDF);
		}
		if (HJBDMFEPMLA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEJMHKIGCLA);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EHPBDFIEFEO()
	{
	}
}
