using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NNEAOFHNIFA : FNJFJGIKAEC, IMessage<NNEAOFHNIFA>, IMessage, IEquatable<NNEAOFHNIFA>, IDeepCloneable<NNEAOFHNIFA>
{
	private static readonly MessageParser<NNEAOFHNIFA> MMNJJHHIGGP = new MessageParser<NNEAOFHNIFA>(() => new NNEAOFHNIFA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GFFABINJJOO = 2;

	private uint PLBFDACJKHP;

	public const int KONLBBJILLL = 3;

	private uint NOFGHPGMGED;

	public const int KMAKAKNNBGO = 4;

	private uint KNPFAOHHINF;

	public const int LCCPONNLFDL = 5;

	private uint GGFGHKEDIDM;

	public const int DPFDPANKCPK = 6;

	private JHCFGJPMEPJ HJBDMFEPMLA;

	[DebuggerNonUserCode]
	public static MessageParser<NNEAOFHNIFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeCustomerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DIEHIJGCDJD
	{
		get
		{
			return PLBFDACJKHP;
		}
		set
		{
			PLBFDACJKHP = value;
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

	[DebuggerNonUserCode]
	public uint NHEFOGMFOAM
	{
		get
		{
			return KNPFAOHHINF;
		}
		set
		{
			KNPFAOHHINF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJANDAKLMFD
	{
		get
		{
			return GGFGHKEDIDM;
		}
		set
		{
			GGFGHKEDIDM = value;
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

	public uint LNOPKIOKCKE => DIEHIJGCDJD;

	public uint OBLCBPDOBOI => OMAPAFHFMIK;

	public uint BJOBIOMLHOD => NHEFOGMFOAM;

	public uint LNDDNIDDPND => PJANDAKLMFD;

	public JHCFGJPMEPJ INKFIDIJJPN => IEJMHKIGCLA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DIEHIJGCDJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DIEHIJGCDJD);
		}
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
		if (NHEFOGMFOAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NHEFOGMFOAM);
		}
		if (PJANDAKLMFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PJANDAKLMFD);
		}
		if (HJBDMFEPMLA != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(IEJMHKIGCLA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NNEAOFHNIFA FAGMGGJEEDO)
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
		if (DIEHIJGCDJD != FAGMGGJEEDO.DIEHIJGCDJD)
		{
			return false;
		}
		if (OMAPAFHFMIK != FAGMGGJEEDO.OMAPAFHFMIK)
		{
			return false;
		}
		if (NHEFOGMFOAM != FAGMGGJEEDO.NHEFOGMFOAM)
		{
			return false;
		}
		if (PJANDAKLMFD != FAGMGGJEEDO.PJANDAKLMFD)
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
				DIEHIJGCDJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMAPAFHFMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NHEFOGMFOAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PJANDAKLMFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (HJBDMFEPMLA == null)
				{
					HJBDMFEPMLA = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HJBDMFEPMLA);
				break;
			}
		}
	}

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
		if (DIEHIJGCDJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIEHIJGCDJD);
		}
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		if (NHEFOGMFOAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHEFOGMFOAM);
		}
		if (PJANDAKLMFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJANDAKLMFD);
		}
		if (HJBDMFEPMLA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEJMHKIGCLA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NNEAOFHNIFA(NNEAOFHNIFA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PLBFDACJKHP = FAGMGGJEEDO.PLBFDACJKHP;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
		KNPFAOHHINF = FAGMGGJEEDO.KNPFAOHHINF;
		GGFGHKEDIDM = FAGMGGJEEDO.GGFGHKEDIDM;
		IEJMHKIGCLA = ((FAGMGGJEEDO.HJBDMFEPMLA != null) ? FAGMGGJEEDO.IEJMHKIGCLA.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DIEHIJGCDJD != 0)
		{
			num ^= DIEHIJGCDJD.GetHashCode();
		}
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		if (NHEFOGMFOAM != 0)
		{
			num ^= NHEFOGMFOAM.GetHashCode();
		}
		if (PJANDAKLMFD != 0)
		{
			num ^= PJANDAKLMFD.GetHashCode();
		}
		if (HJBDMFEPMLA != null)
		{
			num ^= IEJMHKIGCLA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NNEAOFHNIFA Clone()
	{
		return new NNEAOFHNIFA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NNEAOFHNIFA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DIEHIJGCDJD != 0)
		{
			DIEHIJGCDJD = FAGMGGJEEDO.DIEHIJGCDJD;
		}
		if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
		{
			OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
		}
		if (FAGMGGJEEDO.NHEFOGMFOAM != 0)
		{
			NHEFOGMFOAM = FAGMGGJEEDO.NHEFOGMFOAM;
		}
		if (FAGMGGJEEDO.PJANDAKLMFD != 0)
		{
			PJANDAKLMFD = FAGMGGJEEDO.PJANDAKLMFD;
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
		return Equals(FAGMGGJEEDO as NNEAOFHNIFA);
	}

	[DebuggerNonUserCode]
	public NNEAOFHNIFA()
	{
	}
}
