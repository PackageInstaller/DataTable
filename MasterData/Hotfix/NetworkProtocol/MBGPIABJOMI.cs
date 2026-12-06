using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MBGPIABJOMI : IMessage<MBGPIABJOMI>, IMessage, IEquatable<MBGPIABJOMI>, IDeepCloneable<MBGPIABJOMI>, IBufferMessage
{
	private static readonly MessageParser<MBGPIABJOMI> MMNJJHHIGGP = new MessageParser<MBGPIABJOMI>(() => new MBGPIABJOMI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KMKOAOLMOFG = 1;

	private static readonly MapField<ulong, bool>.Codec LKKFPFEOEEP = new MapField<ulong, bool>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<ulong, bool> FMLAFIJHGAJ = new MapField<ulong, bool>();

	public const int MHENHLFEKOP = 2;

	private static readonly MapField<ulong, bool>.Codec DPGMJPCGEFK = new MapField<ulong, bool>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<ulong, bool> FMNJBLLJEFA = new MapField<ulong, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MBGPIABJOMI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SocialReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, bool> COFNEJPNEJO => FMLAFIJHGAJ;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, bool> LPPFJPFPGFD => FMNJBLLJEFA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MBGPIABJOMI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MBGPIABJOMI Clone()
	{
		return new MBGPIABJOMI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MBGPIABJOMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!COFNEJPNEJO.Equals(FAGMGGJEEDO.COFNEJPNEJO))
		{
			return false;
		}
		if (!LPPFJPFPGFD.Equals(FAGMGGJEEDO.LPPFJPFPGFD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MBGPIABJOMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FMLAFIJHGAJ.Add(FAGMGGJEEDO.FMLAFIJHGAJ);
			FMNJBLLJEFA.Add(FAGMGGJEEDO.FMNJBLLJEFA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FMLAFIJHGAJ.CalculateSize(LKKFPFEOEEP);
		num += FMNJBLLJEFA.CalculateSize(DPGMJPCGEFK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBGPIABJOMI);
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
			case 10u:
				FMLAFIJHGAJ.AddEntriesFrom(ref NJLELAOLJLP, LKKFPFEOEEP);
				break;
			case 18u:
				FMNJBLLJEFA.AddEntriesFrom(ref NJLELAOLJLP, DPGMJPCGEFK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MBGPIABJOMI(MBGPIABJOMI FAGMGGJEEDO)
		: this()
	{
		FMLAFIJHGAJ = FAGMGGJEEDO.FMLAFIJHGAJ.Clone();
		FMNJBLLJEFA = FAGMGGJEEDO.FMNJBLLJEFA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= COFNEJPNEJO.GetHashCode();
		num ^= LPPFJPFPGFD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FMLAFIJHGAJ.WriteTo(ref PIDKCNDGKEF, LKKFPFEOEEP);
		FMNJBLLJEFA.WriteTo(ref PIDKCNDGKEF, DPGMJPCGEFK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
