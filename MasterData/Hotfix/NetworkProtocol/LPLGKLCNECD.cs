using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LPLGKLCNECD : IMessage<LPLGKLCNECD>, IMessage, IEquatable<LPLGKLCNECD>, IDeepCloneable<LPLGKLCNECD>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class FHJCNKJJHAG
	{
		public enum KNBFBCOIHCE
		{
			[OriginalName("DZ_LOGIN_TYPE_DARKZONE")]
			Darkzone,
			[OriginalName("DZ_LOGIN_TYPE_DARKOV")]
			Darkov
		}
	}

	private static readonly MessageParser<LPLGKLCNECD> MMNJJHHIGGP = new MessageParser<LPLGKLCNECD>(() => new LPLGKLCNECD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int KNPLGCJIAMO = 2;

	private ulong FNBDIEJNGMI;

	public const int NHBCMEPAILE = 3;

	private string BMDHGPHBLOO = "";

	public const int ABGGLOHFMMJ = 4;

	private FHJCNKJJHAG.KNBFBCOIHCE BMNLDLDFNFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LPLGKLCNECD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneLoginReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MBMODMJOMHP
	{
		get
		{
			return BMDHGPHBLOO;
		}
		set
		{
			BMDHGPHBLOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHJCNKJJHAG.KNBFBCOIHCE KECLKMKPPIC
	{
		get
		{
			return BMNLDLDFNFD;
		}
		set
		{
			BMNLDLDFNFD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (MBMODMJOMHP.Length != 0)
		{
			num ^= MBMODMJOMHP.GetHashCode();
		}
		if (KECLKMKPPIC != FHJCNKJJHAG.KNBFBCOIHCE.Darkzone)
		{
			num ^= KECLKMKPPIC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (MBMODMJOMHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MBMODMJOMHP);
		}
		if (KECLKMKPPIC != FHJCNKJJHAG.KNBFBCOIHCE.Darkzone)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)KECLKMKPPIC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10371u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPLGKLCNECD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LPLGKLCNECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (MBMODMJOMHP != FAGMGGJEEDO.MBMODMJOMHP)
		{
			return false;
		}
		if (KECLKMKPPIC != FAGMGGJEEDO.KECLKMKPPIC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (MBMODMJOMHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBMODMJOMHP);
		}
		if (KECLKMKPPIC != FHJCNKJJHAG.KNBFBCOIHCE.Darkzone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)KECLKMKPPIC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LPLGKLCNECD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LPLGKLCNECD(LPLGKLCNECD FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		BMDHGPHBLOO = FAGMGGJEEDO.BMDHGPHBLOO;
		BMNLDLDFNFD = FAGMGGJEEDO.BMNLDLDFNFD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 26u:
				MBMODMJOMHP = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				KECLKMKPPIC = (FHJCNKJJHAG.KNBFBCOIHCE)NJLELAOLJLP.ReadEnum();
				break;
			}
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
	public LPLGKLCNECD Clone()
	{
		return new LPLGKLCNECD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LPLGKLCNECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.MBMODMJOMHP.Length != 0)
			{
				MBMODMJOMHP = FAGMGGJEEDO.MBMODMJOMHP;
			}
			if (FAGMGGJEEDO.KECLKMKPPIC != FHJCNKJJHAG.KNBFBCOIHCE.Darkzone)
			{
				KECLKMKPPIC = FAGMGGJEEDO.KECLKMKPPIC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
