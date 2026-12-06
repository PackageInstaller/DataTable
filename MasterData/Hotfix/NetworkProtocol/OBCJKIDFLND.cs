using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OBCJKIDFLND : IMessage<OBCJKIDFLND>, IMessage, IEquatable<OBCJKIDFLND>, IDeepCloneable<OBCJKIDFLND>, IBufferMessage
{
	private static readonly MessageParser<OBCJKIDFLND> MMNJJHHIGGP = new MessageParser<OBCJKIDFLND>(() => new OBCJKIDFLND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EFFAEGKJKHA = 1;

	private static readonly FieldCodec<int> EEAMFKFKMJG = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> DAKPAFGIJNL = new RepeatedField<int>();

	public const int POFOBBCLLEH = 2;

	private static readonly MapField<uint, DMJIIBLMIAD>.Codec CLNFHLIELCI = new MapField<uint, DMJIIBLMIAD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DMJIIBLMIAD.IDHIIDONIOL), 18u);

	private readonly MapField<uint, DMJIIBLMIAD> FONEGIMOFEO = new MapField<uint, DMJIIBLMIAD>();

	public const int ILDECFKNAHA = 3;

	private static readonly MapField<uint, PAGFNJKIIFB>.Codec DKAGKHJIEOA = new MapField<uint, PAGFNJKIIFB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PAGFNJKIIFB.IDHIIDONIOL), 26u);

	private readonly MapField<uint, PAGFNJKIIFB> BNBOELCLBEA = new MapField<uint, PAGFNJKIIFB>();

	public const int EDPOPMEFEPE = 4;

	private static readonly MapField<uint, EEMFKFAFAHK>.Codec MEKKANACKJM = new MapField<uint, EEMFKFAFAHK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EEMFKFAFAHK.IDHIIDONIOL), 34u);

	private readonly MapField<uint, EEMFKFAFAHK> IMPGIKEEPMM = new MapField<uint, EEMFKFAFAHK>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OBCJKIDFLND> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AKPCEBHNNKF => DAKPAFGIJNL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DMJIIBLMIAD> ANMJCFHPMLC => FONEGIMOFEO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public MapField<uint, PAGFNJKIIFB> GAOMIEAAKID => BNBOELCLBEA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EEMFKFAFAHK> IJOBDMJAJJO => IMPGIKEEPMM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OBCJKIDFLND(OBCJKIDFLND FAGMGGJEEDO)
		: this()
	{
		DAKPAFGIJNL = FAGMGGJEEDO.DAKPAFGIJNL.Clone();
		FONEGIMOFEO = FAGMGGJEEDO.FONEGIMOFEO.Clone();
		BNBOELCLBEA = FAGMGGJEEDO.BNBOELCLBEA.Clone();
		IMPGIKEEPMM = FAGMGGJEEDO.IMPGIKEEPMM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OBCJKIDFLND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DAKPAFGIJNL.Add(FAGMGGJEEDO.DAKPAFGIJNL);
			FONEGIMOFEO.Add(FAGMGGJEEDO.FONEGIMOFEO);
			BNBOELCLBEA.Add(FAGMGGJEEDO.BNBOELCLBEA);
			IMPGIKEEPMM.Add(FAGMGGJEEDO.IMPGIKEEPMM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OBCJKIDFLND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DAKPAFGIJNL.Equals(FAGMGGJEEDO.DAKPAFGIJNL))
		{
			return false;
		}
		if (!ANMJCFHPMLC.Equals(FAGMGGJEEDO.ANMJCFHPMLC))
		{
			return false;
		}
		if (!GAOMIEAAKID.Equals(FAGMGGJEEDO.GAOMIEAAKID))
		{
			return false;
		}
		if (!IJOBDMJAJJO.Equals(FAGMGGJEEDO.IJOBDMJAJJO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DAKPAFGIJNL.WriteTo(ref PIDKCNDGKEF, EEAMFKFKMJG);
		FONEGIMOFEO.WriteTo(ref PIDKCNDGKEF, CLNFHLIELCI);
		BNBOELCLBEA.WriteTo(ref PIDKCNDGKEF, DKAGKHJIEOA);
		IMPGIKEEPMM.WriteTo(ref PIDKCNDGKEF, MEKKANACKJM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBCJKIDFLND()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DAKPAFGIJNL.GetHashCode();
		num ^= ANMJCFHPMLC.GetHashCode();
		num ^= GAOMIEAAKID.GetHashCode();
		num ^= IJOBDMJAJJO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DAKPAFGIJNL.CalculateSize(EEAMFKFKMJG);
		num += FONEGIMOFEO.CalculateSize(CLNFHLIELCI);
		num += BNBOELCLBEA.CalculateSize(DKAGKHJIEOA);
		num += IMPGIKEEPMM.CalculateSize(MEKKANACKJM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
			case 10u:
				DAKPAFGIJNL.AddEntriesFrom(ref NJLELAOLJLP, EEAMFKFKMJG);
				break;
			case 18u:
				FONEGIMOFEO.AddEntriesFrom(ref NJLELAOLJLP, CLNFHLIELCI);
				break;
			case 26u:
				BNBOELCLBEA.AddEntriesFrom(ref NJLELAOLJLP, DKAGKHJIEOA);
				break;
			case 34u:
				IMPGIKEEPMM.AddEntriesFrom(ref NJLELAOLJLP, MEKKANACKJM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OBCJKIDFLND Clone()
	{
		return new OBCJKIDFLND(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBCJKIDFLND);
	}
}
