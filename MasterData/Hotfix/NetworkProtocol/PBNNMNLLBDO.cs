using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBNNMNLLBDO : IMessage<PBNNMNLLBDO>, IMessage, IEquatable<PBNNMNLLBDO>, IDeepCloneable<PBNNMNLLBDO>, IBufferMessage
{
	private static readonly MessageParser<PBNNMNLLBDO> MMNJJHHIGGP = new MessageParser<PBNNMNLLBDO>(() => new PBNNMNLLBDO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MAGOKFADIIP = 1;

	private uint FLJFLIKAKCJ;

	public const int IIAFOLNPJLE = 2;

	private long DHCOECEBOOA;

	public const int KEIAOINILNH = 3;

	private JNNOPMJGDFF JOFAABNOGLF;

	public const int MPEMJMLDCMC = 4;

	private static readonly FieldCodec<GCENHIFKCIF> JFFENANLLHA = FieldCodec.ForMessage(34u, GCENHIFKCIF.IDHIIDONIOL);

	private readonly RepeatedField<GCENHIFKCIF> PMCKPLIDMKN = new RepeatedField<GCENHIFKCIF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PBNNMNLLBDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HIEIAKBBOAE
	{
		get
		{
			return FLJFLIKAKCJ;
		}
		set
		{
			FLJFLIKAKCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NNABKFKCLGO
	{
		get
		{
			return DHCOECEBOOA;
		}
		set
		{
			DHCOECEBOOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNNOPMJGDFF LELMNNBJEFA
	{
		get
		{
			return JOFAABNOGLF;
		}
		set
		{
			JOFAABNOGLF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GCENHIFKCIF> BPAMDEBIHLO => PMCKPLIDMKN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HIEIAKBBOAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIEIAKBBOAE);
		}
		if (NNABKFKCLGO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NNABKFKCLGO);
		}
		if (JOFAABNOGLF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LELMNNBJEFA);
		}
		num += PMCKPLIDMKN.CalculateSize(JFFENANLLHA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBNNMNLLBDO(PBNNMNLLBDO FAGMGGJEEDO)
		: this()
	{
		FLJFLIKAKCJ = FAGMGGJEEDO.FLJFLIKAKCJ;
		DHCOECEBOOA = FAGMGGJEEDO.DHCOECEBOOA;
		JOFAABNOGLF = ((FAGMGGJEEDO.JOFAABNOGLF != null) ? FAGMGGJEEDO.JOFAABNOGLF.Clone() : null);
		PMCKPLIDMKN = FAGMGGJEEDO.PMCKPLIDMKN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PBNNMNLLBDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HIEIAKBBOAE != FAGMGGJEEDO.HIEIAKBBOAE)
		{
			return false;
		}
		if (NNABKFKCLGO != FAGMGGJEEDO.NNABKFKCLGO)
		{
			return false;
		}
		if (!object.Equals(LELMNNBJEFA, FAGMGGJEEDO.LELMNNBJEFA))
		{
			return false;
		}
		if (!PMCKPLIDMKN.Equals(FAGMGGJEEDO.PMCKPLIDMKN))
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
		if (HIEIAKBBOAE != 0)
		{
			num ^= HIEIAKBBOAE.GetHashCode();
		}
		if (NNABKFKCLGO != 0L)
		{
			num ^= NNABKFKCLGO.GetHashCode();
		}
		if (JOFAABNOGLF != null)
		{
			num ^= LELMNNBJEFA.GetHashCode();
		}
		num ^= PMCKPLIDMKN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBNNMNLLBDO()
	{
	}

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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				HIEIAKBBOAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NNABKFKCLGO = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				if (JOFAABNOGLF == null)
				{
					LELMNNBJEFA = new JNNOPMJGDFF();
				}
				NJLELAOLJLP.ReadMessage(LELMNNBJEFA);
				break;
			case 34u:
				PMCKPLIDMKN.AddEntriesFrom(ref NJLELAOLJLP, JFFENANLLHA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBNNMNLLBDO Clone()
	{
		return new PBNNMNLLBDO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HIEIAKBBOAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HIEIAKBBOAE);
		}
		if (NNABKFKCLGO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(NNABKFKCLGO);
		}
		if (JOFAABNOGLF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LELMNNBJEFA);
		}
		PMCKPLIDMKN.WriteTo(ref PIDKCNDGKEF, JFFENANLLHA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PBNNMNLLBDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HIEIAKBBOAE != 0)
		{
			HIEIAKBBOAE = FAGMGGJEEDO.HIEIAKBBOAE;
		}
		if (FAGMGGJEEDO.NNABKFKCLGO != 0L)
		{
			NNABKFKCLGO = FAGMGGJEEDO.NNABKFKCLGO;
		}
		if (FAGMGGJEEDO.JOFAABNOGLF != null)
		{
			if (JOFAABNOGLF == null)
			{
				LELMNNBJEFA = new JNNOPMJGDFF();
			}
			LELMNNBJEFA.MergeFrom(FAGMGGJEEDO.LELMNNBJEFA);
		}
		PMCKPLIDMKN.Add(FAGMGGJEEDO.PMCKPLIDMKN);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBNNMNLLBDO);
	}
}
