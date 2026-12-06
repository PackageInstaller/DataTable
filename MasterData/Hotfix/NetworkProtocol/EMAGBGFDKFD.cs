using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EMAGBGFDKFD : IMessage<EMAGBGFDKFD>, IMessage, IEquatable<EMAGBGFDKFD>, IDeepCloneable<EMAGBGFDKFD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EMAGBGFDKFD> MMNJJHHIGGP = new MessageParser<EMAGBGFDKFD>(() => new EMAGBGFDKFD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKOGKOHIKOL = 4;

	private static readonly MapField<uint, EIOJAJFJBPG>.Codec BJGOJHJDEDJ = new MapField<uint, EIOJAJFJBPG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EIOJAJFJBPG.IDHIIDONIOL), 34u);

	private readonly MapField<uint, EIOJAJFJBPG> AAMBJCCDHAK = new MapField<uint, EIOJAJFJBPG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EMAGBGFDKFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(22);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EIOJAJFJBPG> AHAJGMLIJFK => AAMBJCCDHAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 26043u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EMAGBGFDKFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMAGBGFDKFD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMAGBGFDKFD Clone()
	{
		return new EMAGBGFDKFD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AHAJGMLIJFK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			if (num != 34)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, BJGOJHJDEDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EMAGBGFDKFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AHAJGMLIJFK.Equals(FAGMGGJEEDO.AHAJGMLIJFK))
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
		num += AAMBJCCDHAK.CalculateSize(BJGOJHJDEDJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMAGBGFDKFD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EMAGBGFDKFD(EMAGBGFDKFD FAGMGGJEEDO)
		: this()
	{
		AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, BJGOJHJDEDJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
