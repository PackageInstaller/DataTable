using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIDKHMPHPCB : FNJFJGIKAEC, IMessage<JIDKHMPHPCB>, IMessage, IEquatable<JIDKHMPHPCB>, IDeepCloneable<JIDKHMPHPCB>
{
	private static readonly MessageParser<JIDKHMPHPCB> MMNJJHHIGGP = new MessageParser<JIDKHMPHPCB>(() => new JIDKHMPHPCB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ACGNEHJCJPF = 2;

	private JPKBLHJDOAI JMLGOAAJGFP;

	public const int EDLIAIIKGOG = 3;

	private static readonly FieldCodec<uint> NIKPPHAAHDE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> IPDOABEJPKJ = new RepeatedField<uint>();

	public const int MJKOOOBKBDP = 4;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int BHCECKGNFBC = 5;

	private JPKBLHJDOAI ANHIECNPEHD;

	public const int KHJLDEGMBPK = 6;

	private JPKBLHJDOAI NONADLJIBJH;

	[DebuggerNonUserCode]
	public static MessageParser<JIDKHMPHPCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechDepartReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LNCOPPOEFLL
	{
		get
		{
			return JMLGOAAJGFP;
		}
		set
		{
			JMLGOAAJGFP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HLDFLOLAADB => IPDOABEJPKJ;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FMIPPCKDHHN
	{
		get
		{
			return ANHIECNPEHD;
		}
		set
		{
			ANHIECNPEHD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NALBOGJHKLA => LNCOPPOEFLL;

	public RepeatedField<uint> BMBDJDKOKOD => HLDFLOLAADB;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public JPKBLHJDOAI APHECONKIKF => FMIPPCKDHHN;

	public JPKBLHJDOAI HDLBLNMJEIF => IEHIOEDNFAH;

	[DebuggerNonUserCode]
	public void MergeFrom(JIDKHMPHPCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.JMLGOAAJGFP != null)
		{
			if (JMLGOAAJGFP == null)
			{
				JMLGOAAJGFP = new JPKBLHJDOAI();
			}
			LNCOPPOEFLL.MergeFrom(FAGMGGJEEDO.LNCOPPOEFLL);
		}
		IPDOABEJPKJ.Add(FAGMGGJEEDO.IPDOABEJPKJ);
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.ANHIECNPEHD != null)
		{
			if (ANHIECNPEHD == null)
			{
				ANHIECNPEHD = new JPKBLHJDOAI();
			}
			FMIPPCKDHHN.MergeFrom(FAGMGGJEEDO.FMIPPCKDHHN);
		}
		if (FAGMGGJEEDO.NONADLJIBJH != null)
		{
			if (NONADLJIBJH == null)
			{
				NONADLJIBJH = new JPKBLHJDOAI();
			}
			IEHIOEDNFAH.MergeFrom(FAGMGGJEEDO.IEHIOEDNFAH);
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
		if (JMLGOAAJGFP != null)
		{
			num ^= LNCOPPOEFLL.GetHashCode();
		}
		num ^= IPDOABEJPKJ.GetHashCode();
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (ANHIECNPEHD != null)
		{
			num ^= FMIPPCKDHHN.GetHashCode();
		}
		if (NONADLJIBJH != null)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		return num;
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
	public JIDKHMPHPCB Clone()
	{
		return new JIDKHMPHPCB(this);
	}

	[DebuggerNonUserCode]
	public JIDKHMPHPCB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JIDKHMPHPCB FAGMGGJEEDO)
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
		if (!object.Equals(LNCOPPOEFLL, FAGMGGJEEDO.LNCOPPOEFLL))
		{
			return false;
		}
		if (!IPDOABEJPKJ.Equals(FAGMGGJEEDO.IPDOABEJPKJ))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (!object.Equals(FMIPPCKDHHN, FAGMGGJEEDO.FMIPPCKDHHN))
		{
			return false;
		}
		if (!object.Equals(IEHIOEDNFAH, FAGMGGJEEDO.IEHIOEDNFAH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JMLGOAAJGFP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LNCOPPOEFLL);
		}
		IPDOABEJPKJ.WriteTo(PIDKCNDGKEF, NIKPPHAAHDE);
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (ANHIECNPEHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FMIPPCKDHHN);
		}
		if (NONADLJIBJH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(IEHIOEDNFAH);
		}
	}

	[DebuggerNonUserCode]
	public JIDKHMPHPCB(JIDKHMPHPCB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LNCOPPOEFLL = ((FAGMGGJEEDO.JMLGOAAJGFP != null) ? FAGMGGJEEDO.LNCOPPOEFLL.Clone() : null);
		IPDOABEJPKJ = FAGMGGJEEDO.IPDOABEJPKJ.Clone();
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		FMIPPCKDHHN = ((FAGMGGJEEDO.ANHIECNPEHD != null) ? FAGMGGJEEDO.FMIPPCKDHHN.Clone() : null);
		IEHIOEDNFAH = ((FAGMGGJEEDO.NONADLJIBJH != null) ? FAGMGGJEEDO.IEHIOEDNFAH.Clone() : null);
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
				if (JMLGOAAJGFP == null)
				{
					JMLGOAAJGFP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JMLGOAAJGFP);
				break;
			case 24u:
			case 26u:
				IPDOABEJPKJ.AddEntriesFrom(NJLELAOLJLP, NIKPPHAAHDE);
				break;
			case 34u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 42u:
				if (ANHIECNPEHD == null)
				{
					ANHIECNPEHD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ANHIECNPEHD);
				break;
			case 50u:
				if (NONADLJIBJH == null)
				{
					NONADLJIBJH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NONADLJIBJH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIDKHMPHPCB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JMLGOAAJGFP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNCOPPOEFLL);
		}
		num += IPDOABEJPKJ.CalculateSize(NIKPPHAAHDE);
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (ANHIECNPEHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FMIPPCKDHHN);
		}
		if (NONADLJIBJH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEHIOEDNFAH);
		}
		return num;
	}
}
