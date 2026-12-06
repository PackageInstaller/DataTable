using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ELNKOHHDJII : FNJFJGIKAEC, IMessage<ELNKOHHDJII>, IMessage, IEquatable<ELNKOHHDJII>, IDeepCloneable<ELNKOHHDJII>
{
	private static readonly MessageParser<ELNKOHHDJII> MMNJJHHIGGP = new MessageParser<ELNKOHHDJII>(() => new ELNKOHHDJII());

	public const int ANMHDHEOICH = 1;

	private uint LACDDELCCFI;

	public const int CAJGLKKHDML = 2;

	private uint BGFGBHLGICN;

	public const int NHKMFMMMEAF = 3;

	private static readonly FieldCodec<uint> OIHDDPJMNGN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KDCKFKOKCBI = new RepeatedField<uint>();

	public const int DFPOHCEMPHL = 4;

	private uint IKKOELLJELJ;

	public const int IFEDIEHFMCO = 5;

	private JPKBLHJDOAI IJPFIFPFLAH;

	[DebuggerNonUserCode]
	public static MessageParser<ELNKOHHDJII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PazzleMissionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FGCEIMGPMMK
	{
		get
		{
			return BGFGBHLGICN;
		}
		set
		{
			BGFGBHLGICN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LFDIBLKCBNJ => KDCKFKOKCBI;

	[DebuggerNonUserCode]
	public uint PPENAMBEDPK
	{
		get
		{
			return IKKOELLJELJ;
		}
		set
		{
			IKKOELLJELJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CGEPCHNCGHL
	{
		get
		{
			return IJPFIFPFLAH;
		}
		set
		{
			IJPFIFPFLAH = value;
		}
	}

	public uint EHONGMEIAIK => PHFCPKNENHD;

	public uint IHHCGFHDAOF => FGCEIMGPMMK;

	public RepeatedField<uint> PFDFBLLGMIF => LFDIBLKCBNJ;

	public uint KAPIMGHLKFL => PPENAMBEDPK;

	public JPKBLHJDOAI KPFGHFMGOMD => CGEPCHNCGHL;

	[DebuggerNonUserCode]
	public ELNKOHHDJII Clone()
	{
		return new ELNKOHHDJII(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (FGCEIMGPMMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FGCEIMGPMMK);
		}
		KDCKFKOKCBI.WriteTo(PIDKCNDGKEF, OIHDDPJMNGN);
		if (PPENAMBEDPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PPENAMBEDPK);
		}
		if (IJPFIFPFLAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CGEPCHNCGHL);
		}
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
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FGCEIMGPMMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				KDCKFKOKCBI.AddEntriesFrom(NJLELAOLJLP, OIHDDPJMNGN);
				break;
			case 32u:
				PPENAMBEDPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (IJPFIFPFLAH == null)
				{
					IJPFIFPFLAH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IJPFIFPFLAH);
				break;
			}
		}
	}

	public override long GetID()
	{
		return PHFCPKNENHD;
	}

	[DebuggerNonUserCode]
	public ELNKOHHDJII(ELNKOHHDJII FAGMGGJEEDO)
		: this()
	{
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		BGFGBHLGICN = FAGMGGJEEDO.BGFGBHLGICN;
		KDCKFKOKCBI = FAGMGGJEEDO.KDCKFKOKCBI.Clone();
		IKKOELLJELJ = FAGMGGJEEDO.IKKOELLJELJ;
		CGEPCHNCGHL = ((FAGMGGJEEDO.IJPFIFPFLAH != null) ? FAGMGGJEEDO.CGEPCHNCGHL.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (FGCEIMGPMMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGCEIMGPMMK);
		}
		num += KDCKFKOKCBI.CalculateSize(OIHDDPJMNGN);
		if (PPENAMBEDPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPENAMBEDPK);
		}
		if (IJPFIFPFLAH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CGEPCHNCGHL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELNKOHHDJII);
	}

	[DebuggerNonUserCode]
	public bool Equals(ELNKOHHDJII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (FGCEIMGPMMK != FAGMGGJEEDO.FGCEIMGPMMK)
		{
			return false;
		}
		if (!KDCKFKOKCBI.Equals(FAGMGGJEEDO.KDCKFKOKCBI))
		{
			return false;
		}
		if (PPENAMBEDPK != FAGMGGJEEDO.PPENAMBEDPK)
		{
			return false;
		}
		if (!object.Equals(CGEPCHNCGHL, FAGMGGJEEDO.CGEPCHNCGHL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ELNKOHHDJII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PHFCPKNENHD != 0)
		{
			PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
		}
		if (FAGMGGJEEDO.FGCEIMGPMMK != 0)
		{
			FGCEIMGPMMK = FAGMGGJEEDO.FGCEIMGPMMK;
		}
		KDCKFKOKCBI.Add(FAGMGGJEEDO.KDCKFKOKCBI);
		if (FAGMGGJEEDO.PPENAMBEDPK != 0)
		{
			PPENAMBEDPK = FAGMGGJEEDO.PPENAMBEDPK;
		}
		if (FAGMGGJEEDO.IJPFIFPFLAH != null)
		{
			if (IJPFIFPFLAH == null)
			{
				IJPFIFPFLAH = new JPKBLHJDOAI();
			}
			CGEPCHNCGHL.MergeFrom(FAGMGGJEEDO.CGEPCHNCGHL);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (FGCEIMGPMMK != 0)
		{
			num ^= FGCEIMGPMMK.GetHashCode();
		}
		num ^= KDCKFKOKCBI.GetHashCode();
		if (PPENAMBEDPK != 0)
		{
			num ^= PPENAMBEDPK.GetHashCode();
		}
		if (IJPFIFPFLAH != null)
		{
			num ^= CGEPCHNCGHL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ELNKOHHDJII()
	{
	}
}
