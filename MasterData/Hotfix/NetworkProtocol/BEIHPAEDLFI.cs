using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BEIHPAEDLFI : IMessage<BEIHPAEDLFI>, IMessage, IEquatable<BEIHPAEDLFI>, IDeepCloneable<BEIHPAEDLFI>, IBufferMessage
{
	private static readonly MessageParser<BEIHPAEDLFI> MMNJJHHIGGP = new MessageParser<BEIHPAEDLFI>(() => new BEIHPAEDLFI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CNOGEMFGBEA = 1;

	private static readonly FieldCodec<uint> IBIPGOBIOMI = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> KHCKAAKLLMJ = new RepeatedField<uint>();

	public const int POKNDJPNEID = 2;

	private static readonly MapField<uint, uint>.Codec IMEABBCHJFK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> CAEBDFLOPLC = new MapField<uint, uint>();

	public const int LGNNCMDMNOJ = 3;

	private static readonly FieldCodec<uint> DAMMPOBILNA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PIIDICCOOMI = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BEIHPAEDLFI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovStageReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JCOOMJPBNFA => KHCKAAKLLMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GAKKCIFJKKO => CAEBDFLOPLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FGJEIPOIONN => PIIDICCOOMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KHCKAAKLLMJ.WriteTo(ref PIDKCNDGKEF, IBIPGOBIOMI);
		CAEBDFLOPLC.WriteTo(ref PIDKCNDGKEF, IMEABBCHJFK);
		PIIDICCOOMI.WriteTo(ref PIDKCNDGKEF, DAMMPOBILNA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KHCKAAKLLMJ.CalculateSize(IBIPGOBIOMI);
		num += CAEBDFLOPLC.CalculateSize(IMEABBCHJFK);
		num += PIIDICCOOMI.CalculateSize(DAMMPOBILNA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				KHCKAAKLLMJ.AddEntriesFrom(ref NJLELAOLJLP, IBIPGOBIOMI);
				break;
			case 18u:
				CAEBDFLOPLC.AddEntriesFrom(ref NJLELAOLJLP, IMEABBCHJFK);
				break;
			case 24u:
			case 26u:
				PIIDICCOOMI.AddEntriesFrom(ref NJLELAOLJLP, DAMMPOBILNA);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEIHPAEDLFI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEIHPAEDLFI(BEIHPAEDLFI FAGMGGJEEDO)
		: this()
	{
		KHCKAAKLLMJ = FAGMGGJEEDO.KHCKAAKLLMJ.Clone();
		CAEBDFLOPLC = FAGMGGJEEDO.CAEBDFLOPLC.Clone();
		PIIDICCOOMI = FAGMGGJEEDO.PIIDICCOOMI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BEIHPAEDLFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KHCKAAKLLMJ.Equals(FAGMGGJEEDO.KHCKAAKLLMJ))
		{
			return false;
		}
		if (!GAKKCIFJKKO.Equals(FAGMGGJEEDO.GAKKCIFJKKO))
		{
			return false;
		}
		if (!PIIDICCOOMI.Equals(FAGMGGJEEDO.PIIDICCOOMI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KHCKAAKLLMJ.GetHashCode();
		num ^= GAKKCIFJKKO.GetHashCode();
		num ^= PIIDICCOOMI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEIHPAEDLFI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BEIHPAEDLFI Clone()
	{
		return new BEIHPAEDLFI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BEIHPAEDLFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KHCKAAKLLMJ.Add(FAGMGGJEEDO.KHCKAAKLLMJ);
			CAEBDFLOPLC.Add(FAGMGGJEEDO.CAEBDFLOPLC);
			PIIDICCOOMI.Add(FAGMGGJEEDO.PIIDICCOOMI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
