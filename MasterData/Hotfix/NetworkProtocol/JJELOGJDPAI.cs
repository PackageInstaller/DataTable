using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JJELOGJDPAI : IMessage<JJELOGJDPAI>, IMessage, IEquatable<JJELOGJDPAI>, IDeepCloneable<JJELOGJDPAI>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NECICODKBOO
	{
		public enum EIAOKPDBOGB
		{
			[OriginalName("none")]
			None,
			[OriginalName("dead_fight")]
			DeadFight,
			[OriginalName("point")]
			Point
		}
	}

	private static readonly MessageParser<JJELOGJDPAI> MMNJJHHIGGP = new MessageParser<JJELOGJDPAI>(() => new JJELOGJDPAI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMJABNLHMHK = 1;

	private NECICODKBOO.EIAOKPDBOGB KOKJCEFFHLA;

	public const int HHCEJBMCGII = 2;

	private static readonly FieldCodec<uint> LNPJBIHDLMB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CNENAJGKAFI = new RepeatedField<uint>();

	public const int PFGIDKHAFNJ = 3;

	private uint GMODKBIEBOB;

	public const int AKIFFNPPAFG = 4;

	private uint NKIIGPDIHGH;

	public const int JBEJHFCMLMN = 5;

	private long MJCDHJFGGIO;

	public const int EJFJMLKMMLD = 7;

	private LGNFKOAIFEJ KEHAIFJACBE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JJELOGJDPAI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NECICODKBOO.EIAOKPDBOGB ECCAGBJEMGF
	{
		get
		{
			return KOKJCEFFHLA;
		}
		set
		{
			KOKJCEFFHLA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FCHJBJPJHMK => CNENAJGKAFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMNIDAJHEMC
	{
		get
		{
			return GMODKBIEBOB;
		}
		set
		{
			GMODKBIEBOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EAANPPOHHHH
	{
		get
		{
			return NKIIGPDIHGH;
		}
		set
		{
			NKIIGPDIHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGNFKOAIFEJ BPMPMKBOPDJ
	{
		get
		{
			return KEHAIFJACBE;
		}
		set
		{
			KEHAIFJACBE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJELOGJDPAI Clone()
	{
		return new JJELOGJDPAI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJELOGJDPAI(JJELOGJDPAI FAGMGGJEEDO)
		: this()
	{
		KOKJCEFFHLA = FAGMGGJEEDO.KOKJCEFFHLA;
		CNENAJGKAFI = FAGMGGJEEDO.CNENAJGKAFI.Clone();
		GMODKBIEBOB = FAGMGGJEEDO.GMODKBIEBOB;
		NKIIGPDIHGH = FAGMGGJEEDO.NKIIGPDIHGH;
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		KEHAIFJACBE = FAGMGGJEEDO.KEHAIFJACBE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJELOGJDPAI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ECCAGBJEMGF != NECICODKBOO.EIAOKPDBOGB.None)
		{
			num ^= ECCAGBJEMGF.GetHashCode();
		}
		num ^= CNENAJGKAFI.GetHashCode();
		if (PMNIDAJHEMC != 0)
		{
			num ^= PMNIDAJHEMC.GetHashCode();
		}
		if (EAANPPOHHHH != 0)
		{
			num ^= EAANPPOHHHH.GetHashCode();
		}
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (BPMPMKBOPDJ != LGNFKOAIFEJ.RoomStart)
		{
			num ^= BPMPMKBOPDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJELOGJDPAI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ECCAGBJEMGF != NECICODKBOO.EIAOKPDBOGB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ECCAGBJEMGF);
		}
		num += CNENAJGKAFI.CalculateSize(LNPJBIHDLMB);
		if (PMNIDAJHEMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMNIDAJHEMC);
		}
		if (EAANPPOHHHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAANPPOHHHH);
		}
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
		}
		if (BPMPMKBOPDJ != LGNFKOAIFEJ.RoomStart)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BPMPMKBOPDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JJELOGJDPAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ECCAGBJEMGF != FAGMGGJEEDO.ECCAGBJEMGF)
		{
			return false;
		}
		if (!CNENAJGKAFI.Equals(FAGMGGJEEDO.CNENAJGKAFI))
		{
			return false;
		}
		if (PMNIDAJHEMC != FAGMGGJEEDO.PMNIDAJHEMC)
		{
			return false;
		}
		if (EAANPPOHHHH != FAGMGGJEEDO.EAANPPOHHHH)
		{
			return false;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (BPMPMKBOPDJ != FAGMGGJEEDO.BPMPMKBOPDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JJELOGJDPAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ECCAGBJEMGF != NECICODKBOO.EIAOKPDBOGB.None)
			{
				ECCAGBJEMGF = FAGMGGJEEDO.ECCAGBJEMGF;
			}
			CNENAJGKAFI.Add(FAGMGGJEEDO.CNENAJGKAFI);
			if (FAGMGGJEEDO.PMNIDAJHEMC != 0)
			{
				PMNIDAJHEMC = FAGMGGJEEDO.PMNIDAJHEMC;
			}
			if (FAGMGGJEEDO.EAANPPOHHHH != 0)
			{
				EAANPPOHHHH = FAGMGGJEEDO.EAANPPOHHHH;
			}
			if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
			{
				MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
			}
			if (FAGMGGJEEDO.BPMPMKBOPDJ != LGNFKOAIFEJ.RoomStart)
			{
				BPMPMKBOPDJ = FAGMGGJEEDO.BPMPMKBOPDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ECCAGBJEMGF != NECICODKBOO.EIAOKPDBOGB.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)ECCAGBJEMGF);
		}
		CNENAJGKAFI.WriteTo(ref PIDKCNDGKEF, LNPJBIHDLMB);
		if (PMNIDAJHEMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PMNIDAJHEMC);
		}
		if (EAANPPOHHHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EAANPPOHHHH);
		}
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
		}
		if (BPMPMKBOPDJ != LGNFKOAIFEJ.RoomStart)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteEnum((int)BPMPMKBOPDJ);
		}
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
				ECCAGBJEMGF = (NECICODKBOO.EIAOKPDBOGB)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
			case 18u:
				CNENAJGKAFI.AddEntriesFrom(ref NJLELAOLJLP, LNPJBIHDLMB);
				break;
			case 24u:
				PMNIDAJHEMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EAANPPOHHHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
				BPMPMKBOPDJ = (LGNFKOAIFEJ)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
