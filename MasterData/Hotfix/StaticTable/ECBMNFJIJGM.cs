using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ECBMNFJIJGM : FNJFJGIKAEC, IMessage<ECBMNFJIJGM>, IMessage, IEquatable<ECBMNFJIJGM>, IDeepCloneable<ECBMNFJIJGM>
{
	private static readonly MessageParser<ECBMNFJIJGM> MMNJJHHIGGP = new MessageParser<ECBMNFJIJGM>(() => new ECBMNFJIJGM());

	public const int DDHAGAJKEMK = 1;

	private uint EEHKGPCDJJP;

	public const int NHBAGJPNKGC = 2;

	private uint CBPIAKECMDB;

	public const int CKKJNFPOIEF = 3;

	private string DEMNKNDBLGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<ECBMNFJIJGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFurnitureTriggerReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NKADKGAMLLJ
	{
		get
		{
			return EEHKGPCDJJP;
		}
		set
		{
			EEHKGPCDJJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGLFKGMIOIB
	{
		get
		{
			return CBPIAKECMDB;
		}
		set
		{
			CBPIAKECMDB = value;
		}
	}

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint AKLAEDIDDBC => NKADKGAMLLJ;

	public uint CANDAPLNOMJ => PGLFKGMIOIB;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	[DebuggerNonUserCode]
	public ECBMNFJIJGM Clone()
	{
		return new ECBMNFJIJGM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ECBMNFJIJGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NKADKGAMLLJ != 0)
			{
				NKADKGAMLLJ = FAGMGGJEEDO.NKADKGAMLLJ;
			}
			if (FAGMGGJEEDO.PGLFKGMIOIB != 0)
			{
				PGLFKGMIOIB = FAGMGGJEEDO.PGLFKGMIOIB;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECBMNFJIJGM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NKADKGAMLLJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKADKGAMLLJ);
		}
		if (PGLFKGMIOIB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGLFKGMIOIB);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		return num;
	}

	public override long GetID()
	{
		return NKADKGAMLLJ;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ECBMNFJIJGM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ECBMNFJIJGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NKADKGAMLLJ != FAGMGGJEEDO.NKADKGAMLLJ)
		{
			return false;
		}
		if (PGLFKGMIOIB != FAGMGGJEEDO.PGLFKGMIOIB)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ECBMNFJIJGM(ECBMNFJIJGM FAGMGGJEEDO)
		: this()
	{
		EEHKGPCDJJP = FAGMGGJEEDO.EEHKGPCDJJP;
		CBPIAKECMDB = FAGMGGJEEDO.CBPIAKECMDB;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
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
				NKADKGAMLLJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PGLFKGMIOIB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NKADKGAMLLJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NKADKGAMLLJ);
		}
		if (PGLFKGMIOIB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PGLFKGMIOIB);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NKADKGAMLLJ != 0)
		{
			num ^= NKADKGAMLLJ.GetHashCode();
		}
		if (PGLFKGMIOIB != 0)
		{
			num ^= PGLFKGMIOIB.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		return num;
	}
}
