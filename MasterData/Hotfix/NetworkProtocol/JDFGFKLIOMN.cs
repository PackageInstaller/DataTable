using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JDFGFKLIOMN : IMessage<JDFGFKLIOMN>, IMessage, IEquatable<JDFGFKLIOMN>, IDeepCloneable<JDFGFKLIOMN>, IBufferMessage
{
	private static readonly MessageParser<JDFGFKLIOMN> MMNJJHHIGGP = new MessageParser<JDFGFKLIOMN>(() => new JDFGFKLIOMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int PFJBGIFHPOA = 2;

	private int OCPMMGDAJNM;

	public const int HABNKIKAKAF = 3;

	private int OGIMNGABKBP;

	public const int ODCFLMNFNIG = 4;

	private static readonly FieldCodec<int> EPNGPFAEKAG = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> MLDFLGMJOCJ = new RepeatedField<int>();

	public const int JOGODEJDHJK = 5;

	private static readonly FieldCodec<int> AAKEIBPMCKA = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> GMGJNAODCEK = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JDFGFKLIOMN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int COBJHKGCLJC
	{
		get
		{
			return OCPMMGDAJNM;
		}
		set
		{
			OCPMMGDAJNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OHOLBNPHCLK
	{
		get
		{
			return OGIMNGABKBP;
		}
		set
		{
			OGIMNGABKBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> NLNJPIGHAAA => MLDFLGMJOCJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> HEJLFIJPLMM => GMGJNAODCEK;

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
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (COBJHKGCLJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(COBJHKGCLJC);
		}
		if (OHOLBNPHCLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OHOLBNPHCLK);
		}
		MLDFLGMJOCJ.WriteTo(ref PIDKCNDGKEF, EPNGPFAEKAG);
		GMGJNAODCEK.WriteTo(ref PIDKCNDGKEF, AAKEIBPMCKA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JDFGFKLIOMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
			{
				GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
			}
			if (FAGMGGJEEDO.COBJHKGCLJC != 0)
			{
				COBJHKGCLJC = FAGMGGJEEDO.COBJHKGCLJC;
			}
			if (FAGMGGJEEDO.OHOLBNPHCLK != 0)
			{
				OHOLBNPHCLK = FAGMGGJEEDO.OHOLBNPHCLK;
			}
			MLDFLGMJOCJ.Add(FAGMGGJEEDO.MLDFLGMJOCJ);
			GMGJNAODCEK.Add(FAGMGGJEEDO.GMGJNAODCEK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JDFGFKLIOMN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDFGFKLIOMN(JDFGFKLIOMN FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		OCPMMGDAJNM = FAGMGGJEEDO.OCPMMGDAJNM;
		OGIMNGABKBP = FAGMGGJEEDO.OGIMNGABKBP;
		MLDFLGMJOCJ = FAGMGGJEEDO.MLDFLGMJOCJ.Clone();
		GMGJNAODCEK = FAGMGGJEEDO.GMGJNAODCEK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (COBJHKGCLJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(COBJHKGCLJC);
		}
		if (OHOLBNPHCLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OHOLBNPHCLK);
		}
		num += MLDFLGMJOCJ.CalculateSize(EPNGPFAEKAG);
		num += GMGJNAODCEK.CalculateSize(AAKEIBPMCKA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JDFGFKLIOMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (COBJHKGCLJC != FAGMGGJEEDO.COBJHKGCLJC)
		{
			return false;
		}
		if (OHOLBNPHCLK != FAGMGGJEEDO.OHOLBNPHCLK)
		{
			return false;
		}
		if (!MLDFLGMJOCJ.Equals(FAGMGGJEEDO.MLDFLGMJOCJ))
		{
			return false;
		}
		if (!GMGJNAODCEK.Equals(FAGMGGJEEDO.GMGJNAODCEK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				COBJHKGCLJC = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				OHOLBNPHCLK = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
			case 34u:
				MLDFLGMJOCJ.AddEntriesFrom(ref NJLELAOLJLP, EPNGPFAEKAG);
				break;
			case 40u:
			case 42u:
				GMGJNAODCEK.AddEntriesFrom(ref NJLELAOLJLP, AAKEIBPMCKA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (COBJHKGCLJC != 0)
		{
			num ^= COBJHKGCLJC.GetHashCode();
		}
		if (OHOLBNPHCLK != 0)
		{
			num ^= OHOLBNPHCLK.GetHashCode();
		}
		num ^= MLDFLGMJOCJ.GetHashCode();
		num ^= GMGJNAODCEK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDFGFKLIOMN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JDFGFKLIOMN Clone()
	{
		return new JDFGFKLIOMN(this);
	}
}
