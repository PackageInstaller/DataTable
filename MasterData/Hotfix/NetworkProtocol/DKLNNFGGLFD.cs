using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DKLNNFGGLFD : IMessage<DKLNNFGGLFD>, IMessage, IEquatable<DKLNNFGGLFD>, IDeepCloneable<DKLNNFGGLFD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DKLNNFGGLFD> MMNJJHHIGGP = new MessageParser<DKLNNFGGLFD>(() => new DKLNNFGGLFD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GJEINLEGGCH = 1;

	private static readonly FieldCodec<PGCEMCDNEJI> PBFIEJOEFPK = FieldCodec.ForMessage(10u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> LCMECKLNNCK = new RepeatedField<PGCEMCDNEJI>();

	public const int KEGABPHKHJA = 2;

	private uint BJJBLFDPNCE;

	public const int DDIJNHBNMIE = 3;

	private uint NECJGKJGDDP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DKLNNFGGLFD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(63);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> BGOBEEDFHOL => LCMECKLNNCK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JMLMCLKDELH
	{
		get
		{
			return BJJBLFDPNCE;
		}
		set
		{
			BJJBLFDPNCE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DCJEEPFNCAC
	{
		get
		{
			return NECJGKJGDDP;
		}
		set
		{
			NECJGKJGDDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DKLNNFGGLFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LCMECKLNNCK.Equals(FAGMGGJEEDO.LCMECKLNNCK))
		{
			return false;
		}
		if (JMLMCLKDELH != FAGMGGJEEDO.JMLMCLKDELH)
		{
			return false;
		}
		if (DCJEEPFNCAC != FAGMGGJEEDO.DCJEEPFNCAC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DKLNNFGGLFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
			if (FAGMGGJEEDO.JMLMCLKDELH != 0)
			{
				JMLMCLKDELH = FAGMGGJEEDO.JMLMCLKDELH;
			}
			if (FAGMGGJEEDO.DCJEEPFNCAC != 0)
			{
				DCJEEPFNCAC = FAGMGGJEEDO.DCJEEPFNCAC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKLNNFGGLFD);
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
				LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, PBFIEJOEFPK);
				break;
			case 16u:
				JMLMCLKDELH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DCJEEPFNCAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLNNFGGLFD()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 10361u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCMECKLNNCK.WriteTo(ref PIDKCNDGKEF, PBFIEJOEFPK);
		if (JMLMCLKDELH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JMLMCLKDELH);
		}
		if (DCJEEPFNCAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DCJEEPFNCAC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLNNFGGLFD Clone()
	{
		return new DKLNNFGGLFD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LCMECKLNNCK.CalculateSize(PBFIEJOEFPK);
		if (JMLMCLKDELH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMLMCLKDELH);
		}
		if (DCJEEPFNCAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCJEEPFNCAC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKLNNFGGLFD(DKLNNFGGLFD FAGMGGJEEDO)
		: this()
	{
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		BJJBLFDPNCE = FAGMGGJEEDO.BJJBLFDPNCE;
		NECJGKJGDDP = FAGMGGJEEDO.NECJGKJGDDP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LCMECKLNNCK.GetHashCode();
		if (JMLMCLKDELH != 0)
		{
			num ^= JMLMCLKDELH.GetHashCode();
		}
		if (DCJEEPFNCAC != 0)
		{
			num ^= DCJEEPFNCAC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
