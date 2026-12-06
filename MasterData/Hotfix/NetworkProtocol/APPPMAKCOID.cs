using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class APPPMAKCOID : IMessage<APPPMAKCOID>, IMessage, IEquatable<APPPMAKCOID>, IDeepCloneable<APPPMAKCOID>, IBufferMessage
{
	private static readonly MessageParser<APPPMAKCOID> MMNJJHHIGGP = new MessageParser<APPPMAKCOID>(() => new APPPMAKCOID());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OAAAMLLKECM = 1;

	private uint MCPOBGKHHJO;

	public const int MIFGCGAHNAM = 2;

	private uint NIIHAAIIFBJ;

	public const int AALKLBCKANG = 3;

	private bool CEOKEFDAOED;

	public const int KKIOGLIHNLF = 4;

	private uint NICEBOALOCO;

	public const int ADLNGGAODMP = 5;

	private uint HEIDEFGEBKP;

	public const int AFGGDAMFGJE = 6;

	private uint FHLDJEPCBBJ;

	public const int DGKFGMBHAKN = 7;

	private uint NMODLCLKJMJ;

	public const int ECLKOGFOPII = 8;

	private uint HFKKKJOOMBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<APPPMAKCOID> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(76);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FLHNJEDDIAF
	{
		get
		{
			return MCPOBGKHHJO;
		}
		set
		{
			MCPOBGKHHJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NPHMMFNHHJH
	{
		get
		{
			return NIIHAAIIFBJ;
		}
		set
		{
			NIIHAAIIFBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ABBGNFEANDA
	{
		get
		{
			return CEOKEFDAOED;
		}
		set
		{
			CEOKEFDAOED = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FBDDJAGJMCF
	{
		get
		{
			return NICEBOALOCO;
		}
		set
		{
			NICEBOALOCO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OEGGNGEAJMJ
	{
		get
		{
			return HEIDEFGEBKP;
		}
		set
		{
			HEIDEFGEBKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLBMPLPKPJC
	{
		get
		{
			return FHLDJEPCBBJ;
		}
		set
		{
			FHLDJEPCBBJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPCLHAAFECG
	{
		get
		{
			return NMODLCLKJMJ;
		}
		set
		{
			NMODLCLKJMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public APPPMAKCOID(APPPMAKCOID FAGMGGJEEDO)
		: this()
	{
		MCPOBGKHHJO = FAGMGGJEEDO.MCPOBGKHHJO;
		NIIHAAIIFBJ = FAGMGGJEEDO.NIIHAAIIFBJ;
		CEOKEFDAOED = FAGMGGJEEDO.CEOKEFDAOED;
		NICEBOALOCO = FAGMGGJEEDO.NICEBOALOCO;
		HEIDEFGEBKP = FAGMGGJEEDO.HEIDEFGEBKP;
		FHLDJEPCBBJ = FAGMGGJEEDO.FHLDJEPCBBJ;
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APPPMAKCOID()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FLHNJEDDIAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLHNJEDDIAF);
		}
		if (NPHMMFNHHJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NPHMMFNHHJH);
		}
		if (ABBGNFEANDA)
		{
			num += 2;
		}
		if (FBDDJAGJMCF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBDDJAGJMCF);
		}
		if (OEGGNGEAJMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEGGNGEAJMJ);
		}
		if (BLBMPLPKPJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLBMPLPKPJC);
		}
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				FLHNJEDDIAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NPHMMFNHHJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ABBGNFEANDA = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				FBDDJAGJMCF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OEGGNGEAJMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BLBMPLPKPJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public APPPMAKCOID Clone()
	{
		return new APPPMAKCOID(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FLHNJEDDIAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FLHNJEDDIAF);
		}
		if (NPHMMFNHHJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NPHMMFNHHJH);
		}
		if (ABBGNFEANDA)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(ABBGNFEANDA);
		}
		if (FBDDJAGJMCF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FBDDJAGJMCF);
		}
		if (OEGGNGEAJMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OEGGNGEAJMJ);
		}
		if (BLBMPLPKPJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BLBMPLPKPJC);
		}
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(APPPMAKCOID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FLHNJEDDIAF != 0)
			{
				FLHNJEDDIAF = FAGMGGJEEDO.FLHNJEDDIAF;
			}
			if (FAGMGGJEEDO.NPHMMFNHHJH != 0)
			{
				NPHMMFNHHJH = FAGMGGJEEDO.NPHMMFNHHJH;
			}
			if (FAGMGGJEEDO.ABBGNFEANDA)
			{
				ABBGNFEANDA = FAGMGGJEEDO.ABBGNFEANDA;
			}
			if (FAGMGGJEEDO.FBDDJAGJMCF != 0)
			{
				FBDDJAGJMCF = FAGMGGJEEDO.FBDDJAGJMCF;
			}
			if (FAGMGGJEEDO.OEGGNGEAJMJ != 0)
			{
				OEGGNGEAJMJ = FAGMGGJEEDO.OEGGNGEAJMJ;
			}
			if (FAGMGGJEEDO.BLBMPLPKPJC != 0)
			{
				BLBMPLPKPJC = FAGMGGJEEDO.BLBMPLPKPJC;
			}
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(APPPMAKCOID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FLHNJEDDIAF != FAGMGGJEEDO.FLHNJEDDIAF)
		{
			return false;
		}
		if (NPHMMFNHHJH != FAGMGGJEEDO.NPHMMFNHHJH)
		{
			return false;
		}
		if (ABBGNFEANDA != FAGMGGJEEDO.ABBGNFEANDA)
		{
			return false;
		}
		if (FBDDJAGJMCF != FAGMGGJEEDO.FBDDJAGJMCF)
		{
			return false;
		}
		if (OEGGNGEAJMJ != FAGMGGJEEDO.OEGGNGEAJMJ)
		{
			return false;
		}
		if (BLBMPLPKPJC != FAGMGGJEEDO.BLBMPLPKPJC)
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FLHNJEDDIAF != 0)
		{
			num ^= FLHNJEDDIAF.GetHashCode();
		}
		if (NPHMMFNHHJH != 0)
		{
			num ^= NPHMMFNHHJH.GetHashCode();
		}
		if (ABBGNFEANDA)
		{
			num ^= ABBGNFEANDA.GetHashCode();
		}
		if (FBDDJAGJMCF != 0)
		{
			num ^= FBDDJAGJMCF.GetHashCode();
		}
		if (OEGGNGEAJMJ != 0)
		{
			num ^= OEGGNGEAJMJ.GetHashCode();
		}
		if (BLBMPLPKPJC != 0)
		{
			num ^= BLBMPLPKPJC.GetHashCode();
		}
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APPPMAKCOID);
	}
}
