using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CJFLKAICPHL : IMessage<CJFLKAICPHL>, IMessage, IEquatable<CJFLKAICPHL>, IDeepCloneable<CJFLKAICPHL>, IBufferMessage
{
	private static readonly MessageParser<CJFLKAICPHL> MMNJJHHIGGP = new MessageParser<CJFLKAICPHL>(() => new CJFLKAICPHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 2;

	private uint ECDFHGINCPC;

	public const int ODNHIMIICEN = 3;

	private bool KIEOJEBNBLG;

	public const int OKMLHDAHKMB = 4;

	private static readonly MapField<uint, KLHJMNCGBMI>.Codec JEHNMJICHEL = new MapField<uint, KLHJMNCGBMI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KLHJMNCGBMI.IDHIIDONIOL), 34u);

	private readonly MapField<uint, KLHJMNCGBMI> NGCHFKAFNBN = new MapField<uint, KLHJMNCGBMI>();

	public const int GMHBAGGFHDG = 5;

	private PNDAJDEBJND AAFLDILDHJL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CJFLKAICPHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OGHNIAEPJOB
	{
		get
		{
			return KIEOJEBNBLG;
		}
		set
		{
			KIEOJEBNBLG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KLHJMNCGBMI> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNDAJDEBJND HAMJLMIFEHJ
	{
		get
		{
			return AAFLDILDHJL;
		}
		set
		{
			AAFLDILDHJL = value;
		}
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OGHNIAEPJOB = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 42u:
				if (AAFLDILDHJL == null)
				{
					HAMJLMIFEHJ = new PNDAJDEBJND();
				}
				NJLELAOLJLP.ReadMessage(HAMJLMIFEHJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (OGHNIAEPJOB)
		{
			num ^= OGHNIAEPJOB.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		if (AAFLDILDHJL != null)
		{
			num ^= HAMJLMIFEHJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CJFLKAICPHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.OGHNIAEPJOB)
		{
			OGHNIAEPJOB = FAGMGGJEEDO.OGHNIAEPJOB;
		}
		NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
		if (FAGMGGJEEDO.AAFLDILDHJL != null)
		{
			if (AAFLDILDHJL == null)
			{
				HAMJLMIFEHJ = new PNDAJDEBJND();
			}
			HAMJLMIFEHJ.MergeFrom(FAGMGGJEEDO.HAMJLMIFEHJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (OGHNIAEPJOB)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(OGHNIAEPJOB);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		if (AAFLDILDHJL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HAMJLMIFEHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CJFLKAICPHL(CJFLKAICPHL FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		KIEOJEBNBLG = FAGMGGJEEDO.KIEOJEBNBLG;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		AAFLDILDHJL = ((FAGMGGJEEDO.AAFLDILDHJL != null) ? FAGMGGJEEDO.AAFLDILDHJL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJFLKAICPHL Clone()
	{
		return new CJFLKAICPHL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (OGHNIAEPJOB)
		{
			num += 2;
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		if (AAFLDILDHJL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HAMJLMIFEHJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJFLKAICPHL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CJFLKAICPHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (OGHNIAEPJOB != FAGMGGJEEDO.OGHNIAEPJOB)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (!object.Equals(HAMJLMIFEHJ, FAGMGGJEEDO.HAMJLMIFEHJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJFLKAICPHL()
	{
	}
}
