using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BPIHNALDMLA : IMessage<BPIHNALDMLA>, IMessage, IEquatable<BPIHNALDMLA>, IDeepCloneable<BPIHNALDMLA>, IBufferMessage
{
	private static readonly MessageParser<BPIHNALDMLA> MMNJJHHIGGP = new MessageParser<BPIHNALDMLA>(() => new BPIHNALDMLA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFEHHDENKNL = 1;

	private bool ABINIBEJIOK;

	public const int KBKFMBLMDAI = 2;

	private uint FLHACPALPJI;

	public const int DFOCOGJLINH = 3;

	private bool CMEDMFEJDFF;

	public const int AGNBPAFFEKL = 4;

	private bool NICJEDIPLPK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BPIHNALDMLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FGFLJALLNNH
	{
		get
		{
			return ABINIBEJIOK;
		}
		set
		{
			ABINIBEJIOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GHCENHKAJGF
	{
		get
		{
			return FLHACPALPJI;
		}
		set
		{
			FLHACPALPJI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CELLJNLLPIC
	{
		get
		{
			return CMEDMFEJDFF;
		}
		set
		{
			CMEDMFEJDFF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LKKFBMKOEOC
	{
		get
		{
			return NICJEDIPLPK;
		}
		set
		{
			NICJEDIPLPK = value;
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
				FGFLJALLNNH = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				GHCENHKAJGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CELLJNLLPIC = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				LKKFBMKOEOC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FGFLJALLNNH)
		{
			num += 2;
		}
		if (GHCENHKAJGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHCENHKAJGF);
		}
		if (CELLJNLLPIC)
		{
			num += 2;
		}
		if (LKKFBMKOEOC)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPIHNALDMLA(BPIHNALDMLA FAGMGGJEEDO)
		: this()
	{
		ABINIBEJIOK = FAGMGGJEEDO.ABINIBEJIOK;
		FLHACPALPJI = FAGMGGJEEDO.FLHACPALPJI;
		CMEDMFEJDFF = FAGMGGJEEDO.CMEDMFEJDFF;
		NICJEDIPLPK = FAGMGGJEEDO.NICJEDIPLPK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BPIHNALDMLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FGFLJALLNNH)
			{
				FGFLJALLNNH = FAGMGGJEEDO.FGFLJALLNNH;
			}
			if (FAGMGGJEEDO.GHCENHKAJGF != 0)
			{
				GHCENHKAJGF = FAGMGGJEEDO.GHCENHKAJGF;
			}
			if (FAGMGGJEEDO.CELLJNLLPIC)
			{
				CELLJNLLPIC = FAGMGGJEEDO.CELLJNLLPIC;
			}
			if (FAGMGGJEEDO.LKKFBMKOEOC)
			{
				LKKFBMKOEOC = FAGMGGJEEDO.LKKFBMKOEOC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FGFLJALLNNH)
		{
			num ^= FGFLJALLNNH.GetHashCode();
		}
		if (GHCENHKAJGF != 0)
		{
			num ^= GHCENHKAJGF.GetHashCode();
		}
		if (CELLJNLLPIC)
		{
			num ^= CELLJNLLPIC.GetHashCode();
		}
		if (LKKFBMKOEOC)
		{
			num ^= LKKFBMKOEOC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FGFLJALLNNH)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(FGFLJALLNNH);
		}
		if (GHCENHKAJGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GHCENHKAJGF);
		}
		if (CELLJNLLPIC)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(CELLJNLLPIC);
		}
		if (LKKFBMKOEOC)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LKKFBMKOEOC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPIHNALDMLA()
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
	public bool Equals(BPIHNALDMLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FGFLJALLNNH != FAGMGGJEEDO.FGFLJALLNNH)
		{
			return false;
		}
		if (GHCENHKAJGF != FAGMGGJEEDO.GHCENHKAJGF)
		{
			return false;
		}
		if (CELLJNLLPIC != FAGMGGJEEDO.CELLJNLLPIC)
		{
			return false;
		}
		if (LKKFBMKOEOC != FAGMGGJEEDO.LKKFBMKOEOC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPIHNALDMLA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPIHNALDMLA Clone()
	{
		return new BPIHNALDMLA(this);
	}
}
