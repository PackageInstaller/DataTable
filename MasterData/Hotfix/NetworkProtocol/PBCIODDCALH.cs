using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PBCIODDCALH : IMessage<PBCIODDCALH>, IMessage, IEquatable<PBCIODDCALH>, IDeepCloneable<PBCIODDCALH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PBCIODDCALH> MMNJJHHIGGP = new MessageParser<PBCIODDCALH>(() => new PBCIODDCALH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHMGOHHPIBE = 1;

	private static readonly FieldCodec<NIEEKLHGOHN> HMAEGCFHMDK = FieldCodec.ForMessage(10u, NIEEKLHGOHN.IDHIIDONIOL);

	private readonly RepeatedField<NIEEKLHGOHN> EANAOEPOCFD = new RepeatedField<NIEEKLHGOHN>();

	public const int NPLDFFLMEFO = 2;

	private static readonly FieldCodec<MFGKAOKKJKG> OOKFEIHPHHG = FieldCodec.ForMessage(18u, MFGKAOKKJKG.IDHIIDONIOL);

	private readonly RepeatedField<MFGKAOKKJKG> FLFFCKCJLNN = new RepeatedField<MFGKAOKKJKG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PBCIODDCALH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(37);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NIEEKLHGOHN> KNEDMFJMJHA => EANAOEPOCFD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MFGKAOKKJKG> AKPBPMDOOCA => FLFFCKCJLNN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PBCIODDCALH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EANAOEPOCFD.Add(FAGMGGJEEDO.EANAOEPOCFD);
			FLFFCKCJLNN.Add(FAGMGGJEEDO.FLFFCKCJLNN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PBCIODDCALH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EANAOEPOCFD.Equals(FAGMGGJEEDO.EANAOEPOCFD))
		{
			return false;
		}
		if (!FLFFCKCJLNN.Equals(FAGMGGJEEDO.FLFFCKCJLNN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBCIODDCALH(PBCIODDCALH FAGMGGJEEDO)
		: this()
	{
		EANAOEPOCFD = FAGMGGJEEDO.EANAOEPOCFD.Clone();
		FLFFCKCJLNN = FAGMGGJEEDO.FLFFCKCJLNN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				EANAOEPOCFD.AddEntriesFrom(ref NJLELAOLJLP, HMAEGCFHMDK);
				break;
			case 18u:
				FLFFCKCJLNN.AddEntriesFrom(ref NJLELAOLJLP, OOKFEIHPHHG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += EANAOEPOCFD.CalculateSize(HMAEGCFHMDK);
		num += FLFFCKCJLNN.CalculateSize(OOKFEIHPHHG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBCIODDCALH()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 21935u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EANAOEPOCFD.GetHashCode();
		num ^= FLFFCKCJLNN.GetHashCode();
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
		return Equals(FAGMGGJEEDO as PBCIODDCALH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		EANAOEPOCFD.WriteTo(ref PIDKCNDGKEF, HMAEGCFHMDK);
		FLFFCKCJLNN.WriteTo(ref PIDKCNDGKEF, OOKFEIHPHHG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PBCIODDCALH Clone()
	{
		return new PBCIODDCALH(this);
	}
}
