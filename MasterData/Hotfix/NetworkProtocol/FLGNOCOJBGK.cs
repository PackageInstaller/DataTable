using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FLGNOCOJBGK : IMessage<FLGNOCOJBGK>, IMessage, IEquatable<FLGNOCOJBGK>, IDeepCloneable<FLGNOCOJBGK>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class JDMJHNDKKEA
	{
		public enum AGLOHJMFIBK
		{
			[OriginalName("Rank_Friend")]
			RankFriend,
			[OriginalName("Rank_Guild")]
			RankGuild,
			[OriginalName("Rank_Gun")]
			RankGun
		}
	}

	private static readonly MessageParser<FLGNOCOJBGK> MMNJJHHIGGP = new MessageParser<FLGNOCOJBGK>(() => new FLGNOCOJBGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int LOAPFBHDOMJ = 2;

	private JDMJHNDKKEA.AGLOHJMFIBK OBENDHOHDBJ;

	public const int LCJPNNJFHIK = 3;

	private static readonly FieldCodec<ulong> FHPEGJFFICH = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> LDLIPNNPKLG = new RepeatedField<ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FLGNOCOJBGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(161);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNOHJEEMEFI
	{
		get
		{
			return BKCCNFJGMBC;
		}
		set
		{
			BKCCNFJGMBC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDMJHNDKKEA.AGLOHJMFIBK AHLAFIEFBED
	{
		get
		{
			return OBENDHOHDBJ;
		}
		set
		{
			OBENDHOHDBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> DCJJADHDICH => LDLIPNNPKLG;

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
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AHLAFIEFBED = (JDMJHNDKKEA.AGLOHJMFIBK)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
			case 26u:
				LDLIPNNPKLG.AddEntriesFrom(ref NJLELAOLJLP, FHPEGJFFICH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLGNOCOJBGK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FLGNOCOJBGK(FLGNOCOJBGK FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		LDLIPNNPKLG = FAGMGGJEEDO.LDLIPNNPKLG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FLGNOCOJBGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
			{
				CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
			}
			if (FAGMGGJEEDO.AHLAFIEFBED != JDMJHNDKKEA.AGLOHJMFIBK.RankFriend)
			{
				AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
			}
			LDLIPNNPKLG.Add(FAGMGGJEEDO.LDLIPNNPKLG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (AHLAFIEFBED != JDMJHNDKKEA.AGLOHJMFIBK.RankFriend)
		{
			num ^= AHLAFIEFBED.GetHashCode();
		}
		num ^= LDLIPNNPKLG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (AHLAFIEFBED != JDMJHNDKKEA.AGLOHJMFIBK.RankFriend)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AHLAFIEFBED);
		}
		num += LDLIPNNPKLG.CalculateSize(FHPEGJFFICH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29048u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (AHLAFIEFBED != JDMJHNDKKEA.AGLOHJMFIBK.RankFriend)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)AHLAFIEFBED);
		}
		LDLIPNNPKLG.WriteTo(ref PIDKCNDGKEF, FHPEGJFFICH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FLGNOCOJBGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CNOHJEEMEFI != FAGMGGJEEDO.CNOHJEEMEFI)
		{
			return false;
		}
		if (AHLAFIEFBED != FAGMGGJEEDO.AHLAFIEFBED)
		{
			return false;
		}
		if (!LDLIPNNPKLG.Equals(FAGMGGJEEDO.LDLIPNNPKLG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLGNOCOJBGK Clone()
	{
		return new FLGNOCOJBGK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FLGNOCOJBGK);
	}
}
