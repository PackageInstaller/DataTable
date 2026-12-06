using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BKNKDMLOOGG : IMessage<BKNKDMLOOGG>, IMessage, IEquatable<BKNKDMLOOGG>, IDeepCloneable<BKNKDMLOOGG>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class IBJDIIMLHAF
	{
		public enum EPGKLMFIBMC
		{
			[OriginalName("Rank_Friend")]
			RankFriend,
			[OriginalName("Rank_Guild")]
			RankGuild
		}
	}

	private static readonly MessageParser<BKNKDMLOOGG> MMNJJHHIGGP = new MessageParser<BKNKDMLOOGG>(() => new BKNKDMLOOGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int LOAPFBHDOMJ = 2;

	private IBJDIIMLHAF.EPGKLMFIBMC OBENDHOHDBJ;

	public const int LCJPNNJFHIK = 3;

	private static readonly FieldCodec<ulong> FHPEGJFFICH = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> LDLIPNNPKLG = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BKNKDMLOOGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(92);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IBJDIIMLHAF.EPGKLMFIBMC AHLAFIEFBED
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
	public RepeatedField<ulong> DCJJADHDICH => LDLIPNNPKLG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (AHLAFIEFBED != IBJDIIMLHAF.EPGKLMFIBMC.RankFriend)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BKNKDMLOOGG(BKNKDMLOOGG FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		LDLIPNNPKLG = FAGMGGJEEDO.LDLIPNNPKLG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKNKDMLOOGG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 21757u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BKNKDMLOOGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.AHLAFIEFBED != IBJDIIMLHAF.EPGKLMFIBMC.RankFriend)
			{
				AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
			}
			LDLIPNNPKLG.Add(FAGMGGJEEDO.LDLIPNNPKLG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BKNKDMLOOGG FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (AHLAFIEFBED != IBJDIIMLHAF.EPGKLMFIBMC.RankFriend)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKNKDMLOOGG);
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
		if (AHLAFIEFBED != IBJDIIMLHAF.EPGKLMFIBMC.RankFriend)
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
				AHLAFIEFBED = (IBJDIIMLHAF.EPGKLMFIBMC)NJLELAOLJLP.ReadEnum();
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
	public BKNKDMLOOGG Clone()
	{
		return new BKNKDMLOOGG(this);
	}
}
