using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJGPOHIDJMA : FNJFJGIKAEC, IMessage<JJGPOHIDJMA>, IMessage, IEquatable<JJGPOHIDJMA>, IDeepCloneable<JJGPOHIDJMA>
{
	private static readonly MessageParser<JJGPOHIDJMA> MMNJJHHIGGP = new MessageParser<JJGPOHIDJMA>(() => new JJGPOHIDJMA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LFOGOKDBDEG = 2;

	private int CEGCOLPMGKA;

	public const int HIMHCIKKMFC = 3;

	private int JLEAPKHJMFE;

	public const int BFHNBAAPGFA = 4;

	private int JJOFLPKBCAM;

	public const int IEKHNEJMFNH = 5;

	private int AAGKCHDONHJ;

	public const int AJPADKPKPBI = 6;

	private static readonly FieldCodec<int> AHACAJMBJNJ = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> DPHOLFMCKHI = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<JJGPOHIDJMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopAsideReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FHCNAMLOJLL
	{
		get
		{
			return CEGCOLPMGKA;
		}
		set
		{
			CEGCOLPMGKA = value;
		}
	}

	[DebuggerNonUserCode]
	public int CBNJDGIPEPA
	{
		get
		{
			return JLEAPKHJMFE;
		}
		set
		{
			JLEAPKHJMFE = value;
		}
	}

	[DebuggerNonUserCode]
	public int HOBPBGGAJOM
	{
		get
		{
			return JJOFLPKBCAM;
		}
		set
		{
			JJOFLPKBCAM = value;
		}
	}

	[DebuggerNonUserCode]
	public int BPPIOCLGFNB
	{
		get
		{
			return AAGKCHDONHJ;
		}
		set
		{
			AAGKCHDONHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MOMEFAKPFBL => DPHOLFMCKHI;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int LGKGBADHBIH => FHCNAMLOJLL;

	public int IKAHDDDKDAN => CBNJDGIPEPA;

	public int LADPJLHACBG => HOBPBGGAJOM;

	public int BKAIIJKAAGP => BPPIOCLGFNB;

	public RepeatedField<int> IPHIGCPAMGO => MOMEFAKPFBL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FHCNAMLOJLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FHCNAMLOJLL);
		}
		if (CBNJDGIPEPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(CBNJDGIPEPA);
		}
		if (HOBPBGGAJOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(HOBPBGGAJOM);
		}
		if (BPPIOCLGFNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(BPPIOCLGFNB);
		}
		DPHOLFMCKHI.WriteTo(PIDKCNDGKEF, AHACAJMBJNJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FHCNAMLOJLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FHCNAMLOJLL);
		}
		if (CBNJDGIPEPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CBNJDGIPEPA);
		}
		if (HOBPBGGAJOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HOBPBGGAJOM);
		}
		if (BPPIOCLGFNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BPPIOCLGFNB);
		}
		return num + DPHOLFMCKHI.CalculateSize(AHACAJMBJNJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJGPOHIDJMA);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJGPOHIDJMA FAGMGGJEEDO)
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
		if (FHCNAMLOJLL != FAGMGGJEEDO.FHCNAMLOJLL)
		{
			return false;
		}
		if (CBNJDGIPEPA != FAGMGGJEEDO.CBNJDGIPEPA)
		{
			return false;
		}
		if (HOBPBGGAJOM != FAGMGGJEEDO.HOBPBGGAJOM)
		{
			return false;
		}
		if (BPPIOCLGFNB != FAGMGGJEEDO.BPPIOCLGFNB)
		{
			return false;
		}
		if (!DPHOLFMCKHI.Equals(FAGMGGJEEDO.DPHOLFMCKHI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JJGPOHIDJMA(JJGPOHIDJMA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CEGCOLPMGKA = FAGMGGJEEDO.CEGCOLPMGKA;
		JLEAPKHJMFE = FAGMGGJEEDO.JLEAPKHJMFE;
		JJOFLPKBCAM = FAGMGGJEEDO.JJOFLPKBCAM;
		AAGKCHDONHJ = FAGMGGJEEDO.AAGKCHDONHJ;
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI.Clone();
	}

	[DebuggerNonUserCode]
	public JJGPOHIDJMA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJGPOHIDJMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FHCNAMLOJLL != 0)
			{
				FHCNAMLOJLL = FAGMGGJEEDO.FHCNAMLOJLL;
			}
			if (FAGMGGJEEDO.CBNJDGIPEPA != 0)
			{
				CBNJDGIPEPA = FAGMGGJEEDO.CBNJDGIPEPA;
			}
			if (FAGMGGJEEDO.HOBPBGGAJOM != 0)
			{
				HOBPBGGAJOM = FAGMGGJEEDO.HOBPBGGAJOM;
			}
			if (FAGMGGJEEDO.BPPIOCLGFNB != 0)
			{
				BPPIOCLGFNB = FAGMGGJEEDO.BPPIOCLGFNB;
			}
			DPHOLFMCKHI.Add(FAGMGGJEEDO.DPHOLFMCKHI);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JJGPOHIDJMA Clone()
	{
		return new JJGPOHIDJMA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FHCNAMLOJLL != 0)
		{
			num ^= FHCNAMLOJLL.GetHashCode();
		}
		if (CBNJDGIPEPA != 0)
		{
			num ^= CBNJDGIPEPA.GetHashCode();
		}
		if (HOBPBGGAJOM != 0)
		{
			num ^= HOBPBGGAJOM.GetHashCode();
		}
		if (BPPIOCLGFNB != 0)
		{
			num ^= BPPIOCLGFNB.GetHashCode();
		}
		return num ^ DPHOLFMCKHI.GetHashCode();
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
				FHCNAMLOJLL = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				CBNJDGIPEPA = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				HOBPBGGAJOM = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				BPPIOCLGFNB = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
			case 50u:
				DPHOLFMCKHI.AddEntriesFrom(NJLELAOLJLP, AHACAJMBJNJ);
				break;
			}
		}
	}
}
