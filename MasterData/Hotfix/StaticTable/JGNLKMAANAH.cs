using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JGNLKMAANAH : FNJFJGIKAEC, IMessage<JGNLKMAANAH>, IMessage, IEquatable<JGNLKMAANAH>, IDeepCloneable<JGNLKMAANAH>
{
	private static readonly MessageParser<JGNLKMAANAH> MMNJJHHIGGP = new MessageParser<JGNLKMAANAH>(() => new JGNLKMAANAH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BCLCHBPEOCK = 2;

	private JPKBLHJDOAI GLHPLMGLJEL;

	public const int JPHJBEMLCJD = 3;

	private string FNFPJOBCCOL = "";

	public const int AGDNIOKNPLO = 4;

	private string GGIMNNKFBOO = "";

	public const int HCMINNDKINK = 5;

	private string GAJBDJKBBPP = "";

	[DebuggerNonUserCode]
	public static MessageParser<JGNLKMAANAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeIngredientReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI DLADOOCHPIB
	{
		get
		{
			return GLHPLMGLJEL;
		}
		set
		{
			GLHPLMGLJEL = value;
		}
	}

	[DebuggerNonUserCode]
	public string GIGFPGOLIPK
	{
		get
		{
			return FNFPJOBCCOL;
		}
		set
		{
			FNFPJOBCCOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BABBFMCHIIC
	{
		get
		{
			return GGIMNNKFBOO;
		}
		set
		{
			GGIMNNKFBOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PDBOBGMPNJD
	{
		get
		{
			return GAJBDJKBBPP;
		}
		set
		{
			GAJBDJKBBPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI PCLNCKJKHCF => DLADOOCHPIB;

	public string ANOHIOPMODN => GIGFPGOLIPK;

	public string INAIBKPFGDB => BABBFMCHIIC;

	public string FMOLJFPHPLF => PDBOBGMPNJD;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JGNLKMAANAH Clone()
	{
		return new JGNLKMAANAH(this);
	}

	[DebuggerNonUserCode]
	public JGNLKMAANAH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GLHPLMGLJEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DLADOOCHPIB);
		}
		if (GIGFPGOLIPK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GIGFPGOLIPK);
		}
		if (BABBFMCHIIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BABBFMCHIIC);
		}
		if (PDBOBGMPNJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PDBOBGMPNJD);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JGNLKMAANAH FAGMGGJEEDO)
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
		if (!object.Equals(DLADOOCHPIB, FAGMGGJEEDO.DLADOOCHPIB))
		{
			return false;
		}
		if (GIGFPGOLIPK != FAGMGGJEEDO.GIGFPGOLIPK)
		{
			return false;
		}
		if (BABBFMCHIIC != FAGMGGJEEDO.BABBFMCHIIC)
		{
			return false;
		}
		if (PDBOBGMPNJD != FAGMGGJEEDO.PDBOBGMPNJD)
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
			case 18u:
				if (GLHPLMGLJEL == null)
				{
					GLHPLMGLJEL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GLHPLMGLJEL);
				break;
			case 26u:
				GIGFPGOLIPK = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BABBFMCHIIC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				PDBOBGMPNJD = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGNLKMAANAH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GLHPLMGLJEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLADOOCHPIB);
		}
		if (GIGFPGOLIPK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GIGFPGOLIPK);
		}
		if (BABBFMCHIIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BABBFMCHIIC);
		}
		if (PDBOBGMPNJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PDBOBGMPNJD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JGNLKMAANAH(JGNLKMAANAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DLADOOCHPIB = ((FAGMGGJEEDO.GLHPLMGLJEL != null) ? FAGMGGJEEDO.DLADOOCHPIB.Clone() : null);
		FNFPJOBCCOL = FAGMGGJEEDO.FNFPJOBCCOL;
		GGIMNNKFBOO = FAGMGGJEEDO.GGIMNNKFBOO;
		GAJBDJKBBPP = FAGMGGJEEDO.GAJBDJKBBPP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GLHPLMGLJEL != null)
		{
			num ^= DLADOOCHPIB.GetHashCode();
		}
		if (GIGFPGOLIPK.Length != 0)
		{
			num ^= GIGFPGOLIPK.GetHashCode();
		}
		if (BABBFMCHIIC.Length != 0)
		{
			num ^= BABBFMCHIIC.GetHashCode();
		}
		if (PDBOBGMPNJD.Length != 0)
		{
			num ^= PDBOBGMPNJD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGNLKMAANAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GLHPLMGLJEL != null)
		{
			if (GLHPLMGLJEL == null)
			{
				GLHPLMGLJEL = new JPKBLHJDOAI();
			}
			DLADOOCHPIB.MergeFrom(FAGMGGJEEDO.DLADOOCHPIB);
		}
		if (FAGMGGJEEDO.GIGFPGOLIPK.Length != 0)
		{
			GIGFPGOLIPK = FAGMGGJEEDO.GIGFPGOLIPK;
		}
		if (FAGMGGJEEDO.BABBFMCHIIC.Length != 0)
		{
			BABBFMCHIIC = FAGMGGJEEDO.BABBFMCHIIC;
		}
		if (FAGMGGJEEDO.PDBOBGMPNJD.Length != 0)
		{
			PDBOBGMPNJD = FAGMGGJEEDO.PDBOBGMPNJD;
		}
	}
}
