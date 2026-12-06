using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NLMOCLEBNNK : IMessage<NLMOCLEBNNK>, IMessage, IEquatable<NLMOCLEBNNK>, IDeepCloneable<NLMOCLEBNNK>, IBufferMessage
{
	private static readonly MessageParser<NLMOCLEBNNK> MMNJJHHIGGP = new MessageParser<NLMOCLEBNNK>(() => new NLMOCLEBNNK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JJLMDDNPIKG = 1;

	private ulong IGPBMCCLFOI;

	public const int IOACENFPLJK = 2;

	private ulong HAIBMCBGPCG;

	public const int PIEFEGBEAMP = 3;

	private bool KIFLMBLBDAJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NLMOCLEBNNK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(38);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BHJJHABHLIL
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong LPKAJKGHDLL
	{
		get
		{
			return HAIBMCBGPCG;
		}
		set
		{
			HAIBMCBGPCG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IDFFMOFPPBH
	{
		get
		{
			return KIFLMBLBDAJ;
		}
		set
		{
			KIFLMBLBDAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BHJJHABHLIL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BHJJHABHLIL);
		}
		if (LPKAJKGHDLL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LPKAJKGHDLL);
		}
		if (IDFFMOFPPBH)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				BHJJHABHLIL = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				LPKAJKGHDLL = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				IDFFMOFPPBH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLMOCLEBNNK(NLMOCLEBNNK FAGMGGJEEDO)
		: this()
	{
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		HAIBMCBGPCG = FAGMGGJEEDO.HAIBMCBGPCG;
		KIFLMBLBDAJ = FAGMGGJEEDO.KIFLMBLBDAJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NLMOCLEBNNK()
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
	public void MergeFrom(NLMOCLEBNNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BHJJHABHLIL != 0L)
			{
				BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
			}
			if (FAGMGGJEEDO.LPKAJKGHDLL != 0L)
			{
				LPKAJKGHDLL = FAGMGGJEEDO.LPKAJKGHDLL;
			}
			if (FAGMGGJEEDO.IDFFMOFPPBH)
			{
				IDFFMOFPPBH = FAGMGGJEEDO.IDFFMOFPPBH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BHJJHABHLIL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BHJJHABHLIL);
		}
		if (LPKAJKGHDLL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(LPKAJKGHDLL);
		}
		if (IDFFMOFPPBH)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IDFFMOFPPBH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NLMOCLEBNNK Clone()
	{
		return new NLMOCLEBNNK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NLMOCLEBNNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (LPKAJKGHDLL != FAGMGGJEEDO.LPKAJKGHDLL)
		{
			return false;
		}
		if (IDFFMOFPPBH != FAGMGGJEEDO.IDFFMOFPPBH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BHJJHABHLIL != 0L)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (LPKAJKGHDLL != 0L)
		{
			num ^= LPKAJKGHDLL.GetHashCode();
		}
		if (IDFFMOFPPBH)
		{
			num ^= IDFFMOFPPBH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLMOCLEBNNK);
	}
}
