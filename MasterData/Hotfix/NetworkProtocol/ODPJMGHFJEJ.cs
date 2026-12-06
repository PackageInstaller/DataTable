using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ODPJMGHFJEJ : IMessage<ODPJMGHFJEJ>, IMessage, IEquatable<ODPJMGHFJEJ>, IDeepCloneable<ODPJMGHFJEJ>, IBufferMessage
{
	private static readonly MessageParser<ODPJMGHFJEJ> MMNJJHHIGGP = new MessageParser<ODPJMGHFJEJ>(() => new ODPJMGHFJEJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFCGLFCDKBI = 1;

	private NALCJKNEDGG FDJCJBABKFM;

	public const int CIJMAKJKAII = 2;

	private static readonly FieldCodec<OMBAEBPLJPG> IGMNMKADHPP = FieldCodec.ForMessage(18u, OMBAEBPLJPG.IDHIIDONIOL);

	private readonly RepeatedField<OMBAEBPLJPG> CIOIFFBLMDL = new RepeatedField<OMBAEBPLJPG>();

	public const int HGBELICNIOD = 3;

	private uint DICFGIOBEKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ODPJMGHFJEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NALCJKNEDGG EBIEEICILMN
	{
		get
		{
			return FDJCJBABKFM;
		}
		set
		{
			FDJCJBABKFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OMBAEBPLJPG> EIAINCANFIJ => CIOIFFBLMDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LAKGGGOJHBC
	{
		get
		{
			return DICFGIOBEKK;
		}
		set
		{
			DICFGIOBEKK = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (FDJCJBABKFM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EBIEEICILMN);
		}
		num += CIOIFFBLMDL.CalculateSize(IGMNMKADHPP);
		if (LAKGGGOJHBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAKGGGOJHBC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ODPJMGHFJEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EBIEEICILMN, FAGMGGJEEDO.EBIEEICILMN))
		{
			return false;
		}
		if (!CIOIFFBLMDL.Equals(FAGMGGJEEDO.CIOIFFBLMDL))
		{
			return false;
		}
		if (LAKGGGOJHBC != FAGMGGJEEDO.LAKGGGOJHBC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODPJMGHFJEJ(ODPJMGHFJEJ FAGMGGJEEDO)
		: this()
	{
		FDJCJBABKFM = ((FAGMGGJEEDO.FDJCJBABKFM != null) ? FAGMGGJEEDO.FDJCJBABKFM.Clone() : null);
		CIOIFFBLMDL = FAGMGGJEEDO.CIOIFFBLMDL.Clone();
		DICFGIOBEKK = FAGMGGJEEDO.DICFGIOBEKK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FDJCJBABKFM != null)
		{
			num ^= EBIEEICILMN.GetHashCode();
		}
		num ^= CIOIFFBLMDL.GetHashCode();
		if (LAKGGGOJHBC != 0)
		{
			num ^= LAKGGGOJHBC.GetHashCode();
		}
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
			case 10u:
				if (FDJCJBABKFM == null)
				{
					EBIEEICILMN = new NALCJKNEDGG();
				}
				NJLELAOLJLP.ReadMessage(EBIEEICILMN);
				break;
			case 18u:
				CIOIFFBLMDL.AddEntriesFrom(ref NJLELAOLJLP, IGMNMKADHPP);
				break;
			case 24u:
				LAKGGGOJHBC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ODPJMGHFJEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FDJCJBABKFM != null)
		{
			if (FDJCJBABKFM == null)
			{
				EBIEEICILMN = new NALCJKNEDGG();
			}
			EBIEEICILMN.MergeFrom(FAGMGGJEEDO.EBIEEICILMN);
		}
		CIOIFFBLMDL.Add(FAGMGGJEEDO.CIOIFFBLMDL);
		if (FAGMGGJEEDO.LAKGGGOJHBC != 0)
		{
			LAKGGGOJHBC = FAGMGGJEEDO.LAKGGGOJHBC;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODPJMGHFJEJ Clone()
	{
		return new ODPJMGHFJEJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FDJCJBABKFM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EBIEEICILMN);
		}
		CIOIFFBLMDL.WriteTo(ref PIDKCNDGKEF, IGMNMKADHPP);
		if (LAKGGGOJHBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LAKGGGOJHBC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODPJMGHFJEJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ODPJMGHFJEJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
