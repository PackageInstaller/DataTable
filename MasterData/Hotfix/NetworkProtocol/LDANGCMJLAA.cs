using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LDANGCMJLAA : IMessage<LDANGCMJLAA>, IMessage, IEquatable<LDANGCMJLAA>, IDeepCloneable<LDANGCMJLAA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LDANGCMJLAA> MMNJJHHIGGP = new MessageParser<LDANGCMJLAA>(() => new LDANGCMJLAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DEEFGOIHKLB = 1;

	private static readonly FieldCodec<ADDOAADLOLC> INLKLKMFJJP = FieldCodec.ForMessage(10u, ADDOAADLOLC.IDHIIDONIOL);

	private readonly RepeatedField<ADDOAADLOLC> EFBINNDHPMF = new RepeatedField<ADDOAADLOLC>();

	public const int PAIMCPPOHAI = 2;

	private uint BCMPLBCHPBF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LDANGCMJLAA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RobotChatReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ADDOAADLOLC> PBEDANCGDNC => EFBINNDHPMF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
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
	public void MergeFrom(LDANGCMJLAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EFBINNDHPMF.Add(FAGMGGJEEDO.EFBINNDHPMF);
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDANGCMJLAA(LDANGCMJLAA FAGMGGJEEDO)
		: this()
	{
		EFBINNDHPMF = FAGMGGJEEDO.EFBINNDHPMF.Clone();
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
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
			case 10u:
				EFBINNDHPMF.AddEntriesFrom(ref NJLELAOLJLP, INLKLKMFJJP);
				break;
			case 16u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDANGCMJLAA Clone()
	{
		return new LDANGCMJLAA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LDANGCMJLAA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EFBINNDHPMF.GetHashCode();
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11718u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDANGCMJLAA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LDANGCMJLAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EFBINNDHPMF.Equals(FAGMGGJEEDO.EFBINNDHPMF))
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EFBINNDHPMF.WriteTo(ref PIDKCNDGKEF, INLKLKMFJJP);
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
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
	public int CalculateSize()
	{
		int num = 0;
		num += EFBINNDHPMF.CalculateSize(INLKLKMFJJP);
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
