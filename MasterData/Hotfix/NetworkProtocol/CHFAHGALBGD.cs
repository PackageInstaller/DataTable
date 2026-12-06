using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CHFAHGALBGD : IMessage<CHFAHGALBGD>, IMessage, IEquatable<CHFAHGALBGD>, IDeepCloneable<CHFAHGALBGD>, IBufferMessage
{
	private static readonly MessageParser<CHFAHGALBGD> MMNJJHHIGGP = new MessageParser<CHFAHGALBGD>(() => new CHFAHGALBGD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EDEPKCKJCJC = 1;

	private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

	public const int LKPBJFDBGIJ = 2;

	private static readonly MapField<uint, CEAEFDODDFO>.Codec LOGPEKHBDLM = new MapField<uint, CEAEFDODDFO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, CEAEFDODDFO> BBNALJPIKLN = new MapField<uint, CEAEFDODDFO>();

	public const int GFKLECCBDGP = 3;

	private JPEDFOIMGAC PENFAAJFOMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CHFAHGALBGD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AILLJFKNAEJ => CJHLLCFFFDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CEAEFDODDFO> NNLNCDFHMCM => BBNALJPIKLN;

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPEDFOIMGAC CACGPGKNONM
	{
		get
		{
			return PENFAAJFOMJ;
		}
		set
		{
			PENFAAJFOMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
		num += BBNALJPIKLN.CalculateSize(LOGPEKHBDLM);
		if (PENFAAJFOMJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CACGPGKNONM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHFAHGALBGD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CHFAHGALBGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
		{
			return false;
		}
		if (!NNLNCDFHMCM.Equals(FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (!object.Equals(CACGPGKNONM, FAGMGGJEEDO.CACGPGKNONM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CJHLLCFFFDP.GetHashCode();
		num ^= NNLNCDFHMCM.GetHashCode();
		if (PENFAAJFOMJ != null)
		{
			num ^= CACGPGKNONM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHFAHGALBGD(CHFAHGALBGD FAGMGGJEEDO)
		: this()
	{
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		PENFAAJFOMJ = ((FAGMGGJEEDO.PENFAAJFOMJ != null) ? FAGMGGJEEDO.PENFAAJFOMJ.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
				break;
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, LOGPEKHBDLM);
				break;
			case 26u:
				if (PENFAAJFOMJ == null)
				{
					CACGPGKNONM = new JPEDFOIMGAC();
				}
				NJLELAOLJLP.ReadMessage(CACGPGKNONM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CHFAHGALBGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.PENFAAJFOMJ != null)
		{
			if (PENFAAJFOMJ == null)
			{
				CACGPGKNONM = new JPEDFOIMGAC();
			}
			CACGPGKNONM.MergeFrom(FAGMGGJEEDO.CACGPGKNONM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CHFAHGALBGD Clone()
	{
		return new CHFAHGALBGD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHFAHGALBGD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, LOGPEKHBDLM);
		if (PENFAAJFOMJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CACGPGKNONM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
