using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class NAJOEABJBON : IMessage<NAJOEABJBON>, IMessage, IEquatable<NAJOEABJBON>, IDeepCloneable<NAJOEABJBON>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NAJOEABJBON> MMNJJHHIGGP = new MessageParser<NAJOEABJBON>(() => new NAJOEABJBON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LMOGNOIOMMJ = 1;

	private static readonly FieldCodec<ANPEJKABBJA> EPLJDLOMLIM = FieldCodec.ForMessage(10u, ANPEJKABBJA.IDHIIDONIOL);

	private readonly RepeatedField<ANPEJKABBJA> KBIMOMECEOM = new RepeatedField<ANPEJKABBJA>();

	public const int GCILPODIPHL = 2;

	private uint KLKDMOPDMKC;

	public const int KNLBBCOCCAG = 3;

	private static readonly MapField<uint, long>.Codec KNJHAOCKPDG = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 26u);

	private readonly MapField<uint, long> DJPOHLHCOMC = new MapField<uint, long>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NAJOEABJBON> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ANPEJKABBJA> IJHBMDMMFHG => KBIMOMECEOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ELIJACFFMDM
	{
		get
		{
			return KLKDMOPDMKC;
		}
		set
		{
			KLKDMOPDMKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> PPPGGLGIGIC => DJPOHLHCOMC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NAJOEABJBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KBIMOMECEOM.Equals(FAGMGGJEEDO.KBIMOMECEOM))
		{
			return false;
		}
		if (ELIJACFFMDM != FAGMGGJEEDO.ELIJACFFMDM)
		{
			return false;
		}
		if (!PPPGGLGIGIC.Equals(FAGMGGJEEDO.PPPGGLGIGIC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NAJOEABJBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KBIMOMECEOM.Add(FAGMGGJEEDO.KBIMOMECEOM);
			if (FAGMGGJEEDO.ELIJACFFMDM != 0)
			{
				ELIJACFFMDM = FAGMGGJEEDO.ELIJACFFMDM;
			}
			DJPOHLHCOMC.Add(FAGMGGJEEDO.DJPOHLHCOMC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAJOEABJBON()
	{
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
				KBIMOMECEOM.AddEntriesFrom(ref NJLELAOLJLP, EPLJDLOMLIM);
				break;
			case 16u:
				ELIJACFFMDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				DJPOHLHCOMC.AddEntriesFrom(ref NJLELAOLJLP, KNJHAOCKPDG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KBIMOMECEOM.CalculateSize(EPLJDLOMLIM);
		if (ELIJACFFMDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELIJACFFMDM);
		}
		num += DJPOHLHCOMC.CalculateSize(KNJHAOCKPDG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 29001u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KBIMOMECEOM.GetHashCode();
		if (ELIJACFFMDM != 0)
		{
			num ^= ELIJACFFMDM.GetHashCode();
		}
		num ^= PPPGGLGIGIC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NAJOEABJBON Clone()
	{
		return new NAJOEABJBON(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KBIMOMECEOM.WriteTo(ref PIDKCNDGKEF, EPLJDLOMLIM);
		if (ELIJACFFMDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ELIJACFFMDM);
		}
		DJPOHLHCOMC.WriteTo(ref PIDKCNDGKEF, KNJHAOCKPDG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NAJOEABJBON(NAJOEABJBON FAGMGGJEEDO)
		: this()
	{
		KBIMOMECEOM = FAGMGGJEEDO.KBIMOMECEOM.Clone();
		KLKDMOPDMKC = FAGMGGJEEDO.KLKDMOPDMKC;
		DJPOHLHCOMC = FAGMGGJEEDO.DJPOHLHCOMC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAJOEABJBON);
	}
}
