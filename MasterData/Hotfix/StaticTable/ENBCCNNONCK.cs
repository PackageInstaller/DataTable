using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ENBCCNNONCK : FNJFJGIKAEC, IMessage<ENBCCNNONCK>, IMessage, IEquatable<ENBCCNNONCK>, IDeepCloneable<ENBCCNNONCK>
{
	private static readonly MessageParser<ENBCCNNONCK> MMNJJHHIGGP = new MessageParser<ENBCCNNONCK>(() => new ENBCCNNONCK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int LHGPHGCBADB = 3;

	private uint JOOJFPNGENP;

	public const int DLIDOPPJGDH = 4;

	private uint HCBJODBMHIK;

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int DNHEOFJCDJP = 6;

	private string NAODNDHCEPG = "";

	[DebuggerNonUserCode]
	public static MessageParser<ENBCCNNONCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspDanmuReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LHDBHFGNLEJ
	{
		get
		{
			return JOOJFPNGENP;
		}
		set
		{
			JOOJFPNGENP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = value;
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
	public string HPANCBIGIHK
	{
		get
		{
			return NAODNDHCEPG;
		}
		set
		{
			NAODNDHCEPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint PEHPKKFOKGN => LHDBHFGNLEJ;

	public uint BLBAOLKJKLI => DDFILLABJKL;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string HIJLBDBFLMI => HPANCBIGIHK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ENBCCNNONCK(ENBCCNNONCK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		NAODNDHCEPG = FAGMGGJEEDO.NAODNDHCEPG;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENBCCNNONCK);
	}

	[DebuggerNonUserCode]
	public bool Equals(ENBCCNNONCK FAGMGGJEEDO)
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
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (HPANCBIGIHK != FAGMGGJEEDO.HPANCBIGIHK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENBCCNNONCK FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
		{
			LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
		}
		if (FAGMGGJEEDO.DDFILLABJKL != 0)
		{
			DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.HPANCBIGIHK.Length != 0)
		{
			HPANCBIGIHK = FAGMGGJEEDO.HPANCBIGIHK;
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
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
		if (DDFILLABJKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DDFILLABJKL);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (HPANCBIGIHK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(HPANCBIGIHK);
		}
	}

	[DebuggerNonUserCode]
	public ENBCCNNONCK()
	{
	}

	[DebuggerNonUserCode]
	public ENBCCNNONCK Clone()
	{
		return new ENBCCNNONCK(this);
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
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DDFILLABJKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 50u:
				HPANCBIGIHK = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		if (DDFILLABJKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDFILLABJKL);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (HPANCBIGIHK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HPANCBIGIHK);
		}
		return num;
	}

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
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		if (DDFILLABJKL != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (HPANCBIGIHK.Length != 0)
		{
			num ^= HPANCBIGIHK.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
