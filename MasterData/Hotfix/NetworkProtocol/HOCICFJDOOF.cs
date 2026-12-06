using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HOCICFJDOOF : IMessage<HOCICFJDOOF>, IMessage, IEquatable<HOCICFJDOOF>, IDeepCloneable<HOCICFJDOOF>, IBufferMessage
{
	private static readonly MessageParser<HOCICFJDOOF> MMNJJHHIGGP = new MessageParser<HOCICFJDOOF>(() => new HOCICFJDOOF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBOEKIONMBI = 1;

	private static readonly FieldCodec<BNDOBNBJFBP> OMKNKBFIHFH = FieldCodec.ForMessage(10u, BNDOBNBJFBP.IDHIIDONIOL);

	private readonly RepeatedField<BNDOBNBJFBP> NOAPBDNBHKD = new RepeatedField<BNDOBNBJFBP>();

	public const int IKEFNIPCJBN = 2;

	private BNDOBNBJFBP IGKADNCDMCO;

	public const int DADGHNDAHJA = 3;

	private long LAJAMIGPGGG;

	public const int CNJJGMAIBDG = 4;

	private uint IDDNINCGMHL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HOCICFJDOOF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(36);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<BNDOBNBJFBP> JMFFBCCOEKL => NOAPBDNBHKD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP EIOOKIOJLDO
	{
		get
		{
			return IGKADNCDMCO;
		}
		set
		{
			IGKADNCDMCO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long HAEMCHLEOJN
	{
		get
		{
			return LAJAMIGPGGG;
		}
		set
		{
			LAJAMIGPGGG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LBNMGNAOKFJ
	{
		get
		{
			return IDDNINCGMHL;
		}
		set
		{
			IDDNINCGMHL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HOCICFJDOOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NOAPBDNBHKD.Equals(FAGMGGJEEDO.NOAPBDNBHKD))
		{
			return false;
		}
		if (!object.Equals(EIOOKIOJLDO, FAGMGGJEEDO.EIOOKIOJLDO))
		{
			return false;
		}
		if (HAEMCHLEOJN != FAGMGGJEEDO.HAEMCHLEOJN)
		{
			return false;
		}
		if (LBNMGNAOKFJ != FAGMGGJEEDO.LBNMGNAOKFJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NOAPBDNBHKD.CalculateSize(OMKNKBFIHFH);
		if (IGKADNCDMCO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIOOKIOJLDO);
		}
		if (HAEMCHLEOJN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HAEMCHLEOJN);
		}
		if (LBNMGNAOKFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBNMGNAOKFJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOCICFJDOOF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NOAPBDNBHKD.GetHashCode();
		if (IGKADNCDMCO != null)
		{
			num ^= EIOOKIOJLDO.GetHashCode();
		}
		if (HAEMCHLEOJN != 0L)
		{
			num ^= HAEMCHLEOJN.GetHashCode();
		}
		if (LBNMGNAOKFJ != 0)
		{
			num ^= LBNMGNAOKFJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HOCICFJDOOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		NOAPBDNBHKD.Add(FAGMGGJEEDO.NOAPBDNBHKD);
		if (FAGMGGJEEDO.IGKADNCDMCO != null)
		{
			if (IGKADNCDMCO == null)
			{
				EIOOKIOJLDO = new BNDOBNBJFBP();
			}
			EIOOKIOJLDO.MergeFrom(FAGMGGJEEDO.EIOOKIOJLDO);
		}
		if (FAGMGGJEEDO.HAEMCHLEOJN != 0L)
		{
			HAEMCHLEOJN = FAGMGGJEEDO.HAEMCHLEOJN;
		}
		if (FAGMGGJEEDO.LBNMGNAOKFJ != 0)
		{
			LBNMGNAOKFJ = FAGMGGJEEDO.LBNMGNAOKFJ;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOCICFJDOOF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				NOAPBDNBHKD.AddEntriesFrom(ref NJLELAOLJLP, OMKNKBFIHFH);
				break;
			case 18u:
				if (IGKADNCDMCO == null)
				{
					EIOOKIOJLDO = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(EIOOKIOJLDO);
				break;
			case 24u:
				HAEMCHLEOJN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				LBNMGNAOKFJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOCICFJDOOF Clone()
	{
		return new HOCICFJDOOF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NOAPBDNBHKD.WriteTo(ref PIDKCNDGKEF, OMKNKBFIHFH);
		if (IGKADNCDMCO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EIOOKIOJLDO);
		}
		if (HAEMCHLEOJN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(HAEMCHLEOJN);
		}
		if (LBNMGNAOKFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LBNMGNAOKFJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HOCICFJDOOF(HOCICFJDOOF FAGMGGJEEDO)
		: this()
	{
		NOAPBDNBHKD = FAGMGGJEEDO.NOAPBDNBHKD.Clone();
		IGKADNCDMCO = ((FAGMGGJEEDO.IGKADNCDMCO != null) ? FAGMGGJEEDO.IGKADNCDMCO.Clone() : null);
		LAJAMIGPGGG = FAGMGGJEEDO.LAJAMIGPGGG;
		IDDNINCGMHL = FAGMGGJEEDO.IDDNINCGMHL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
