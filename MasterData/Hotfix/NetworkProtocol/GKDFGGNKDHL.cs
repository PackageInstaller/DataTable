using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GKDFGGNKDHL : IMessage<GKDFGGNKDHL>, IMessage, IEquatable<GKDFGGNKDHL>, IDeepCloneable<GKDFGGNKDHL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GKDFGGNKDHL> MMNJJHHIGGP = new MessageParser<GKDFGGNKDHL>(() => new GKDFGGNKDHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJNKIIFEAIL = 1;

	private static readonly FieldCodec<HGCBDPJEIFI> GECPGLMFGLF = FieldCodec.ForMessage(10u, HGCBDPJEIFI.IDHIIDONIOL);

	private readonly RepeatedField<HGCBDPJEIFI> PHECMJNGEME = new RepeatedField<HGCBDPJEIFI>();

	public const int CIHDJPOEAEL = 2;

	private bool MMBJGPEKMKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GKDFGGNKDHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HGCBDPJEIFI> NJDOOMHDIAJ => PHECMJNGEME;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CHBHOPHEGHL
	{
		get
		{
			return MMBJGPEKMKG;
		}
		set
		{
			MMBJGPEKMKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKDFGGNKDHL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GKDFGGNKDHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PHECMJNGEME.Equals(FAGMGGJEEDO.PHECMJNGEME))
		{
			return false;
		}
		if (CHBHOPHEGHL != FAGMGGJEEDO.CHBHOPHEGHL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKDFGGNKDHL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PHECMJNGEME.WriteTo(ref PIDKCNDGKEF, GECPGLMFGLF);
		if (CHBHOPHEGHL)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CHBHOPHEGHL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GKDFGGNKDHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PHECMJNGEME.Add(FAGMGGJEEDO.PHECMJNGEME);
			if (FAGMGGJEEDO.CHBHOPHEGHL)
			{
				CHBHOPHEGHL = FAGMGGJEEDO.CHBHOPHEGHL;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKDFGGNKDHL Clone()
	{
		return new GKDFGGNKDHL(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 20709u;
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
				PHECMJNGEME.AddEntriesFrom(ref NJLELAOLJLP, GECPGLMFGLF);
				break;
			case 16u:
				CHBHOPHEGHL = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PHECMJNGEME.GetHashCode();
		if (CHBHOPHEGHL)
		{
			num ^= CHBHOPHEGHL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GKDFGGNKDHL(GKDFGGNKDHL FAGMGGJEEDO)
		: this()
	{
		PHECMJNGEME = FAGMGGJEEDO.PHECMJNGEME.Clone();
		MMBJGPEKMKG = FAGMGGJEEDO.MMBJGPEKMKG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PHECMJNGEME.CalculateSize(GECPGLMFGLF);
		if (CHBHOPHEGHL)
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
}
