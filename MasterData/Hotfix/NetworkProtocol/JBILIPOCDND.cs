using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JBILIPOCDND : IMessage<JBILIPOCDND>, IMessage, IEquatable<JBILIPOCDND>, IDeepCloneable<JBILIPOCDND>, IBufferMessage
{
	private static readonly MessageParser<JBILIPOCDND> MMNJJHHIGGP = new MessageParser<JBILIPOCDND>(() => new JBILIPOCDND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CLCKAKJNIFF = 3;

	private uint FCBELOKEDBE;

	public const int LHOOJMDLAOH = 4;

	private static readonly MapField<uint, EDBNJANLCMB>.Codec MKEGBOALBHO = new MapField<uint, EDBNJANLCMB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EDBNJANLCMB.IDHIIDONIOL), 34u);

	private readonly MapField<uint, EDBNJANLCMB> FKKHLOBNPJF = new MapField<uint, EDBNJANLCMB>();

	public const int PDIDBHKCFPJ = 5;

	private static readonly MapField<uint, bool>.Codec FCCIBAPFOHN = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 42u);

	private readonly MapField<uint, bool> EPNENDJPIIJ = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JBILIPOCDND> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public uint PDNCHMNJOBJ
	{
		get
		{
			return FCBELOKEDBE;
		}
		set
		{
			FCBELOKEDBE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, EDBNJANLCMB> LCKPJBPHNOJ => FKKHLOBNPJF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> CFEKCFNGKHJ => EPNENDJPIIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBILIPOCDND);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBILIPOCDND(JBILIPOCDND FAGMGGJEEDO)
		: this()
	{
		FCBELOKEDBE = FAGMGGJEEDO.FCBELOKEDBE;
		FKKHLOBNPJF = FAGMGGJEEDO.FKKHLOBNPJF.Clone();
		EPNENDJPIIJ = FAGMGGJEEDO.EPNENDJPIIJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PDNCHMNJOBJ != 0)
		{
			num ^= PDNCHMNJOBJ.GetHashCode();
		}
		num ^= LCKPJBPHNOJ.GetHashCode();
		num ^= CFEKCFNGKHJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JBILIPOCDND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PDNCHMNJOBJ != FAGMGGJEEDO.PDNCHMNJOBJ)
		{
			return false;
		}
		if (!LCKPJBPHNOJ.Equals(FAGMGGJEEDO.LCKPJBPHNOJ))
		{
			return false;
		}
		if (!CFEKCFNGKHJ.Equals(FAGMGGJEEDO.CFEKCFNGKHJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 24u:
				PDNCHMNJOBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FKKHLOBNPJF.AddEntriesFrom(ref NJLELAOLJLP, MKEGBOALBHO);
				break;
			case 42u:
				EPNENDJPIIJ.AddEntriesFrom(ref NJLELAOLJLP, FCCIBAPFOHN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBILIPOCDND()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JBILIPOCDND Clone()
	{
		return new JBILIPOCDND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PDNCHMNJOBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDNCHMNJOBJ);
		}
		num += FKKHLOBNPJF.CalculateSize(MKEGBOALBHO);
		num += EPNENDJPIIJ.CalculateSize(FCCIBAPFOHN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JBILIPOCDND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PDNCHMNJOBJ != 0)
			{
				PDNCHMNJOBJ = FAGMGGJEEDO.PDNCHMNJOBJ;
			}
			FKKHLOBNPJF.Add(FAGMGGJEEDO.FKKHLOBNPJF);
			EPNENDJPIIJ.Add(FAGMGGJEEDO.EPNENDJPIIJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PDNCHMNJOBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PDNCHMNJOBJ);
		}
		FKKHLOBNPJF.WriteTo(ref PIDKCNDGKEF, MKEGBOALBHO);
		EPNENDJPIIJ.WriteTo(ref PIDKCNDGKEF, FCCIBAPFOHN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
