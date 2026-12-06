using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HAOKKCHFLJP : IMessage<HAOKKCHFLJP>, IMessage, IEquatable<HAOKKCHFLJP>, IDeepCloneable<HAOKKCHFLJP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HAOKKCHFLJP> MMNJJHHIGGP = new MessageParser<HAOKKCHFLJP>(() => new HAOKKCHFLJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IPFLCKFIDLB = 1;

	private static readonly FieldCodec<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC> CJPCPKFDEOF = FieldCodec.ForMessage(10u, MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC.IDHIIDONIOL);

	private readonly RepeatedField<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC> BADEPGACCMI = new RepeatedField<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HAOKKCHFLJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(104);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MIKPAJLPGAL.NHBMOLLDOMK.LENGICIPMAC> CPBCCELOMJJ => BADEPGACCMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				BADEPGACCMI.AddEntriesFrom(ref NJLELAOLJLP, CJPCPKFDEOF);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BADEPGACCMI.CalculateSize(CJPCPKFDEOF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HAOKKCHFLJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BADEPGACCMI.Equals(FAGMGGJEEDO.BADEPGACCMI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAOKKCHFLJP(HAOKKCHFLJP FAGMGGJEEDO)
		: this()
	{
		BADEPGACCMI = FAGMGGJEEDO.BADEPGACCMI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAOKKCHFLJP Clone()
	{
		return new HAOKKCHFLJP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAOKKCHFLJP);
	}

	public uint KGGCAEPMFHB()
	{
		return 25001u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HAOKKCHFLJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BADEPGACCMI.Add(FAGMGGJEEDO.BADEPGACCMI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BADEPGACCMI.WriteTo(ref PIDKCNDGKEF, CJPCPKFDEOF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAOKKCHFLJP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BADEPGACCMI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
