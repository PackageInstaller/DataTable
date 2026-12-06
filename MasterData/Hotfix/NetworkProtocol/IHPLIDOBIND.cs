using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class IHPLIDOBIND : IMessage<IHPLIDOBIND>, IMessage, IEquatable<IHPLIDOBIND>, IDeepCloneable<IHPLIDOBIND>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JILPDALNAPB
	{
		public enum KGGPIFCFCFF
		{
			[OriginalName("Normal")]
			Normal,
			[OriginalName("Playing")]
			Playing
		}
	}

	private static readonly MessageParser<IHPLIDOBIND> MMNJJHHIGGP = new MessageParser<IHPLIDOBIND>(() => new IHPLIDOBIND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private JILPDALNAPB.KGGPIFCFCFF ENGLNJNNAOJ;

	public const int GNHDJFKFFBF = 2;

	private static readonly FieldCodec<KCIDFDCAJMH> LCKNPBLHAFP = FieldCodec.ForMessage(18u, KCIDFDCAJMH.IDHIIDONIOL);

	private readonly RepeatedField<KCIDFDCAJMH> OGPECADBACO = new RepeatedField<KCIDFDCAJMH>();

	public const int EBPKCGOHPKD = 4;

	private uint ADIGBNCLOPB;

	public const int JHPIDFBKJAE = 5;

	private uint FNDDHADFKFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IHPLIDOBIND> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JILPDALNAPB.KGGPIFCFCFF OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KCIDFDCAJMH> NJBFHPBJMMG => OGPECADBACO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DOGALIJLKEP
	{
		get
		{
			return FNDDHADFKFE;
		}
		set
		{
			FNDDHADFKFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != JILPDALNAPB.KGGPIFCFCFF.Normal)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		num ^= OGPECADBACO.GetHashCode();
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (DOGALIJLKEP != 0)
		{
			num ^= DOGALIJLKEP.GetHashCode();
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != JILPDALNAPB.KGGPIFCFCFF.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		num += OGPECADBACO.CalculateSize(LCKNPBLHAFP);
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (DOGALIJLKEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOGALIJLKEP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHPLIDOBIND Clone()
	{
		return new IHPLIDOBIND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IHPLIDOBIND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != JILPDALNAPB.KGGPIFCFCFF.Normal)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			OGPECADBACO.Add(FAGMGGJEEDO.OGPECADBACO);
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			if (FAGMGGJEEDO.DOGALIJLKEP != 0)
			{
				DOGALIJLKEP = FAGMGGJEEDO.DOGALIJLKEP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != JILPDALNAPB.KGGPIFCFCFF.Normal)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		OGPECADBACO.WriteTo(ref PIDKCNDGKEF, LCKNPBLHAFP);
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (DOGALIJLKEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DOGALIJLKEP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IHPLIDOBIND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (!OGPECADBACO.Equals(FAGMGGJEEDO.OGPECADBACO))
		{
			return false;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (DOGALIJLKEP != FAGMGGJEEDO.DOGALIJLKEP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHPLIDOBIND(IHPLIDOBIND FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		OGPECADBACO = FAGMGGJEEDO.OGPECADBACO.Clone();
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		FNDDHADFKFE = FAGMGGJEEDO.FNDDHADFKFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHPLIDOBIND()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHPLIDOBIND);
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
				OFCHBADIANN = (JILPDALNAPB.KGGPIFCFCFF)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				OGPECADBACO.AddEntriesFrom(ref NJLELAOLJLP, LCKNPBLHAFP);
				break;
			case 32u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DOGALIJLKEP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
