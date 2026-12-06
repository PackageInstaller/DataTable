using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNHCCGEKLNN : IMessage<FNHCCGEKLNN>, IMessage, IEquatable<FNHCCGEKLNN>, IDeepCloneable<FNHCCGEKLNN>, IBufferMessage
{
	private static readonly MessageParser<FNHCCGEKLNN> MMNJJHHIGGP = new MessageParser<FNHCCGEKLNN>(() => new FNHCCGEKLNN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBOOAHDCEKD = 1;

	private long EHCKIMFKAOK;

	public const int DLEEOODBAGC = 2;

	private long AJJIKCDCINM;

	public const int GLMMHLCHFEB = 3;

	private static readonly MapField<int, int>.Codec IOBNGDBNAED = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> MFPLMNBHNEG = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FNHCCGEKLNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AEAEIKDDGHD
	{
		get
		{
			return AJJIKCDCINM;
		}
		set
		{
			AJJIKCDCINM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> IGBKEHKKDMN => MFPLMNBHNEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FNHCCGEKLNN Clone()
	{
		return new FNHCCGEKLNN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBLLANIANHO != 0L)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (AEAEIKDDGHD != 0L)
		{
			num ^= AEAEIKDDGHD.GetHashCode();
		}
		num ^= IGBKEHKKDMN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HBLLANIANHO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(HBLLANIANHO);
		}
		if (AEAEIKDDGHD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(AEAEIKDDGHD);
		}
		MFPLMNBHNEG.WriteTo(ref PIDKCNDGKEF, IOBNGDBNAED);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				HBLLANIANHO = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				AEAEIKDDGHD = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				MFPLMNBHNEG.AddEntriesFrom(ref NJLELAOLJLP, IOBNGDBNAED);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HBLLANIANHO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HBLLANIANHO);
		}
		if (AEAEIKDDGHD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AEAEIKDDGHD);
		}
		num += MFPLMNBHNEG.CalculateSize(IOBNGDBNAED);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNHCCGEKLNN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNHCCGEKLNN(FNHCCGEKLNN FAGMGGJEEDO)
		: this()
	{
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		AJJIKCDCINM = FAGMGGJEEDO.AJJIKCDCINM;
		MFPLMNBHNEG = FAGMGGJEEDO.MFPLMNBHNEG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FNHCCGEKLNN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FNHCCGEKLNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HBLLANIANHO != 0L)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
			if (FAGMGGJEEDO.AEAEIKDDGHD != 0L)
			{
				AEAEIKDDGHD = FAGMGGJEEDO.AEAEIKDDGHD;
			}
			MFPLMNBHNEG.Add(FAGMGGJEEDO.MFPLMNBHNEG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public bool Equals(FNHCCGEKLNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (AEAEIKDDGHD != FAGMGGJEEDO.AEAEIKDDGHD)
		{
			return false;
		}
		if (!IGBKEHKKDMN.Equals(FAGMGGJEEDO.IGBKEHKKDMN))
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
}
