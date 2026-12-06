using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ENFPJPJMJLF : IMessage<ENFPJPJMJLF>, IMessage, IEquatable<ENFPJPJMJLF>, IDeepCloneable<ENFPJPJMJLF>, IBufferMessage
{
	private static readonly MessageParser<ENFPJPJMJLF> MMNJJHHIGGP = new MessageParser<ENFPJPJMJLF>(() => new ENFPJPJMJLF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IPHBEMHHLGL = 1;

	private uint KOMFJLAMGCI;

	public const int GGOHIHGLDCM = 2;

	private int CDMABOMGJIM;

	public const int JCJOABIDPPM = 3;

	private uint ILKIBLGFBHE;

	public const int JHEINCPOEFL = 4;

	private int IHMJHADBFGB;

	public const int MLMKHPNNAIB = 5;

	private bool HDEOHDMNKCF;

	public const int HNCCNIDNHFD = 6;

	private uint FJLGAMOOGGJ;

	public const int JPKBMHEINBI = 7;

	private uint HAMOKHLBEMC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ENFPJPJMJLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ELJOFGHCEJF
	{
		get
		{
			return KOMFJLAMGCI;
		}
		set
		{
			KOMFJLAMGCI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int LNMGJIGMGEH
	{
		get
		{
			return CDMABOMGJIM;
		}
		set
		{
			CDMABOMGJIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DLEKOMJHMGP
	{
		get
		{
			return ILKIBLGFBHE;
		}
		set
		{
			ILKIBLGFBHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HHKAILIPHFE
	{
		get
		{
			return IHMJHADBFGB;
		}
		set
		{
			IHMJHADBFGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IKFFICPOOHM
	{
		get
		{
			return HDEOHDMNKCF;
		}
		set
		{
			HDEOHDMNKCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public uint AMBMFDHBHGO
	{
		get
		{
			return FJLGAMOOGGJ;
		}
		set
		{
			FJLGAMOOGGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public uint GJJGCKBCJKC
	{
		get
		{
			return HAMOKHLBEMC;
		}
		set
		{
			HAMOKHLBEMC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ELJOFGHCEJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ELJOFGHCEJF);
		}
		if (LNMGJIGMGEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(LNMGJIGMGEH);
		}
		if (DLEKOMJHMGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DLEKOMJHMGP);
		}
		if (HHKAILIPHFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(HHKAILIPHFE);
		}
		if (IKFFICPOOHM)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(IKFFICPOOHM);
		}
		if (AMBMFDHBHGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AMBMFDHBHGO);
		}
		if (GJJGCKBCJKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GJJGCKBCJKC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ENFPJPJMJLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ELJOFGHCEJF != FAGMGGJEEDO.ELJOFGHCEJF)
		{
			return false;
		}
		if (LNMGJIGMGEH != FAGMGGJEEDO.LNMGJIGMGEH)
		{
			return false;
		}
		if (DLEKOMJHMGP != FAGMGGJEEDO.DLEKOMJHMGP)
		{
			return false;
		}
		if (HHKAILIPHFE != FAGMGGJEEDO.HHKAILIPHFE)
		{
			return false;
		}
		if (IKFFICPOOHM != FAGMGGJEEDO.IKFFICPOOHM)
		{
			return false;
		}
		if (AMBMFDHBHGO != FAGMGGJEEDO.AMBMFDHBHGO)
		{
			return false;
		}
		if (GJJGCKBCJKC != FAGMGGJEEDO.GJJGCKBCJKC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ELJOFGHCEJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELJOFGHCEJF);
		}
		if (LNMGJIGMGEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LNMGJIGMGEH);
		}
		if (DLEKOMJHMGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLEKOMJHMGP);
		}
		if (HHKAILIPHFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HHKAILIPHFE);
		}
		if (IKFFICPOOHM)
		{
			num += 2;
		}
		if (AMBMFDHBHGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMBMFDHBHGO);
		}
		if (GJJGCKBCJKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJJGCKBCJKC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ENFPJPJMJLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ELJOFGHCEJF != 0)
			{
				ELJOFGHCEJF = FAGMGGJEEDO.ELJOFGHCEJF;
			}
			if (FAGMGGJEEDO.LNMGJIGMGEH != 0)
			{
				LNMGJIGMGEH = FAGMGGJEEDO.LNMGJIGMGEH;
			}
			if (FAGMGGJEEDO.DLEKOMJHMGP != 0)
			{
				DLEKOMJHMGP = FAGMGGJEEDO.DLEKOMJHMGP;
			}
			if (FAGMGGJEEDO.HHKAILIPHFE != 0)
			{
				HHKAILIPHFE = FAGMGGJEEDO.HHKAILIPHFE;
			}
			if (FAGMGGJEEDO.IKFFICPOOHM)
			{
				IKFFICPOOHM = FAGMGGJEEDO.IKFFICPOOHM;
			}
			if (FAGMGGJEEDO.AMBMFDHBHGO != 0)
			{
				AMBMFDHBHGO = FAGMGGJEEDO.AMBMFDHBHGO;
			}
			if (FAGMGGJEEDO.GJJGCKBCJKC != 0)
			{
				GJJGCKBCJKC = FAGMGGJEEDO.GJJGCKBCJKC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ELJOFGHCEJF != 0)
		{
			num ^= ELJOFGHCEJF.GetHashCode();
		}
		if (LNMGJIGMGEH != 0)
		{
			num ^= LNMGJIGMGEH.GetHashCode();
		}
		if (DLEKOMJHMGP != 0)
		{
			num ^= DLEKOMJHMGP.GetHashCode();
		}
		if (HHKAILIPHFE != 0)
		{
			num ^= HHKAILIPHFE.GetHashCode();
		}
		if (IKFFICPOOHM)
		{
			num ^= IKFFICPOOHM.GetHashCode();
		}
		if (AMBMFDHBHGO != 0)
		{
			num ^= AMBMFDHBHGO.GetHashCode();
		}
		if (GJJGCKBCJKC != 0)
		{
			num ^= GJJGCKBCJKC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				ELJOFGHCEJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LNMGJIGMGEH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				DLEKOMJHMGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HHKAILIPHFE = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				IKFFICPOOHM = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				AMBMFDHBHGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GJJGCKBCJKC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENFPJPJMJLF()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENFPJPJMJLF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENFPJPJMJLF(ENFPJPJMJLF FAGMGGJEEDO)
		: this()
	{
		KOMFJLAMGCI = FAGMGGJEEDO.KOMFJLAMGCI;
		CDMABOMGJIM = FAGMGGJEEDO.CDMABOMGJIM;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE;
		IHMJHADBFGB = FAGMGGJEEDO.IHMJHADBFGB;
		HDEOHDMNKCF = FAGMGGJEEDO.HDEOHDMNKCF;
		FJLGAMOOGGJ = FAGMGGJEEDO.FJLGAMOOGGJ;
		HAMOKHLBEMC = FAGMGGJEEDO.HAMOKHLBEMC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENFPJPJMJLF Clone()
	{
		return new ENFPJPJMJLF(this);
	}
}
