using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PDMPJIFHBEJ : IMessage<PDMPJIFHBEJ>, IMessage, IEquatable<PDMPJIFHBEJ>, IDeepCloneable<PDMPJIFHBEJ>, IBufferMessage
{
	private static readonly MessageParser<PDMPJIFHBEJ> MMNJJHHIGGP = new MessageParser<PDMPJIFHBEJ>(() => new PDMPJIFHBEJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGIFCGLEFMG = 1;

	private static readonly FieldCodec<ALFOOBAFOFO> AALJFJKFDIM = FieldCodec.ForMessage(10u, ALFOOBAFOFO.IDHIIDONIOL);

	private readonly RepeatedField<ALFOOBAFOFO> NIGFGKAAPNJ = new RepeatedField<ALFOOBAFOFO>();

	public const int PCNEDOENKHE = 2;

	private uint GCMBJGNLBAE;

	public const int FNCIPJCFMOG = 8;

	private static readonly FieldCodec<uint> KMPGBGIBGIB = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> NAHCFFAIMCN = new RepeatedField<uint>();

	public const int DMBGCLJPBCJ = 9;

	private uint MKBNPCANBHA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PDMPJIFHBEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ALFOOBAFOFO> AEFJFPLMFGH => NIGFGKAAPNJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GONIKGJDNIG
	{
		get
		{
			return GCMBJGNLBAE;
		}
		set
		{
			GCMBJGNLBAE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NGLIEHDDKGI => NAHCFFAIMCN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CHEGOANNDAA
	{
		get
		{
			return MKBNPCANBHA;
		}
		set
		{
			MKBNPCANBHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NIGFGKAAPNJ.WriteTo(ref PIDKCNDGKEF, AALJFJKFDIM);
		if (GONIKGJDNIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GONIKGJDNIG);
		}
		NAHCFFAIMCN.WriteTo(ref PIDKCNDGKEF, KMPGBGIBGIB);
		if (CHEGOANNDAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CHEGOANNDAA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PDMPJIFHBEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NIGFGKAAPNJ.Add(FAGMGGJEEDO.NIGFGKAAPNJ);
			if (FAGMGGJEEDO.GONIKGJDNIG != 0)
			{
				GONIKGJDNIG = FAGMGGJEEDO.GONIKGJDNIG;
			}
			NAHCFFAIMCN.Add(FAGMGGJEEDO.NAHCFFAIMCN);
			if (FAGMGGJEEDO.CHEGOANNDAA != 0)
			{
				CHEGOANNDAA = FAGMGGJEEDO.CHEGOANNDAA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDMPJIFHBEJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDMPJIFHBEJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PDMPJIFHBEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NIGFGKAAPNJ.Equals(FAGMGGJEEDO.NIGFGKAAPNJ))
		{
			return false;
		}
		if (GONIKGJDNIG != FAGMGGJEEDO.GONIKGJDNIG)
		{
			return false;
		}
		if (!NAHCFFAIMCN.Equals(FAGMGGJEEDO.NAHCFFAIMCN))
		{
			return false;
		}
		if (CHEGOANNDAA != FAGMGGJEEDO.CHEGOANNDAA)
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
		num ^= NIGFGKAAPNJ.GetHashCode();
		if (GONIKGJDNIG != 0)
		{
			num ^= GONIKGJDNIG.GetHashCode();
		}
		num ^= NAHCFFAIMCN.GetHashCode();
		if (CHEGOANNDAA != 0)
		{
			num ^= CHEGOANNDAA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NIGFGKAAPNJ.CalculateSize(AALJFJKFDIM);
		if (GONIKGJDNIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GONIKGJDNIG);
		}
		num += NAHCFFAIMCN.CalculateSize(KMPGBGIBGIB);
		if (CHEGOANNDAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHEGOANNDAA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PDMPJIFHBEJ(PDMPJIFHBEJ FAGMGGJEEDO)
		: this()
	{
		NIGFGKAAPNJ = FAGMGGJEEDO.NIGFGKAAPNJ.Clone();
		GCMBJGNLBAE = FAGMGGJEEDO.GCMBJGNLBAE;
		NAHCFFAIMCN = FAGMGGJEEDO.NAHCFFAIMCN.Clone();
		MKBNPCANBHA = FAGMGGJEEDO.MKBNPCANBHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NIGFGKAAPNJ.AddEntriesFrom(ref NJLELAOLJLP, AALJFJKFDIM);
				break;
			case 16u:
				GONIKGJDNIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				NAHCFFAIMCN.AddEntriesFrom(ref NJLELAOLJLP, KMPGBGIBGIB);
				break;
			case 72u:
				CHEGOANNDAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDMPJIFHBEJ Clone()
	{
		return new PDMPJIFHBEJ(this);
	}
}
