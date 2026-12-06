using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HFCJGEEJKDB : IMessage<HFCJGEEJKDB>, IMessage, IEquatable<HFCJGEEJKDB>, IDeepCloneable<HFCJGEEJKDB>, IBufferMessage
{
	private static readonly MessageParser<HFCJGEEJKDB> MMNJJHHIGGP = new MessageParser<HFCJGEEJKDB>(() => new HFCJGEEJKDB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int LHPKFLBLGMC = 2;

	private uint IDFJHDEDKOM;

	public const int IJEHFAPIEEH = 3;

	private uint HMNDLHLPPGA;

	public const int FGLNEFDBOIN = 4;

	private uint IFHMIIGAKNP;

	public const int HOACFIIJANL = 5;

	private FNHKFIEMBEN IFDIDKAAOJG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HFCJGEEJKDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(95);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LLPAGCDGMIK
	{
		get
		{
			return IDFJHDEDKOM;
		}
		set
		{
			IDFJHDEDKOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EDMLKLAIHBN
	{
		get
		{
			return HMNDLHLPPGA;
		}
		set
		{
			HMNDLHLPPGA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OAAOAGOHEHF
	{
		get
		{
			return IFHMIIGAKNP;
		}
		set
		{
			IFHMIIGAKNP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNHKFIEMBEN MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (LLPAGCDGMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLPAGCDGMIK);
		}
		if (EDMLKLAIHBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMLKLAIHBN);
		}
		if (OAAOAGOHEHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAAOAGOHEHF);
		}
		if (MAAHNFPPCKM != FNHKFIEMBEN.AiPresetNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LLPAGCDGMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EDMLKLAIHBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OAAOAGOHEHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MAAHNFPPCKM = (FNHKFIEMBEN)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (LLPAGCDGMIK != 0)
		{
			num ^= LLPAGCDGMIK.GetHashCode();
		}
		if (EDMLKLAIHBN != 0)
		{
			num ^= EDMLKLAIHBN.GetHashCode();
		}
		if (OAAOAGOHEHF != 0)
		{
			num ^= OAAOAGOHEHF.GetHashCode();
		}
		if (MAAHNFPPCKM != FNHKFIEMBEN.AiPresetNone)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HFCJGEEJKDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (LLPAGCDGMIK != FAGMGGJEEDO.LLPAGCDGMIK)
		{
			return false;
		}
		if (EDMLKLAIHBN != FAGMGGJEEDO.EDMLKLAIHBN)
		{
			return false;
		}
		if (OAAOAGOHEHF != FAGMGGJEEDO.OAAOAGOHEHF)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (LLPAGCDGMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LLPAGCDGMIK);
		}
		if (EDMLKLAIHBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EDMLKLAIHBN);
		}
		if (OAAOAGOHEHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OAAOAGOHEHF);
		}
		if (MAAHNFPPCKM != FNHKFIEMBEN.AiPresetNone)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFCJGEEJKDB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HFCJGEEJKDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.LLPAGCDGMIK != 0)
			{
				LLPAGCDGMIK = FAGMGGJEEDO.LLPAGCDGMIK;
			}
			if (FAGMGGJEEDO.EDMLKLAIHBN != 0)
			{
				EDMLKLAIHBN = FAGMGGJEEDO.EDMLKLAIHBN;
			}
			if (FAGMGGJEEDO.OAAOAGOHEHF != 0)
			{
				OAAOAGOHEHF = FAGMGGJEEDO.OAAOAGOHEHF;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != FNHKFIEMBEN.AiPresetNone)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFCJGEEJKDB Clone()
	{
		return new HFCJGEEJKDB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFCJGEEJKDB(HFCJGEEJKDB FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		IDFJHDEDKOM = FAGMGGJEEDO.IDFJHDEDKOM;
		HMNDLHLPPGA = FAGMGGJEEDO.HMNDLHLPPGA;
		IFHMIIGAKNP = FAGMGGJEEDO.IFHMIIGAKNP;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFCJGEEJKDB()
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
}
