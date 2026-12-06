using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNDOCCFLNND : IMessage<KNDOCCFLNND>, IMessage, IEquatable<KNDOCCFLNND>, IDeepCloneable<KNDOCCFLNND>, IBufferMessage
{
	private static readonly MessageParser<KNDOCCFLNND> MMNJJHHIGGP = new MessageParser<KNDOCCFLNND>(() => new KNDOCCFLNND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CIMBECBEKCG = 1;

	private LKLLHFJLLHI JHBFGMCKEMA;

	public const int CNKOBKDCNJN = 2;

	private static readonly MapField<long, ANCOLIDHGEB>.Codec GCEMBEDKHDE = new MapField<long, ANCOLIDHGEB>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, ANCOLIDHGEB.IDHIIDONIOL), 18u);

	private readonly MapField<long, ANCOLIDHGEB> JPBHENFAILP = new MapField<long, ANCOLIDHGEB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KNDOCCFLNND> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(19);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKLLHFJLLHI PLMEBHMAGNF
	{
		get
		{
			return JHBFGMCKEMA;
		}
		set
		{
			JHBFGMCKEMA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<long, ANCOLIDHGEB> CJFIBLPMPJH => JPBHENFAILP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JHBFGMCKEMA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PLMEBHMAGNF);
		}
		num += JPBHENFAILP.CalculateSize(GCEMBEDKHDE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNDOCCFLNND);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JHBFGMCKEMA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(PLMEBHMAGNF);
		}
		JPBHENFAILP.WriteTo(ref PIDKCNDGKEF, GCEMBEDKHDE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JHBFGMCKEMA != null)
		{
			num ^= PLMEBHMAGNF.GetHashCode();
		}
		num ^= CJFIBLPMPJH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KNDOCCFLNND(KNDOCCFLNND FAGMGGJEEDO)
		: this()
	{
		JHBFGMCKEMA = ((FAGMGGJEEDO.JHBFGMCKEMA != null) ? FAGMGGJEEDO.JHBFGMCKEMA.Clone() : null);
		JPBHENFAILP = FAGMGGJEEDO.JPBHENFAILP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KNDOCCFLNND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(PLMEBHMAGNF, FAGMGGJEEDO.PLMEBHMAGNF))
		{
			return false;
		}
		if (!CJFIBLPMPJH.Equals(FAGMGGJEEDO.CJFIBLPMPJH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KNDOCCFLNND Clone()
	{
		return new KNDOCCFLNND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KNDOCCFLNND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JHBFGMCKEMA != null)
		{
			if (JHBFGMCKEMA == null)
			{
				PLMEBHMAGNF = new LKLLHFJLLHI();
			}
			PLMEBHMAGNF.MergeFrom(FAGMGGJEEDO.PLMEBHMAGNF);
		}
		JPBHENFAILP.Add(FAGMGGJEEDO.JPBHENFAILP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KNDOCCFLNND()
	{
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
				if (JHBFGMCKEMA == null)
				{
					PLMEBHMAGNF = new LKLLHFJLLHI();
				}
				NJLELAOLJLP.ReadMessage(PLMEBHMAGNF);
				break;
			case 18u:
				JPBHENFAILP.AddEntriesFrom(ref NJLELAOLJLP, GCEMBEDKHDE);
				break;
			}
		}
	}
}
