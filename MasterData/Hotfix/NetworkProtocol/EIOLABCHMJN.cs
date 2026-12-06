using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EIOLABCHMJN : IMessage<EIOLABCHMJN>, IMessage, IEquatable<EIOLABCHMJN>, IDeepCloneable<EIOLABCHMJN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EIOLABCHMJN> MMNJJHHIGGP = new MessageParser<EIOLABCHMJN>(() => new EIOLABCHMJN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ABGGCHMOEFM = 1;

	private static readonly FieldCodec<KFJCEKBMONE> BAHLFNEDIAD = FieldCodec.ForMessage(10u, KFJCEKBMONE.IDHIIDONIOL);

	private readonly RepeatedField<KFJCEKBMONE> HDEGGMPCHGE = new RepeatedField<KFJCEKBMONE>();

	public const int BENOMAMOCCM = 2;

	private ulong BJOFNHHFGCJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EIOLABCHMJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KFJCEKBMONE> JOAFMDCLOCD => HDEGGMPCHGE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong DJHFMJCDLHJ
	{
		get
		{
			return BJOFNHHFGCJ;
		}
		set
		{
			BJOFNHHFGCJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIOLABCHMJN(EIOLABCHMJN FAGMGGJEEDO)
		: this()
	{
		HDEGGMPCHGE = FAGMGGJEEDO.HDEGGMPCHGE.Clone();
		BJOFNHHFGCJ = FAGMGGJEEDO.BJOFNHHFGCJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EIOLABCHMJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HDEGGMPCHGE.Add(FAGMGGJEEDO.HDEGGMPCHGE);
			if (FAGMGGJEEDO.DJHFMJCDLHJ != 0L)
			{
				DJHFMJCDLHJ = FAGMGGJEEDO.DJHFMJCDLHJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21917u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EIOLABCHMJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HDEGGMPCHGE.Equals(FAGMGGJEEDO.HDEGGMPCHGE))
		{
			return false;
		}
		if (DJHFMJCDLHJ != FAGMGGJEEDO.DJHFMJCDLHJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HDEGGMPCHGE.WriteTo(ref PIDKCNDGKEF, BAHLFNEDIAD);
		if (DJHFMJCDLHJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(DJHFMJCDLHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIOLABCHMJN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				HDEGGMPCHGE.AddEntriesFrom(ref NJLELAOLJLP, BAHLFNEDIAD);
				break;
			case 16u:
				DJHFMJCDLHJ = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIOLABCHMJN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HDEGGMPCHGE.GetHashCode();
		if (DJHFMJCDLHJ != 0L)
		{
			num ^= DJHFMJCDLHJ.GetHashCode();
		}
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
		num += HDEGGMPCHGE.CalculateSize(BAHLFNEDIAD);
		if (DJHFMJCDLHJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(DJHFMJCDLHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIOLABCHMJN Clone()
	{
		return new EIOLABCHMJN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
