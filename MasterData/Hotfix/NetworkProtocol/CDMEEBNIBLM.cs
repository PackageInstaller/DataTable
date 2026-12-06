using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CDMEEBNIBLM : IMessage<CDMEEBNIBLM>, IMessage, IEquatable<CDMEEBNIBLM>, IDeepCloneable<CDMEEBNIBLM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CDMEEBNIBLM> MMNJJHHIGGP = new MessageParser<CDMEEBNIBLM>(() => new CDMEEBNIBLM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int COGMLMDDCAK = 1;

	private static readonly FieldCodec<CCACJCMPLPE> FMNICLICPEH = FieldCodec.ForMessage(10u, CCACJCMPLPE.IDHIIDONIOL);

	private readonly RepeatedField<CCACJCMPLPE> HHKBCMNIFBK = new RepeatedField<CCACJCMPLPE>();

	public const int HHEJBKGMDAN = 2;

	private static readonly FieldCodec<GFPDJEOLCMC> IDNDOLPMMBK = FieldCodec.ForMessage(18u, GFPDJEOLCMC.IDHIIDONIOL);

	private readonly RepeatedField<GFPDJEOLCMC> LDMCKAKIMEM = new RepeatedField<GFPDJEOLCMC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CDMEEBNIBLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CCACJCMPLPE> MBGFAMDIEBJ => HHKBCMNIFBK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GFPDJEOLCMC> FIIBMIKDFLK => LDMCKAKIMEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDMEEBNIBLM(CDMEEBNIBLM FAGMGGJEEDO)
		: this()
	{
		HHKBCMNIFBK = FAGMGGJEEDO.HHKBCMNIFBK.Clone();
		LDMCKAKIMEM = FAGMGGJEEDO.LDMCKAKIMEM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDMEEBNIBLM Clone()
	{
		return new CDMEEBNIBLM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HHKBCMNIFBK.GetHashCode();
		num ^= LDMCKAKIMEM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HHKBCMNIFBK.CalculateSize(FMNICLICPEH);
		num += LDMCKAKIMEM.CalculateSize(IDNDOLPMMBK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CDMEEBNIBLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HHKBCMNIFBK.Add(FAGMGGJEEDO.HHKBCMNIFBK);
			LDMCKAKIMEM.Add(FAGMGGJEEDO.LDMCKAKIMEM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HHKBCMNIFBK.WriteTo(ref PIDKCNDGKEF, FMNICLICPEH);
		LDMCKAKIMEM.WriteTo(ref PIDKCNDGKEF, IDNDOLPMMBK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22062u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDMEEBNIBLM);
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
			case 10u:
				HHKBCMNIFBK.AddEntriesFrom(ref NJLELAOLJLP, FMNICLICPEH);
				break;
			case 18u:
				LDMCKAKIMEM.AddEntriesFrom(ref NJLELAOLJLP, IDNDOLPMMBK);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDMEEBNIBLM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CDMEEBNIBLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HHKBCMNIFBK.Equals(FAGMGGJEEDO.HHKBCMNIFBK))
		{
			return false;
		}
		if (!LDMCKAKIMEM.Equals(FAGMGGJEEDO.LDMCKAKIMEM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
