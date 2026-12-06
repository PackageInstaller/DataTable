using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class GPKFCOLPANJ : IMessage<GPKFCOLPANJ>, IMessage, IEquatable<GPKFCOLPANJ>, IDeepCloneable<GPKFCOLPANJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GPKFCOLPANJ> MMNJJHHIGGP = new MessageParser<GPKFCOLPANJ>(() => new GPKFCOLPANJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMIGOOOAHJJ = 1;

	private uint NFENNBKCHNL;

	public const int EEGCGMNDBCA = 2;

	private static readonly MapField<uint, uint>.Codec FFOKMOFBPBB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> GJDOJJKBIMN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GPKFCOLPANJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AMFEFLPODLP
	{
		get
		{
			return NFENNBKCHNL;
		}
		set
		{
			NFENNBKCHNL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> GINDIPDEPBD => GJDOJJKBIMN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AMFEFLPODLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AMFEFLPODLP);
		}
		GJDOJJKBIMN.WriteTo(ref PIDKCNDGKEF, FFOKMOFBPBB);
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
		if (AMFEFLPODLP != 0)
		{
			num ^= AMFEFLPODLP.GetHashCode();
		}
		num ^= GINDIPDEPBD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPKFCOLPANJ Clone()
	{
		return new GPKFCOLPANJ(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12455u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GPKFCOLPANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AMFEFLPODLP != FAGMGGJEEDO.AMFEFLPODLP)
		{
			return false;
		}
		if (!GINDIPDEPBD.Equals(FAGMGGJEEDO.GINDIPDEPBD))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GPKFCOLPANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AMFEFLPODLP != 0)
			{
				AMFEFLPODLP = FAGMGGJEEDO.AMFEFLPODLP;
			}
			GJDOJJKBIMN.Add(FAGMGGJEEDO.GJDOJJKBIMN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				AMFEFLPODLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				GJDOJJKBIMN.AddEntriesFrom(ref NJLELAOLJLP, FFOKMOFBPBB);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AMFEFLPODLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMFEFLPODLP);
		}
		num += GJDOJJKBIMN.CalculateSize(FFOKMOFBPBB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPKFCOLPANJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GPKFCOLPANJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GPKFCOLPANJ(GPKFCOLPANJ FAGMGGJEEDO)
		: this()
	{
		NFENNBKCHNL = FAGMGGJEEDO.NFENNBKCHNL;
		GJDOJJKBIMN = FAGMGGJEEDO.GJDOJJKBIMN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
