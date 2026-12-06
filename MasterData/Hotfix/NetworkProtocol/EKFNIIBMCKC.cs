using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EKFNIIBMCKC : IMessage<EKFNIIBMCKC>, IMessage, IEquatable<EKFNIIBMCKC>, IDeepCloneable<EKFNIIBMCKC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EKFNIIBMCKC> MMNJJHHIGGP = new MessageParser<EKFNIIBMCKC>(() => new EKFNIIBMCKC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int MFELPFGPLHK = 3;

	private HPPHKKKPFKF NCJLPOHNFNA;

	public const int BIHMIDCIFJF = 4;

	private bool NJHNHMJDENA;

	public const int MNOLNIHACHK = 5;

	private uint MOECIJJNCMN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EKFNIIBMCKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HPPHKKKPFKF CHJJOPECNMG
	{
		get
		{
			return NCJLPOHNFNA;
		}
		set
		{
			NCJLPOHNFNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OHENKKNONHP
	{
		get
		{
			return NJHNHMJDENA;
		}
		set
		{
			NJHNHMJDENA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DFLBLIPLFEA
	{
		get
		{
			return MOECIJJNCMN;
		}
		set
		{
			MOECIJJNCMN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NCJLPOHNFNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CHJJOPECNMG);
		}
		if (OHENKKNONHP)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(OHENKKNONHP);
		}
		if (DFLBLIPLFEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DFLBLIPLFEA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21204u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EKFNIIBMCKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!object.Equals(CHJJOPECNMG, FAGMGGJEEDO.CHJJOPECNMG))
		{
			return false;
		}
		if (OHENKKNONHP != FAGMGGJEEDO.OHENKKNONHP)
		{
			return false;
		}
		if (DFLBLIPLFEA != FAGMGGJEEDO.DFLBLIPLFEA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKFNIIBMCKC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKFNIIBMCKC()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKFNIIBMCKC(EKFNIIBMCKC FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		NCJLPOHNFNA = ((FAGMGGJEEDO.NCJLPOHNFNA != null) ? FAGMGGJEEDO.NCJLPOHNFNA.Clone() : null);
		NJHNHMJDENA = FAGMGGJEEDO.NJHNHMJDENA;
		MOECIJJNCMN = FAGMGGJEEDO.MOECIJJNCMN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (NCJLPOHNFNA != null)
		{
			num ^= CHJJOPECNMG.GetHashCode();
		}
		if (OHENKKNONHP)
		{
			num ^= OHENKKNONHP.GetHashCode();
		}
		if (DFLBLIPLFEA != 0)
		{
			num ^= DFLBLIPLFEA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKFNIIBMCKC Clone()
	{
		return new EKFNIIBMCKC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EKFNIIBMCKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.NCJLPOHNFNA != null)
		{
			if (NCJLPOHNFNA == null)
			{
				CHJJOPECNMG = new HPPHKKKPFKF();
			}
			CHJJOPECNMG.MergeFrom(FAGMGGJEEDO.CHJJOPECNMG);
		}
		if (FAGMGGJEEDO.OHENKKNONHP)
		{
			OHENKKNONHP = FAGMGGJEEDO.OHENKKNONHP;
		}
		if (FAGMGGJEEDO.DFLBLIPLFEA != 0)
		{
			DFLBLIPLFEA = FAGMGGJEEDO.DFLBLIPLFEA;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (NCJLPOHNFNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CHJJOPECNMG);
		}
		if (OHENKKNONHP)
		{
			num += 2;
		}
		if (DFLBLIPLFEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFLBLIPLFEA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NCJLPOHNFNA == null)
				{
					CHJJOPECNMG = new HPPHKKKPFKF();
				}
				NJLELAOLJLP.ReadMessage(CHJJOPECNMG);
				break;
			case 32u:
				OHENKKNONHP = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				DFLBLIPLFEA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
