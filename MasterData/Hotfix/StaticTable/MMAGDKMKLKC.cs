using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MMAGDKMKLKC : FNJFJGIKAEC, IMessage<MMAGDKMKLKC>, IMessage, IEquatable<MMAGDKMKLKC>, IDeepCloneable<MMAGDKMKLKC>, OCKHJIPBLAO
{
	public struct ENINPFPBIKA(ENINPFPBIKA.KPGOMPEMLKK JDHBBKPEEGB, uint[] DPEPHAICLOO)
	{
		public enum KPGOMPEMLKK
		{
			Move,
			Stay
		}

		public uint[] PJOFGPJCPND = DPEPHAICLOO;

		public KPGOMPEMLKK HCPMOEEGGLN = JDHBBKPEEGB;
	}

	private static readonly MessageParser<MMAGDKMKLKC> MMNJJHHIGGP = new MessageParser<MMAGDKMKLKC>(() => new MMAGDKMKLKC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JAOPEAONNIN = 2;

	private string FFHBFODHDPM = "";

	public const int MDFBKBKBEFC = 3;

	private string IBEPBGPKKDO = "";

	public const int OFBJPNLLDHP = 4;

	private uint AKOMHHLPDNB;

	public const int GIMCMGBDADO = 5;

	private string NAJGFJAGDGJ = "";

	private Dictionary<uint, List<ENINPFPBIKA>> FEIPIEJPMMC;

	[DebuggerNonUserCode]
	public static MessageParser<MMAGDKMKLKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiTimelineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string KLACGDEKPDM
	{
		get
		{
			return FFHBFODHDPM;
		}
		set
		{
			FFHBFODHDPM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BNFEBFKHANB
	{
		get
		{
			return IBEPBGPKKDO;
		}
		set
		{
			IBEPBGPKKDO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = value;
		}
	}

	[DebuggerNonUserCode]
	public string BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string GBEFPBNBPAL => KLACGDEKPDM;

	public string NFLDFOOADOF => BNFEBFKHANB;

	public uint MICLJJNHJEA => OCIPEFDNGOB;

	public string OJMENHBDBCD => BEILDEGLDFI;

	public Dictionary<uint, List<ENINPFPBIKA>> EINICLIIEID
	{
		get
		{
			if (FEIPIEJPMMC == null)
			{
				IICBPLJIGEM();
			}
			return FEIPIEJPMMC;
		}
	}

	private void IICBPLJIGEM()
	{
		FEIPIEJPMMC = new Dictionary<uint, List<ENINPFPBIKA>>();
		if (string.IsNullOrEmpty(BEILDEGLDFI))
		{
			return;
		}
		string[] array = BEILDEGLDFI.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			uint key = uint.Parse(array2[0]) - 1;
			List<ENINPFPBIKA> list = new List<ENINPFPBIKA>();
			if (!string.IsNullOrEmpty(array2[1]))
			{
				string[] array3 = array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD);
				foreach (string text2 in array3)
				{
					string text3 = null;
					ENINPFPBIKA.KPGOMPEMLKK jDHBBKPEEGB;
					if (text2.DMILCPDEDKK("move("))
					{
						jDHBBKPEEGB = ENINPFPBIKA.KPGOMPEMLKK.Move;
						text3 = text2.Substring("move(".Length, text2.Length - 1 - "move(".Length);
					}
					else if (text2.DMILCPDEDKK("stay("))
					{
						jDHBBKPEEGB = ENINPFPBIKA.KPGOMPEMLKK.Stay;
						text3 = text2.Substring("stay(".Length, text2.Length - 1 - "move(".Length);
					}
					else
					{
						jDHBBKPEEGB = ENINPFPBIKA.KPGOMPEMLKK.Move;
						text3 = text2;
					}
					string[] array4 = (string.IsNullOrWhiteSpace(text3) ? Array.Empty<string>() : text3.Split(FOLNGIKNDAM.BBGAPLBKDPF));
					uint[] array5 = new uint[array4.Length];
					for (int k = 0; k < array4.Length; k++)
					{
						array5[k] = uint.Parse(array4[k]);
					}
					list.Add(new ENINPFPBIKA(jDHBBKPEEGB, array5));
				}
			}
			EINICLIIEID.Add(key, list);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KLACGDEKPDM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				BNFEBFKHANB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BEILDEGLDFI = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public MMAGDKMKLKC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KLACGDEKPDM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KLACGDEKPDM);
		}
		if (BNFEBFKHANB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BNFEBFKHANB);
		}
		if (OCIPEFDNGOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCIPEFDNGOB);
		}
		if (BEILDEGLDFI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BEILDEGLDFI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMAGDKMKLKC);
	}

	[DebuggerNonUserCode]
	public bool Equals(MMAGDKMKLKC FAGMGGJEEDO)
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
		if (KLACGDEKPDM != FAGMGGJEEDO.KLACGDEKPDM)
		{
			return false;
		}
		if (BNFEBFKHANB != FAGMGGJEEDO.BNFEBFKHANB)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
		{
			return false;
		}
		if (BEILDEGLDFI != FAGMGGJEEDO.BEILDEGLDFI)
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
		if (KLACGDEKPDM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KLACGDEKPDM);
		}
		if (BNFEBFKHANB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BNFEBFKHANB);
		}
		if (OCIPEFDNGOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OCIPEFDNGOB);
		}
		if (BEILDEGLDFI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BEILDEGLDFI);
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
	public MMAGDKMKLKC Clone()
	{
		return new MMAGDKMKLKC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MMAGDKMKLKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KLACGDEKPDM.Length != 0)
			{
				KLACGDEKPDM = FAGMGGJEEDO.KLACGDEKPDM;
			}
			if (FAGMGGJEEDO.BNFEBFKHANB.Length != 0)
			{
				BNFEBFKHANB = FAGMGGJEEDO.BNFEBFKHANB;
			}
			if (FAGMGGJEEDO.OCIPEFDNGOB != 0)
			{
				OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
			}
			if (FAGMGGJEEDO.BEILDEGLDFI.Length != 0)
			{
				BEILDEGLDFI = FAGMGGJEEDO.BEILDEGLDFI;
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
		if (KLACGDEKPDM.Length != 0)
		{
			num ^= KLACGDEKPDM.GetHashCode();
		}
		if (BNFEBFKHANB.Length != 0)
		{
			num ^= BNFEBFKHANB.GetHashCode();
		}
		if (OCIPEFDNGOB != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		if (BEILDEGLDFI.Length != 0)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MMAGDKMKLKC(MMAGDKMKLKC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FFHBFODHDPM = FAGMGGJEEDO.FFHBFODHDPM;
		IBEPBGPKKDO = FAGMGGJEEDO.IBEPBGPKKDO;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
		NAJGFJAGDGJ = FAGMGGJEEDO.NAJGFJAGDGJ;
	}
}
