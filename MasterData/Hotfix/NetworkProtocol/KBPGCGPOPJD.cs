using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KBPGCGPOPJD : IMessage<KBPGCGPOPJD>, IMessage, IEquatable<KBPGCGPOPJD>, IDeepCloneable<KBPGCGPOPJD>, IBufferMessage
{
	private static readonly MessageParser<KBPGCGPOPJD> MMNJJHHIGGP = new MessageParser<KBPGCGPOPJD>(() => new KBPGCGPOPJD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECIEKJGNKJC = 1;

	private uint PLBKMBPGKKC;

	public const int FAOELCOIFDL = 2;

	private static readonly FieldCodec<MFMCDGOBKEO> EMILCACFKNF = FieldCodec.ForMessage(18u, MFMCDGOBKEO.IDHIIDONIOL);

	private readonly RepeatedField<MFMCDGOBKEO> HBOCEJKBADL = new RepeatedField<MFMCDGOBKEO>();

	public const int HCFDGODIDDL = 3;

	private static readonly FieldCodec<uint> GNPENHABDPG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JKOIKMDNEPG = new RepeatedField<uint>();

	public const int LNKMEFAJMGG = 4;

	private static readonly FieldCodec<uint> ADGFMPHOPCB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CFECHJBPPKP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KBPGCGPOPJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityAmoTescoReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FKCGMDOLMEF
	{
		get
		{
			return PLBKMBPGKKC;
		}
		set
		{
			PLBKMBPGKKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MFMCDGOBKEO> PBABCHNMOPK => HBOCEJKBADL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IAFGCNBFPMI => JKOIKMDNEPG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IHHDDDEGOLG => CFECHJBPPKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KBPGCGPOPJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FKCGMDOLMEF != 0)
			{
				FKCGMDOLMEF = FAGMGGJEEDO.FKCGMDOLMEF;
			}
			HBOCEJKBADL.Add(FAGMGGJEEDO.HBOCEJKBADL);
			JKOIKMDNEPG.Add(FAGMGGJEEDO.JKOIKMDNEPG);
			CFECHJBPPKP.Add(FAGMGGJEEDO.CFECHJBPPKP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBPGCGPOPJD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FKCGMDOLMEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FKCGMDOLMEF);
		}
		HBOCEJKBADL.WriteTo(ref PIDKCNDGKEF, EMILCACFKNF);
		JKOIKMDNEPG.WriteTo(ref PIDKCNDGKEF, GNPENHABDPG);
		CFECHJBPPKP.WriteTo(ref PIDKCNDGKEF, ADGFMPHOPCB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBPGCGPOPJD Clone()
	{
		return new KBPGCGPOPJD(this);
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
				FKCGMDOLMEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				HBOCEJKBADL.AddEntriesFrom(ref NJLELAOLJLP, EMILCACFKNF);
				break;
			case 24u:
			case 26u:
				JKOIKMDNEPG.AddEntriesFrom(ref NJLELAOLJLP, GNPENHABDPG);
				break;
			case 32u:
			case 34u:
				CFECHJBPPKP.AddEntriesFrom(ref NJLELAOLJLP, ADGFMPHOPCB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FKCGMDOLMEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCGMDOLMEF);
		}
		num += HBOCEJKBADL.CalculateSize(EMILCACFKNF);
		num += JKOIKMDNEPG.CalculateSize(GNPENHABDPG);
		num += CFECHJBPPKP.CalculateSize(ADGFMPHOPCB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FKCGMDOLMEF != 0)
		{
			num ^= FKCGMDOLMEF.GetHashCode();
		}
		num ^= HBOCEJKBADL.GetHashCode();
		num ^= JKOIKMDNEPG.GetHashCode();
		num ^= CFECHJBPPKP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBPGCGPOPJD()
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
	public bool Equals(KBPGCGPOPJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FKCGMDOLMEF != FAGMGGJEEDO.FKCGMDOLMEF)
		{
			return false;
		}
		if (!HBOCEJKBADL.Equals(FAGMGGJEEDO.HBOCEJKBADL))
		{
			return false;
		}
		if (!JKOIKMDNEPG.Equals(FAGMGGJEEDO.JKOIKMDNEPG))
		{
			return false;
		}
		if (!CFECHJBPPKP.Equals(FAGMGGJEEDO.CFECHJBPPKP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBPGCGPOPJD(KBPGCGPOPJD FAGMGGJEEDO)
		: this()
	{
		PLBKMBPGKKC = FAGMGGJEEDO.PLBKMBPGKKC;
		HBOCEJKBADL = FAGMGGJEEDO.HBOCEJKBADL.Clone();
		JKOIKMDNEPG = FAGMGGJEEDO.JKOIKMDNEPG.Clone();
		CFECHJBPPKP = FAGMGGJEEDO.CFECHJBPPKP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
