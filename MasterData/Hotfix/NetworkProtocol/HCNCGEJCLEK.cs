using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HCNCGEJCLEK : IMessage<HCNCGEJCLEK>, IMessage, IEquatable<HCNCGEJCLEK>, IDeepCloneable<HCNCGEJCLEK>, IBufferMessage
{
	private static readonly MessageParser<HCNCGEJCLEK> MMNJJHHIGGP = new MessageParser<HCNCGEJCLEK>(() => new HCNCGEJCLEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int PAIMCPPOHAI = 2;

	private ulong BCMPLBCHPBF;

	public const int NBEDJHGLICA = 3;

	private CAEGLBFAMDG AKMCAOAKOPC;

	public const int CJCMJKIFPBC = 4;

	private uint JCKIHCKHNBJ;

	public const int NLINANPNEAI = 5;

	private uint GKEICDLNKEO;

	public const int ECKECIBJHCI = 6;

	private long BJDMHGMOCKL;

	public const int LONOFMEPOLN = 7;

	private bool FBCFNPIHPMF;

	public const int GHIFMDKICNB = 8;

	private uint NEBEOEIEGAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HCNCGEJCLEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BJHIGAPDGBP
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
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG DLKHDPHKFON
	{
		get
		{
			return AKMCAOAKOPC;
		}
		set
		{
			AKMCAOAKOPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IOLEHGJGDBO
	{
		get
		{
			return JCKIHCKHNBJ;
		}
		set
		{
			JCKIHCKHNBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPGPOJBAKOJ
	{
		get
		{
			return GKEICDLNKEO;
		}
		set
		{
			GKEICDLNKEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GJKJMMODDDK
	{
		get
		{
			return FBCFNPIHPMF;
		}
		set
		{
			FBCFNPIHPMF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HCNCGEJCLEK()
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
	public bool Equals(HCNCGEJCLEK FAGMGGJEEDO)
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
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
		{
			return false;
		}
		if (IOLEHGJGDBO != FAGMGGJEEDO.IOLEHGJGDBO)
		{
			return false;
		}
		if (BPGPOJBAKOJ != FAGMGGJEEDO.BPGPOJBAKOJ)
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (GJKJMMODDDK != FAGMGGJEEDO.GJKJMMODDDK)
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HCNCGEJCLEK(HCNCGEJCLEK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
		JCKIHCKHNBJ = FAGMGGJEEDO.JCKIHCKHNBJ;
		GKEICDLNKEO = FAGMGGJEEDO.GKEICDLNKEO;
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		FBCFNPIHPMF = FAGMGGJEEDO.FBCFNPIHPMF;
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HCNCGEJCLEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.AKMCAOAKOPC != null)
		{
			if (AKMCAOAKOPC == null)
			{
				DLKHDPHKFON = new CAEGLBFAMDG();
			}
			DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
		}
		if (FAGMGGJEEDO.IOLEHGJGDBO != 0)
		{
			IOLEHGJGDBO = FAGMGGJEEDO.IOLEHGJGDBO;
		}
		if (FAGMGGJEEDO.BPGPOJBAKOJ != 0)
		{
			BPGPOJBAKOJ = FAGMGGJEEDO.BPGPOJBAKOJ;
		}
		if (FAGMGGJEEDO.FJGEBJEBPJG != 0L)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
		if (FAGMGGJEEDO.GJKJMMODDDK)
		{
			GJKJMMODDDK = FAGMGGJEEDO.GJKJMMODDDK;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (AKMCAOAKOPC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
		}
		if (IOLEHGJGDBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IOLEHGJGDBO);
		}
		if (BPGPOJBAKOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BPGPOJBAKOJ);
		}
		if (FJGEBJEBPJG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(FJGEBJEBPJG);
		}
		if (GJKJMMODDDK)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(GJKJMMODDDK);
		}
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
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
		return Equals(FAGMGGJEEDO as HCNCGEJCLEK);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				if (AKMCAOAKOPC == null)
				{
					DLKHDPHKFON = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
				break;
			case 32u:
				IOLEHGJGDBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BPGPOJBAKOJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				GJKJMMODDDK = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (AKMCAOAKOPC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
		}
		if (IOLEHGJGDBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOLEHGJGDBO);
		}
		if (BPGPOJBAKOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPGPOJBAKOJ);
		}
		if (FJGEBJEBPJG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FJGEBJEBPJG);
		}
		if (GJKJMMODDDK)
		{
			num += 2;
		}
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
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
	public HCNCGEJCLEK Clone()
	{
		return new HCNCGEJCLEK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (AKMCAOAKOPC != null)
		{
			num ^= DLKHDPHKFON.GetHashCode();
		}
		if (IOLEHGJGDBO != 0)
		{
			num ^= IOLEHGJGDBO.GetHashCode();
		}
		if (BPGPOJBAKOJ != 0)
		{
			num ^= BPGPOJBAKOJ.GetHashCode();
		}
		if (FJGEBJEBPJG != 0L)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (GJKJMMODDDK)
		{
			num ^= GJKJMMODDDK.GetHashCode();
		}
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
