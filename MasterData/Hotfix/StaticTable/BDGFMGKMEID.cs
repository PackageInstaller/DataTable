using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BDGFMGKMEID : FNJFJGIKAEC, IMessage<BDGFMGKMEID>, IMessage, IEquatable<BDGFMGKMEID>, IDeepCloneable<BDGFMGKMEID>
{
	private static readonly MessageParser<BDGFMGKMEID> MMNJJHHIGGP = new MessageParser<BDGFMGKMEID>(() => new BDGFMGKMEID());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LIAENAIKLMP = 2;

	private string EBKOAEEKBIM = "";

	public const int PNOJLPJFLIB = 3;

	private string PMEONDAGBHE = "";

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int GGKFBHKANLA = 5;

	private uint ANIGEPFCIAD;

	public const int JJLMDDNPIKG = 6;

	private uint IGPBMCCLFOI;

	public const int ANGBBDKCHBG = 7;

	private string DNNOMFEMBLD = "";

	[DebuggerNonUserCode]
	public static MessageParser<BDGFMGKMEID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NAMLFGPIBPA
	{
		get
		{
			return EBKOAEEKBIM;
		}
		set
		{
			EBKOAEEKBIM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AICEIHLMAOO
	{
		get
		{
			return PMEONDAGBHE;
		}
		set
		{
			PMEONDAGBHE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHJJHABHLIL
	{
		get
		{
			return IGPBMCCLFOI;
		}
		set
		{
			IGPBMCCLFOI = value;
		}
	}

	[DebuggerNonUserCode]
	public string JENGONLLMDN
	{
		get
		{
			return DNNOMFEMBLD;
		}
		set
		{
			DNNOMFEMBLD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string ILKIEMINLIB => NAMLFGPIBPA;

	public string ALCOMIMMAJM => AICEIHLMAOO;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint MGECHKNIMJO => BHJJHABHLIL;

	public string FEMLEAMMCEG => JENGONLLMDN;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BDGFMGKMEID()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NAMLFGPIBPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NAMLFGPIBPA);
		}
		if (AICEIHLMAOO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AICEIHLMAOO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (BHJJHABHLIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHJJHABHLIL);
		}
		if (JENGONLLMDN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JENGONLLMDN);
		}
		return num;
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
				NAMLFGPIBPA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				AICEIHLMAOO = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BHJJHABHLIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				JENGONLLMDN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BDGFMGKMEID Clone()
	{
		return new BDGFMGKMEID(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NAMLFGPIBPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NAMLFGPIBPA);
		}
		if (AICEIHLMAOO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AICEIHLMAOO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (BHJJHABHLIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BHJJHABHLIL);
		}
		if (JENGONLLMDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JENGONLLMDN);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDGFMGKMEID);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NAMLFGPIBPA.Length != 0)
		{
			num ^= NAMLFGPIBPA.GetHashCode();
		}
		if (AICEIHLMAOO.Length != 0)
		{
			num ^= AICEIHLMAOO.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (BHJJHABHLIL != 0)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (JENGONLLMDN.Length != 0)
		{
			num ^= JENGONLLMDN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BDGFMGKMEID(BDGFMGKMEID FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EBKOAEEKBIM = FAGMGGJEEDO.EBKOAEEKBIM;
		PMEONDAGBHE = FAGMGGJEEDO.PMEONDAGBHE;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		DNNOMFEMBLD = FAGMGGJEEDO.DNNOMFEMBLD;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDGFMGKMEID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NAMLFGPIBPA.Length != 0)
			{
				NAMLFGPIBPA = FAGMGGJEEDO.NAMLFGPIBPA;
			}
			if (FAGMGGJEEDO.AICEIHLMAOO.Length != 0)
			{
				AICEIHLMAOO = FAGMGGJEEDO.AICEIHLMAOO;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.BHJJHABHLIL != 0)
			{
				BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
			}
			if (FAGMGGJEEDO.JENGONLLMDN.Length != 0)
			{
				JENGONLLMDN = FAGMGGJEEDO.JENGONLLMDN;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BDGFMGKMEID FAGMGGJEEDO)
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
		if (NAMLFGPIBPA != FAGMGGJEEDO.NAMLFGPIBPA)
		{
			return false;
		}
		if (AICEIHLMAOO != FAGMGGJEEDO.AICEIHLMAOO)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (JENGONLLMDN != FAGMGGJEEDO.JENGONLLMDN)
		{
			return false;
		}
		return true;
	}
}
