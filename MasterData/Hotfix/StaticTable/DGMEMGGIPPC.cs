using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DGMEMGGIPPC : FNJFJGIKAEC, IMessage<DGMEMGGIPPC>, IMessage, IEquatable<DGMEMGGIPPC>, IDeepCloneable<DGMEMGGIPPC>
{
	private static readonly MessageParser<DGMEMGGIPPC> MMNJJHHIGGP = new MessageParser<DGMEMGGIPPC>(() => new DGMEMGGIPPC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int KFDMBOGKPAG = 3;

	private uint FLBKMPHKMMK;

	public const int HFGMLKOLGNL = 4;

	private JHCFGJPMEPJ CKEDEAKGGJD;

	[DebuggerNonUserCode]
	public static MessageParser<DGMEMGGIPPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunGradeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCIDOHDCKOC
	{
		get
		{
			return FLBKMPHKMMK;
		}
		set
		{
			FLBKMPHKMMK = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ HNDEBKAJPCE
	{
		get
		{
			return CKEDEAKGGJD;
		}
		set
		{
			CKEDEAKGGJD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint HBAJGBJBAAD => OCIDOHDCKOC;

	public JHCFGJPMEPJ LFBJLGIOOEE => HNDEBKAJPCE;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (OCIDOHDCKOC != 0)
		{
			num ^= OCIDOHDCKOC.GetHashCode();
		}
		if (CKEDEAKGGJD != null)
		{
			num ^= HNDEBKAJPCE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGMEMGGIPPC);
	}

	[DebuggerNonUserCode]
	public DGMEMGGIPPC(DGMEMGGIPPC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK;
		HNDEBKAJPCE = ((FAGMGGJEEDO.CKEDEAKGGJD != null) ? FAGMGGJEEDO.HNDEBKAJPCE.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (OCIDOHDCKOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIDOHDCKOC);
		}
		if (CKEDEAKGGJD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HNDEBKAJPCE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DGMEMGGIPPC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DGMEMGGIPPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.OCIDOHDCKOC != 0)
		{
			OCIDOHDCKOC = FAGMGGJEEDO.OCIDOHDCKOC;
		}
		if (FAGMGGJEEDO.CKEDEAKGGJD != null)
		{
			if (CKEDEAKGGJD == null)
			{
				CKEDEAKGGJD = new JHCFGJPMEPJ();
			}
			HNDEBKAJPCE.MergeFrom(FAGMGGJEEDO.HNDEBKAJPCE);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DGMEMGGIPPC Clone()
	{
		return new DGMEMGGIPPC(this);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OCIDOHDCKOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (CKEDEAKGGJD == null)
				{
					CKEDEAKGGJD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CKEDEAKGGJD);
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OCIDOHDCKOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OCIDOHDCKOC);
		}
		if (CKEDEAKGGJD != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HNDEBKAJPCE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(DGMEMGGIPPC FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (OCIDOHDCKOC != FAGMGGJEEDO.OCIDOHDCKOC)
		{
			return false;
		}
		if (!object.Equals(HNDEBKAJPCE, FAGMGGJEEDO.HNDEBKAJPCE))
		{
			return false;
		}
		return true;
	}
}
