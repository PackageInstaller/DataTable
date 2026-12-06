using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PIKECEOLBED : IMessage<PIKECEOLBED>, IMessage, IEquatable<PIKECEOLBED>, IDeepCloneable<PIKECEOLBED>, IBufferMessage
{
	private static readonly MessageParser<PIKECEOLBED> MMNJJHHIGGP = new MessageParser<PIKECEOLBED>(() => new PIKECEOLBED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FBHJFMPKFJI = 1;

	private uint LECGHCBBJJC;

	public const int BPGHPFIOLFJ = 2;

	private uint BLGFJPIEIEI;

	public const int GBDHDCOKKAH = 3;

	private uint HCOJDKJBFPP;

	public const int DMAMLEABGCI = 4;

	private static readonly FieldCodec<uint> LDEEEHMKNPF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GGJONNFONBN = new RepeatedField<uint>();

	public const int PNOFBLHLOIM = 5;

	private uint ENGLNJNNAOJ;

	public const int JKDIFLCEFCE = 6;

	private uint AJCAOLCPKLJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PIKECEOLBED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(123);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GGOACJOHDGJ => GGJONNFONBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BDFOCHGIHLA
	{
		get
		{
			return AJCAOLCPKLJ;
		}
		set
		{
			AJCAOLCPKLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIKECEOLBED Clone()
	{
		return new PIKECEOLBED(this);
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
				JJEIJPAPPME = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				GGJONNFONBN.AddEntriesFrom(ref NJLELAOLJLP, LDEEEHMKNPF);
				break;
			case 40u:
				OFCHBADIANN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BDFOCHGIHLA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIKECEOLBED()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JJEIJPAPPME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJEIJPAPPME);
		}
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		num += GGJONNFONBN.CalculateSize(LDEEEHMKNPF);
		if (OFCHBADIANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFCHBADIANN);
		}
		if (BDFOCHGIHLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDFOCHGIHLA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void MergeFrom(PIKECEOLBED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JJEIJPAPPME != 0)
			{
				JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
			}
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			GGJONNFONBN.Add(FAGMGGJEEDO.GGJONNFONBN);
			if (FAGMGGJEEDO.OFCHBADIANN != 0)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.BDFOCHGIHLA != 0)
			{
				BDFOCHGIHLA = FAGMGGJEEDO.BDFOCHGIHLA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PIKECEOLBED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (!GGJONNFONBN.Equals(FAGMGGJEEDO.GGJONNFONBN))
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (BDFOCHGIHLA != FAGMGGJEEDO.BDFOCHGIHLA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JJEIJPAPPME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JJEIJPAPPME);
		}
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		GGJONNFONBN.WriteTo(ref PIDKCNDGKEF, LDEEEHMKNPF);
		if (OFCHBADIANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OFCHBADIANN);
		}
		if (BDFOCHGIHLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BDFOCHGIHLA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JJEIJPAPPME != 0)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		num ^= GGJONNFONBN.GetHashCode();
		if (OFCHBADIANN != 0)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (BDFOCHGIHLA != 0)
		{
			num ^= BDFOCHGIHLA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIKECEOLBED(PIKECEOLBED FAGMGGJEEDO)
		: this()
	{
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		GGJONNFONBN = FAGMGGJEEDO.GGJONNFONBN.Clone();
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		AJCAOLCPKLJ = FAGMGGJEEDO.AJCAOLCPKLJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIKECEOLBED);
	}
}
