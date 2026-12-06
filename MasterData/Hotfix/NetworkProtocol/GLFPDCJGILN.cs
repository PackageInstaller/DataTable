using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GLFPDCJGILN : IMessage<GLFPDCJGILN>, IMessage, IEquatable<GLFPDCJGILN>, IDeepCloneable<GLFPDCJGILN>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class GLODCKNEHJF
	{
		public enum JKFAPOCBCEL
		{
			[OriginalName("Rank_Friend")]
			RankFriend,
			[OriginalName("Rank_Guild")]
			RankGuild,
			[OriginalName("Rank_Gun")]
			RankGun
		}
	}

	private static readonly MessageParser<GLFPDCJGILN> MMNJJHHIGGP = new MessageParser<GLFPDCJGILN>(() => new GLFPDCJGILN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPFMAIHIBBN = 1;

	private uint BKCCNFJGMBC;

	public const int LOAPFBHDOMJ = 2;

	private GLODCKNEHJF.JKFAPOCBCEL OBENDHOHDBJ;

	public const int AOKHLENALML = 3;

	private static readonly FieldCodec<DEPHOBFOHLE> BGNNGNKIMNG = FieldCodec.ForMessage(26u, DEPHOBFOHLE.IDHIIDONIOL);

	private readonly RepeatedField<DEPHOBFOHLE> BCHOLNANKIL = new RepeatedField<DEPHOBFOHLE>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GLFPDCJGILN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(162);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLODCKNEHJF.JKFAPOCBCEL AHLAFIEFBED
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DEPHOBFOHLE> NGBCLNIBILH => BCHOLNANKIL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLFPDCJGILN(GLFPDCJGILN FAGMGGJEEDO)
		: this()
	{
		BKCCNFJGMBC = FAGMGGJEEDO.BKCCNFJGMBC;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		BCHOLNANKIL = FAGMGGJEEDO.BCHOLNANKIL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29049u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GLFPDCJGILN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CNOHJEEMEFI != 0)
			{
				CNOHJEEMEFI = FAGMGGJEEDO.CNOHJEEMEFI;
			}
			if (FAGMGGJEEDO.AHLAFIEFBED != GLODCKNEHJF.JKFAPOCBCEL.RankFriend)
			{
				AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
			}
			BCHOLNANKIL.Add(FAGMGGJEEDO.BCHOLNANKIL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CNOHJEEMEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHJEEMEFI);
		}
		if (AHLAFIEFBED != GLODCKNEHJF.JKFAPOCBCEL.RankFriend)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AHLAFIEFBED);
		}
		num += BCHOLNANKIL.CalculateSize(BGNNGNKIMNG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				CNOHJEEMEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AHLAFIEFBED = (GLODCKNEHJF.JKFAPOCBCEL)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				BCHOLNANKIL.AddEntriesFrom(ref NJLELAOLJLP, BGNNGNKIMNG);
				break;
			}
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
	public bool Equals(GLFPDCJGILN FAGMGGJEEDO)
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
		if (!BCHOLNANKIL.Equals(FAGMGGJEEDO.BCHOLNANKIL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLFPDCJGILN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CNOHJEEMEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CNOHJEEMEFI);
		}
		if (AHLAFIEFBED != GLODCKNEHJF.JKFAPOCBCEL.RankFriend)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)AHLAFIEFBED);
		}
		BCHOLNANKIL.WriteTo(ref PIDKCNDGKEF, BGNNGNKIMNG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLFPDCJGILN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CNOHJEEMEFI != 0)
		{
			num ^= CNOHJEEMEFI.GetHashCode();
		}
		if (AHLAFIEFBED != GLODCKNEHJF.JKFAPOCBCEL.RankFriend)
		{
			num ^= AHLAFIEFBED.GetHashCode();
		}
		num ^= BCHOLNANKIL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLFPDCJGILN Clone()
	{
		return new GLFPDCJGILN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
