using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BIFIEAONFAC : IMessage<BIFIEAONFAC>, IMessage, IEquatable<BIFIEAONFAC>, IDeepCloneable<BIFIEAONFAC>, IBufferMessage
{
	private static readonly MessageParser<BIFIEAONFAC> MMNJJHHIGGP = new MessageParser<BIFIEAONFAC>(() => new BIFIEAONFAC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BMECNJODHDL = 1;

	private static readonly FieldCodec<uint> JJOAAOOOMOE = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> AECKBIGEALN = new RepeatedField<uint>();

	public const int NKGFCKHKEFK = 2;

	private static readonly FieldCodec<KFKOCFMOPPE> KAMDKDHJFDP = FieldCodec.ForMessage(18u, KFKOCFMOPPE.IDHIIDONIOL);

	private readonly RepeatedField<KFKOCFMOPPE> GNKMAGFFCMF = new RepeatedField<KFKOCFMOPPE>();

	public const int KEJPAKENLAC = 3;

	private CKHMJKLPJFL BFPGEKGLIDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BIFIEAONFAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BLBICEMLHNO => AECKBIGEALN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KFKOCFMOPPE> HJLDJKIBKHH => GNKMAGFFCMF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKHMJKLPJFL PJLNFKOELJF
	{
		get
		{
			return BFPGEKGLIDO;
		}
		set
		{
			BFPGEKGLIDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIFIEAONFAC);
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
				AECKBIGEALN.AddEntriesFrom(ref NJLELAOLJLP, JJOAAOOOMOE);
				break;
			case 18u:
				GNKMAGFFCMF.AddEntriesFrom(ref NJLELAOLJLP, KAMDKDHJFDP);
				break;
			case 26u:
				if (BFPGEKGLIDO == null)
				{
					PJLNFKOELJF = new CKHMJKLPJFL();
				}
				NJLELAOLJLP.ReadMessage(PJLNFKOELJF);
				break;
			}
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
	public bool Equals(BIFIEAONFAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AECKBIGEALN.Equals(FAGMGGJEEDO.AECKBIGEALN))
		{
			return false;
		}
		if (!GNKMAGFFCMF.Equals(FAGMGGJEEDO.GNKMAGFFCMF))
		{
			return false;
		}
		if (!object.Equals(PJLNFKOELJF, FAGMGGJEEDO.PJLNFKOELJF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIFIEAONFAC Clone()
	{
		return new BIFIEAONFAC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AECKBIGEALN.WriteTo(ref PIDKCNDGKEF, JJOAAOOOMOE);
		GNKMAGFFCMF.WriteTo(ref PIDKCNDGKEF, KAMDKDHJFDP);
		if (BFPGEKGLIDO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PJLNFKOELJF);
		}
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
		num ^= AECKBIGEALN.GetHashCode();
		num ^= GNKMAGFFCMF.GetHashCode();
		if (BFPGEKGLIDO != null)
		{
			num ^= PJLNFKOELJF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BIFIEAONFAC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AECKBIGEALN.CalculateSize(JJOAAOOOMOE);
		num += GNKMAGFFCMF.CalculateSize(KAMDKDHJFDP);
		if (BFPGEKGLIDO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PJLNFKOELJF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIFIEAONFAC(BIFIEAONFAC FAGMGGJEEDO)
		: this()
	{
		AECKBIGEALN = FAGMGGJEEDO.AECKBIGEALN.Clone();
		GNKMAGFFCMF = FAGMGGJEEDO.GNKMAGFFCMF.Clone();
		BFPGEKGLIDO = ((FAGMGGJEEDO.BFPGEKGLIDO != null) ? FAGMGGJEEDO.BFPGEKGLIDO.Clone() : null);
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
	public void MergeFrom(BIFIEAONFAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		AECKBIGEALN.Add(FAGMGGJEEDO.AECKBIGEALN);
		GNKMAGFFCMF.Add(FAGMGGJEEDO.GNKMAGFFCMF);
		if (FAGMGGJEEDO.BFPGEKGLIDO != null)
		{
			if (BFPGEKGLIDO == null)
			{
				PJLNFKOELJF = new CKHMJKLPJFL();
			}
			PJLNFKOELJF.MergeFrom(FAGMGGJEEDO.PJLNFKOELJF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
