using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CFKIMGDDKPE : IMessage<CFKIMGDDKPE>, IMessage, IEquatable<CFKIMGDDKPE>, IDeepCloneable<CFKIMGDDKPE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CFKIMGDDKPE> MMNJJHHIGGP = new MessageParser<CFKIMGDDKPE>(() => new CFKIMGDDKPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BOEJANCIAAE = 1;

	private ACPFEKJDBDA JCBELJILGAD;

	public const int KCHOHIOIEMK = 3;

	private static readonly MapField<uint, int>.Codec OLNHGCEIGPJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<uint, int> JNGMPMPOBIA = new MapField<uint, int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CFKIMGDDKPE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ACPFEKJDBDA KFADGNCMBGM
	{
		get
		{
			return JCBELJILGAD;
		}
		set
		{
			JCBELJILGAD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> CPNDFIDKOMJ => JNGMPMPOBIA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JCBELJILGAD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KFADGNCMBGM);
		}
		num += JNGMPMPOBIA.CalculateSize(OLNHGCEIGPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFKIMGDDKPE Clone()
	{
		return new CFKIMGDDKPE(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 26063u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CFKIMGDDKPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JCBELJILGAD != null)
		{
			if (JCBELJILGAD == null)
			{
				KFADGNCMBGM = new ACPFEKJDBDA();
			}
			KFADGNCMBGM.MergeFrom(FAGMGGJEEDO.KFADGNCMBGM);
		}
		JNGMPMPOBIA.Add(FAGMGGJEEDO.JNGMPMPOBIA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				if (JCBELJILGAD == null)
				{
					KFADGNCMBGM = new ACPFEKJDBDA();
				}
				NJLELAOLJLP.ReadMessage(KFADGNCMBGM);
				break;
			case 26u:
				JNGMPMPOBIA.AddEntriesFrom(ref NJLELAOLJLP, OLNHGCEIGPJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JCBELJILGAD != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KFADGNCMBGM);
		}
		JNGMPMPOBIA.WriteTo(ref PIDKCNDGKEF, OLNHGCEIGPJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFKIMGDDKPE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JCBELJILGAD != null)
		{
			num ^= KFADGNCMBGM.GetHashCode();
		}
		num ^= CPNDFIDKOMJ.GetHashCode();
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
	public CFKIMGDDKPE(CFKIMGDDKPE FAGMGGJEEDO)
		: this()
	{
		JCBELJILGAD = ((FAGMGGJEEDO.JCBELJILGAD != null) ? FAGMGGJEEDO.JCBELJILGAD.Clone() : null);
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CFKIMGDDKPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KFADGNCMBGM, FAGMGGJEEDO.KFADGNCMBGM))
		{
			return false;
		}
		if (!CPNDFIDKOMJ.Equals(FAGMGGJEEDO.CPNDFIDKOMJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFKIMGDDKPE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
