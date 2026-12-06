using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FGMHIOAJBNO : FNJFJGIKAEC, IMessage<FGMHIOAJBNO>, IMessage, IEquatable<FGMHIOAJBNO>, IDeepCloneable<FGMHIOAJBNO>
{
	private static readonly MessageParser<FGMHIOAJBNO> MMNJJHHIGGP = new MessageParser<FGMHIOAJBNO>(() => new FGMHIOAJBNO());

	public const int CCCCCKBGKHB = 1;

	private uint LAFHJIBGFCH;

	public const int HIBKJHLILPE = 2;

	private uint GMHKEPJKMIJ;

	public const int NFLEPDGKDFE = 3;

	private uint KCKPNMLDOCN;

	public const int NGDPDENNKHC = 4;

	private uint FDIBPKOOMCO;

	[DebuggerNonUserCode]
	public static MessageParser<FGMHIOAJBNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttachmentAttrbuteLibraryReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NEOJDAFLAJB
	{
		get
		{
			return LAFHJIBGFCH;
		}
		set
		{
			LAFHJIBGFCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AHJPDMPGKDO
	{
		get
		{
			return GMHKEPJKMIJ;
		}
		set
		{
			GMHKEPJKMIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGGEBFPPNDI
	{
		get
		{
			return KCKPNMLDOCN;
		}
		set
		{
			KCKPNMLDOCN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNGIEDKPHMC
	{
		get
		{
			return FDIBPKOOMCO;
		}
		set
		{
			FDIBPKOOMCO = value;
		}
	}

	public uint MOPLDHHLPAM => NEOJDAFLAJB;

	public uint OJJCJLIKPDE => AHJPDMPGKDO;

	public uint INCDKKGHIEG => NGGEBFPPNDI;

	public uint AKBIAAMCPHB => MNGIEDKPHMC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGMHIOAJBNO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEOJDAFLAJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEOJDAFLAJB);
		}
		if (AHJPDMPGKDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHJPDMPGKDO);
		}
		if (NGGEBFPPNDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGGEBFPPNDI);
		}
		if (MNGIEDKPHMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNGIEDKPHMC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEOJDAFLAJB != 0)
		{
			num ^= NEOJDAFLAJB.GetHashCode();
		}
		if (AHJPDMPGKDO != 0)
		{
			num ^= AHJPDMPGKDO.GetHashCode();
		}
		if (NGGEBFPPNDI != 0)
		{
			num ^= NGGEBFPPNDI.GetHashCode();
		}
		if (MNGIEDKPHMC != 0)
		{
			num ^= MNGIEDKPHMC.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return NEOJDAFLAJB;
	}

	[DebuggerNonUserCode]
	public FGMHIOAJBNO()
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
				NEOJDAFLAJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AHJPDMPGKDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NGGEBFPPNDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MNGIEDKPHMC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FGMHIOAJBNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEOJDAFLAJB != 0)
			{
				NEOJDAFLAJB = FAGMGGJEEDO.NEOJDAFLAJB;
			}
			if (FAGMGGJEEDO.AHJPDMPGKDO != 0)
			{
				AHJPDMPGKDO = FAGMGGJEEDO.AHJPDMPGKDO;
			}
			if (FAGMGGJEEDO.NGGEBFPPNDI != 0)
			{
				NGGEBFPPNDI = FAGMGGJEEDO.NGGEBFPPNDI;
			}
			if (FAGMGGJEEDO.MNGIEDKPHMC != 0)
			{
				MNGIEDKPHMC = FAGMGGJEEDO.MNGIEDKPHMC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FGMHIOAJBNO(FGMHIOAJBNO FAGMGGJEEDO)
		: this()
	{
		LAFHJIBGFCH = FAGMGGJEEDO.LAFHJIBGFCH;
		GMHKEPJKMIJ = FAGMGGJEEDO.GMHKEPJKMIJ;
		KCKPNMLDOCN = FAGMGGJEEDO.KCKPNMLDOCN;
		FDIBPKOOMCO = FAGMGGJEEDO.FDIBPKOOMCO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NEOJDAFLAJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEOJDAFLAJB);
		}
		if (AHJPDMPGKDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AHJPDMPGKDO);
		}
		if (NGGEBFPPNDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NGGEBFPPNDI);
		}
		if (MNGIEDKPHMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MNGIEDKPHMC);
		}
	}

	[DebuggerNonUserCode]
	public FGMHIOAJBNO Clone()
	{
		return new FGMHIOAJBNO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FGMHIOAJBNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEOJDAFLAJB != FAGMGGJEEDO.NEOJDAFLAJB)
		{
			return false;
		}
		if (AHJPDMPGKDO != FAGMGGJEEDO.AHJPDMPGKDO)
		{
			return false;
		}
		if (NGGEBFPPNDI != FAGMGGJEEDO.NGGEBFPPNDI)
		{
			return false;
		}
		if (MNGIEDKPHMC != FAGMGGJEEDO.MNGIEDKPHMC)
		{
			return false;
		}
		return true;
	}
}
