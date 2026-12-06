using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OOMOBGJKCAK : IMessage<OOMOBGJKCAK>, IMessage, IEquatable<OOMOBGJKCAK>, IDeepCloneable<OOMOBGJKCAK>, IBufferMessage
{
	private static readonly MessageParser<OOMOBGJKCAK> MMNJJHHIGGP = new MessageParser<OOMOBGJKCAK>(() => new OOMOBGJKCAK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int NCINFPFKICI = 3;

	private BNDOBNBJFBP JIOBJNKOKNA;

	public const int ODIEHIADGMA = 4;

	private uint EAKBONDPAIC;

	public const int FDKHLMIMDFN = 5;

	private uint KNMOEHPGIFE;

	public const int BJLAFDNCFGI = 6;

	private uint EHGHHLGFBLJ;

	public const int APNCDDLHAGN = 7;

	private uint NEPEOCCLFNL;

	public const int PDNCFHFHLNN = 8;

	private uint KFKFPLKEGOJ;

	public const int KAPDIFDMEBG = 9;

	private bool HAHLOIDEINL;

	public const int EDGIIHGEAJM = 10;

	private uint GOIPBNAANLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OOMOBGJKCAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(49);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNDOBNBJFBP BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CAPFJNDIMAF
	{
		get
		{
			return EAKBONDPAIC;
		}
		set
		{
			EAKBONDPAIC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NCGOIDLJLCP
	{
		get
		{
			return EHGHHLGFBLJ;
		}
		set
		{
			EHGHHLGFBLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IGFIDLFBLAA
	{
		get
		{
			return NEPEOCCLFNL;
		}
		set
		{
			NEPEOCCLFNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEEGAOKKMNE
	{
		get
		{
			return KFKFPLKEGOJ;
		}
		set
		{
			KFKFPLKEGOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KBKONLNFHJL
	{
		get
		{
			return HAHLOIDEINL;
		}
		set
		{
			HAHLOIDEINL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JOFKNGNECLE
	{
		get
		{
			return GOIPBNAANLL;
		}
		set
		{
			GOIPBNAANLL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (JIOBJNKOKNA == null)
				{
					BMPKMJAHGJB = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
				break;
			case 32u:
				CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NCGOIDLJLCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IGFIDLFBLAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IEEGAOKKMNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KBKONLNFHJL = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				JOFKNGNECLE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOMOBGJKCAK Clone()
	{
		return new OOMOBGJKCAK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOMOBGJKCAK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (JIOBJNKOKNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
		}
		if (CAPFJNDIMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (NCGOIDLJLCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCGOIDLJLCP);
		}
		if (IGFIDLFBLAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGFIDLFBLAA);
		}
		if (IEEGAOKKMNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEEGAOKKMNE);
		}
		if (KBKONLNFHJL)
		{
			num += 2;
		}
		if (JOFKNGNECLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKNGNECLE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OOMOBGJKCAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.JIOBJNKOKNA != null)
		{
			if (JIOBJNKOKNA == null)
			{
				BMPKMJAHGJB = new BNDOBNBJFBP();
			}
			BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
		}
		if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
		{
			CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.NCGOIDLJLCP != 0)
		{
			NCGOIDLJLCP = FAGMGGJEEDO.NCGOIDLJLCP;
		}
		if (FAGMGGJEEDO.IGFIDLFBLAA != 0)
		{
			IGFIDLFBLAA = FAGMGGJEEDO.IGFIDLFBLAA;
		}
		if (FAGMGGJEEDO.IEEGAOKKMNE != 0)
		{
			IEEGAOKKMNE = FAGMGGJEEDO.IEEGAOKKMNE;
		}
		if (FAGMGGJEEDO.KBKONLNFHJL)
		{
			KBKONLNFHJL = FAGMGGJEEDO.KBKONLNFHJL;
		}
		if (FAGMGGJEEDO.JOFKNGNECLE != 0)
		{
			JOFKNGNECLE = FAGMGGJEEDO.JOFKNGNECLE;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (JIOBJNKOKNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
		}
		if (CAPFJNDIMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NCGOIDLJLCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NCGOIDLJLCP);
		}
		if (IGFIDLFBLAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IGFIDLFBLAA);
		}
		if (IEEGAOKKMNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IEEGAOKKMNE);
		}
		if (KBKONLNFHJL)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(KBKONLNFHJL);
		}
		if (JOFKNGNECLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JOFKNGNECLE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (JIOBJNKOKNA != null)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (CAPFJNDIMAF != 0)
		{
			num ^= CAPFJNDIMAF.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (NCGOIDLJLCP != 0)
		{
			num ^= NCGOIDLJLCP.GetHashCode();
		}
		if (IGFIDLFBLAA != 0)
		{
			num ^= IGFIDLFBLAA.GetHashCode();
		}
		if (IEEGAOKKMNE != 0)
		{
			num ^= IEEGAOKKMNE.GetHashCode();
		}
		if (KBKONLNFHJL)
		{
			num ^= KBKONLNFHJL.GetHashCode();
		}
		if (JOFKNGNECLE != 0)
		{
			num ^= JOFKNGNECLE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OOMOBGJKCAK FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
		{
			return false;
		}
		if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (NCGOIDLJLCP != FAGMGGJEEDO.NCGOIDLJLCP)
		{
			return false;
		}
		if (IGFIDLFBLAA != FAGMGGJEEDO.IGFIDLFBLAA)
		{
			return false;
		}
		if (IEEGAOKKMNE != FAGMGGJEEDO.IEEGAOKKMNE)
		{
			return false;
		}
		if (KBKONLNFHJL != FAGMGGJEEDO.KBKONLNFHJL)
		{
			return false;
		}
		if (JOFKNGNECLE != FAGMGGJEEDO.JOFKNGNECLE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOMOBGJKCAK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OOMOBGJKCAK(OOMOBGJKCAK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
		EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		EHGHHLGFBLJ = FAGMGGJEEDO.EHGHHLGFBLJ;
		NEPEOCCLFNL = FAGMGGJEEDO.NEPEOCCLFNL;
		KFKFPLKEGOJ = FAGMGGJEEDO.KFKFPLKEGOJ;
		HAHLOIDEINL = FAGMGGJEEDO.HAHLOIDEINL;
		GOIPBNAANLL = FAGMGGJEEDO.GOIPBNAANLL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
