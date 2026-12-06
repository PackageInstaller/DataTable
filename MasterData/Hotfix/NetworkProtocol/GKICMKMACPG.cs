using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GKICMKMACPG : IMessage<GKICMKMACPG>, IMessage, IEquatable<GKICMKMACPG>, IDeepCloneable<GKICMKMACPG>, IBufferMessage
{
	private static readonly MessageParser<GKICMKMACPG> MMNJJHHIGGP = new MessageParser<GKICMKMACPG>(() => new GKICMKMACPG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOFOOCMELHL = 1;

	private AKCLPOGBPOE GBGPLEHNEID;

	public const int LKPBJFDBGIJ = 2;

	private static readonly FieldCodec<EGMMMMEOFLE> CDJAKNNAJPL = FieldCodec.ForMessage(18u, EGMMMMEOFLE.IDHIIDONIOL);

	private readonly RepeatedField<EGMMMMEOFLE> BBNALJPIKLN = new RepeatedField<EGMMMMEOFLE>();

	public const int BIEOJOFPEEH = 3;

	private static readonly FieldCodec<MEJIDMNBFLE> MHMDCOCEGBC = FieldCodec.ForMessage(26u, MEJIDMNBFLE.IDHIIDONIOL);

	private readonly RepeatedField<MEJIDMNBFLE> MJOHDLJGANJ = new RepeatedField<MEJIDMNBFLE>();

	public const int OGPMEBOAOFE = 4;

	private LABNGFGKDCC FCDIIJNIDOH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GKICMKMACPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKCLPOGBPOE NEPGIDBICHN
	{
		get
		{
			return GBGPLEHNEID;
		}
		set
		{
			GBGPLEHNEID = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EGMMMMEOFLE> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MEJIDMNBFLE> DIKIAIPKKEG => MJOHDLJGANJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LABNGFGKDCC GNLNHHKFKNG
	{
		get
		{
			return FCDIIJNIDOH;
		}
		set
		{
			FCDIIJNIDOH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GBGPLEHNEID != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += MJOHDLJGANJ.CalculateSize(MHMDCOCEGBC);
		if (FCDIIJNIDOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNLNHHKFKNG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKICMKMACPG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKICMKMACPG(GKICMKMACPG FAGMGGJEEDO)
		: this()
	{
		GBGPLEHNEID = ((FAGMGGJEEDO.GBGPLEHNEID != null) ? FAGMGGJEEDO.GBGPLEHNEID.Clone() : null);
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		FCDIIJNIDOH = ((FAGMGGJEEDO.FCDIIJNIDOH != null) ? FAGMGGJEEDO.FCDIIJNIDOH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GBGPLEHNEID != null)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= MJOHDLJGANJ.GetHashCode();
		if (FCDIIJNIDOH != null)
		{
			num ^= GNLNHHKFKNG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GBGPLEHNEID != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, MHMDCOCEGBC);
		if (FCDIIJNIDOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GNLNHHKFKNG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GKICMKMACPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!MJOHDLJGANJ.Equals(FAGMGGJEEDO.MJOHDLJGANJ))
		{
			return false;
		}
		if (!object.Equals(GNLNHHKFKNG, FAGMGGJEEDO.GNLNHHKFKNG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GKICMKMACPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GBGPLEHNEID != null)
		{
			if (GBGPLEHNEID == null)
			{
				NEPGIDBICHN = new AKCLPOGBPOE();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
		if (FAGMGGJEEDO.FCDIIJNIDOH != null)
		{
			if (FCDIIJNIDOH == null)
			{
				GNLNHHKFKNG = new LABNGFGKDCC();
			}
			GNLNHHKFKNG.MergeFrom(FAGMGGJEEDO.GNLNHHKFKNG);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
				if (GBGPLEHNEID == null)
				{
					NEPGIDBICHN = new AKCLPOGBPOE();
				}
				NJLELAOLJLP.ReadMessage(NEPGIDBICHN);
				break;
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 26u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, MHMDCOCEGBC);
				break;
			case 34u:
				if (FCDIIJNIDOH == null)
				{
					GNLNHHKFKNG = new LABNGFGKDCC();
				}
				NJLELAOLJLP.ReadMessage(GNLNHHKFKNG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GKICMKMACPG Clone()
	{
		return new GKICMKMACPG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKICMKMACPG);
	}
}
