using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class JGOALOFCOJB : IMessage<JGOALOFCOJB>, IMessage, IEquatable<JGOALOFCOJB>, IDeepCloneable<JGOALOFCOJB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JGOALOFCOJB> MMNJJHHIGGP = new MessageParser<JGOALOFCOJB>(() => new JGOALOFCOJB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JIOAIPDCMGI = 1;

	private uint NOJDOBHCJIO;

	public const int NHODKBLNIAB = 2;

	private static readonly MapField<uint, uint>.Codec OCGNPPNKOHN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> BKIOPCGACNA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGOALOFCOJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PPIOEMOGIAI
	{
		get
		{
			return NOJDOBHCJIO;
		}
		set
		{
			NOJDOBHCJIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CFAGEAGKLIM => BKIOPCGACNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGOALOFCOJB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JGOALOFCOJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPIOEMOGIAI != 0)
			{
				PPIOEMOGIAI = FAGMGGJEEDO.PPIOEMOGIAI;
			}
			BKIOPCGACNA.Add(FAGMGGJEEDO.BKIOPCGACNA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PPIOEMOGIAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPIOEMOGIAI);
		}
		num += BKIOPCGACNA.CalculateSize(OCGNPPNKOHN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPIOEMOGIAI != 0)
		{
			num ^= PPIOEMOGIAI.GetHashCode();
		}
		num ^= CFAGEAGKLIM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 12411u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGOALOFCOJB(JGOALOFCOJB FAGMGGJEEDO)
		: this()
	{
		NOJDOBHCJIO = FAGMGGJEEDO.NOJDOBHCJIO;
		BKIOPCGACNA = FAGMGGJEEDO.BKIOPCGACNA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PPIOEMOGIAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPIOEMOGIAI);
		}
		BKIOPCGACNA.WriteTo(ref PIDKCNDGKEF, OCGNPPNKOHN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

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
			case 8u:
				PPIOEMOGIAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BKIOPCGACNA.AddEntriesFrom(ref NJLELAOLJLP, OCGNPPNKOHN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGOALOFCOJB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGOALOFCOJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPIOEMOGIAI != FAGMGGJEEDO.PPIOEMOGIAI)
		{
			return false;
		}
		if (!CFAGEAGKLIM.Equals(FAGMGGJEEDO.CFAGEAGKLIM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGOALOFCOJB Clone()
	{
		return new JGOALOFCOJB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
