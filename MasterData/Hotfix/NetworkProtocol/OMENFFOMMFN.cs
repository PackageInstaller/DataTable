using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OMENFFOMMFN : IMessage<OMENFFOMMFN>, IMessage, IEquatable<OMENFFOMMFN>, IDeepCloneable<OMENFFOMMFN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OMENFFOMMFN> MMNJJHHIGGP = new MessageParser<OMENFFOMMFN>(() => new OMENFFOMMFN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMFMDLFMBAM = 1;

	private ANPEJKABBJA EPGICNDCGJG;

	public const int LMOGNOIOMMJ = 2;

	private static readonly FieldCodec<ANPEJKABBJA> EPLJDLOMLIM = FieldCodec.ForMessage(18u, ANPEJKABBJA.IDHIIDONIOL);

	private readonly RepeatedField<ANPEJKABBJA> KBIMOMECEOM = new RepeatedField<ANPEJKABBJA>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OMENFFOMMFN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANPEJKABBJA HJAEKIHJNBF
	{
		get
		{
			return EPGICNDCGJG;
		}
		set
		{
			EPGICNDCGJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ANPEJKABBJA> IJHBMDMMFHG => KBIMOMECEOM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				if (EPGICNDCGJG == null)
				{
					HJAEKIHJNBF = new ANPEJKABBJA();
				}
				NJLELAOLJLP.ReadMessage(HJAEKIHJNBF);
				break;
			case 18u:
				KBIMOMECEOM.AddEntriesFrom(ref NJLELAOLJLP, EPLJDLOMLIM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMENFFOMMFN Clone()
	{
		return new OMENFFOMMFN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EPGICNDCGJG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJAEKIHJNBF);
		}
		num += KBIMOMECEOM.CalculateSize(EPLJDLOMLIM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMENFFOMMFN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EPGICNDCGJG != null)
		{
			num ^= HJAEKIHJNBF.GetHashCode();
		}
		num ^= KBIMOMECEOM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EPGICNDCGJG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HJAEKIHJNBF);
		}
		KBIMOMECEOM.WriteTo(ref PIDKCNDGKEF, EPLJDLOMLIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OMENFFOMMFN(OMENFFOMMFN FAGMGGJEEDO)
		: this()
	{
		EPGICNDCGJG = ((FAGMGGJEEDO.EPGICNDCGJG != null) ? FAGMGGJEEDO.EPGICNDCGJG.Clone() : null);
		KBIMOMECEOM = FAGMGGJEEDO.KBIMOMECEOM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as OMENFFOMMFN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OMENFFOMMFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HJAEKIHJNBF, FAGMGGJEEDO.HJAEKIHJNBF))
		{
			return false;
		}
		if (!KBIMOMECEOM.Equals(FAGMGGJEEDO.KBIMOMECEOM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29159u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OMENFFOMMFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EPGICNDCGJG != null)
		{
			if (EPGICNDCGJG == null)
			{
				HJAEKIHJNBF = new ANPEJKABBJA();
			}
			HJAEKIHJNBF.MergeFrom(FAGMGGJEEDO.HJAEKIHJNBF);
		}
		KBIMOMECEOM.Add(FAGMGGJEEDO.KBIMOMECEOM);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
