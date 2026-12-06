using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DHIDHKENBKA : IMessage<DHIDHKENBKA>, IMessage, IEquatable<DHIDHKENBKA>, IDeepCloneable<DHIDHKENBKA>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class PBNCELLMFOE
	{
		public enum HOCPFOHLANH
		{
			[OriginalName("Rank_Friend")]
			RankFriend,
			[OriginalName("Rank_Guild")]
			RankGuild
		}
	}

	private static readonly MessageParser<DHIDHKENBKA> MMNJJHHIGGP = new MessageParser<DHIDHKENBKA>(() => new DHIDHKENBKA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int KKCODGOKNFC = 2;

	private uint MBCKKJCEDDP;

	public const int LOAPFBHDOMJ = 3;

	private PBNCELLMFOE.HOCPFOHLANH OBENDHOHDBJ;

	public const int AOKHLENALML = 4;

	private static readonly FieldCodec<DEPHOBFOHLE> BGNNGNKIMNG = FieldCodec.ForMessage(34u, DEPHOBFOHLE.IDHIIDONIOL);

	private readonly RepeatedField<DEPHOBFOHLE> BCHOLNANKIL = new RepeatedField<DEPHOBFOHLE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DHIDHKENBKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(111);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HGECGHMPGJA
	{
		get
		{
			return MBCKKJCEDDP;
		}
		set
		{
			MBCKKJCEDDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBNCELLMFOE.HOCPFOHLANH AHLAFIEFBED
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DHIDHKENBKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.HGECGHMPGJA != 0)
			{
				HGECGHMPGJA = FAGMGGJEEDO.HGECGHMPGJA;
			}
			if (FAGMGGJEEDO.AHLAFIEFBED != PBNCELLMFOE.HOCPFOHLANH.RankFriend)
			{
				AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
			}
			BCHOLNANKIL.Add(FAGMGGJEEDO.BCHOLNANKIL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (HGECGHMPGJA != 0)
		{
			num ^= HGECGHMPGJA.GetHashCode();
		}
		if (AHLAFIEFBED != PBNCELLMFOE.HOCPFOHLANH.RankFriend)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGECGHMPGJA);
		}
		if (AHLAFIEFBED != PBNCELLMFOE.HOCPFOHLANH.RankFriend)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHIDHKENBKA Clone()
	{
		return new DHIDHKENBKA(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 23259u;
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HGECGHMPGJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AHLAFIEFBED = (PBNCELLMFOE.HOCPFOHLANH)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				BCHOLNANKIL.AddEntriesFrom(ref NJLELAOLJLP, BGNNGNKIMNG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (HGECGHMPGJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HGECGHMPGJA);
		}
		if (AHLAFIEFBED != PBNCELLMFOE.HOCPFOHLANH.RankFriend)
		{
			PIDKCNDGKEF.WriteRawTag(24);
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
	public DHIDHKENBKA(DHIDHKENBKA FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		MBCKKJCEDDP = FAGMGGJEEDO.MBCKKJCEDDP;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		BCHOLNANKIL = FAGMGGJEEDO.BCHOLNANKIL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DHIDHKENBKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (HGECGHMPGJA != FAGMGGJEEDO.HGECGHMPGJA)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHIDHKENBKA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHIDHKENBKA()
	{
	}
}
