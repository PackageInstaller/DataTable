using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AGPGDMPEEFN : IMessage<AGPGDMPEEFN>, IMessage, IEquatable<AGPGDMPEEFN>, IDeepCloneable<AGPGDMPEEFN>, IBufferMessage
{
	private static readonly MessageParser<AGPGDMPEEFN> MMNJJHHIGGP = new MessageParser<AGPGDMPEEFN>(() => new AGPGDMPEEFN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OLELFKJAJEO = 1;

	private HOPJKOJOIEB LIFKCPAMMNO;

	public const int KCHOHIOIEMK = 2;

	private static readonly MapField<uint, int>.Codec OLNHGCEIGPJ = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<uint, int> JNGMPMPOBIA = new MapField<uint, int>();

	public const int KEIJIHMMPCM = 3;

	private HOPJKOJOIEB APGOKHPPJFG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AGPGDMPEEFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB HJPKPEDKABM
	{
		get
		{
			return LIFKCPAMMNO;
		}
		set
		{
			LIFKCPAMMNO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, int> CPNDFIDKOMJ => JNGMPMPOBIA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOPJKOJOIEB OILNIHACCOB
	{
		get
		{
			return APGOKHPPJFG;
		}
		set
		{
			APGOKHPPJFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGPGDMPEEFN(AGPGDMPEEFN FAGMGGJEEDO)
		: this()
	{
		LIFKCPAMMNO = ((FAGMGGJEEDO.LIFKCPAMMNO != null) ? FAGMGGJEEDO.LIFKCPAMMNO.Clone() : null);
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA.Clone();
		APGOKHPPJFG = ((FAGMGGJEEDO.APGOKHPPJFG != null) ? FAGMGGJEEDO.APGOKHPPJFG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AGPGDMPEEFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HJPKPEDKABM, FAGMGGJEEDO.HJPKPEDKABM))
		{
			return false;
		}
		if (!CPNDFIDKOMJ.Equals(FAGMGGJEEDO.CPNDFIDKOMJ))
		{
			return false;
		}
		if (!object.Equals(OILNIHACCOB, FAGMGGJEEDO.OILNIHACCOB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LIFKCPAMMNO != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HJPKPEDKABM);
		}
		JNGMPMPOBIA.WriteTo(ref PIDKCNDGKEF, OLNHGCEIGPJ);
		if (APGOKHPPJFG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OILNIHACCOB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AGPGDMPEEFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LIFKCPAMMNO != null)
		{
			if (LIFKCPAMMNO == null)
			{
				HJPKPEDKABM = new HOPJKOJOIEB();
			}
			HJPKPEDKABM.MergeFrom(FAGMGGJEEDO.HJPKPEDKABM);
		}
		JNGMPMPOBIA.Add(FAGMGGJEEDO.JNGMPMPOBIA);
		if (FAGMGGJEEDO.APGOKHPPJFG != null)
		{
			if (APGOKHPPJFG == null)
			{
				OILNIHACCOB = new HOPJKOJOIEB();
			}
			OILNIHACCOB.MergeFrom(FAGMGGJEEDO.OILNIHACCOB);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LIFKCPAMMNO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJPKPEDKABM);
		}
		num += JNGMPMPOBIA.CalculateSize(OLNHGCEIGPJ);
		if (APGOKHPPJFG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OILNIHACCOB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGPGDMPEEFN()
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
				if (LIFKCPAMMNO == null)
				{
					HJPKPEDKABM = new HOPJKOJOIEB();
				}
				NJLELAOLJLP.ReadMessage(HJPKPEDKABM);
				break;
			case 18u:
				JNGMPMPOBIA.AddEntriesFrom(ref NJLELAOLJLP, OLNHGCEIGPJ);
				break;
			case 26u:
				if (APGOKHPPJFG == null)
				{
					OILNIHACCOB = new HOPJKOJOIEB();
				}
				NJLELAOLJLP.ReadMessage(OILNIHACCOB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGPGDMPEEFN Clone()
	{
		return new AGPGDMPEEFN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LIFKCPAMMNO != null)
		{
			num ^= HJPKPEDKABM.GetHashCode();
		}
		num ^= CPNDFIDKOMJ.GetHashCode();
		if (APGOKHPPJFG != null)
		{
			num ^= OILNIHACCOB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGPGDMPEEFN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
