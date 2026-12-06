using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KEKONCLOOEG : IMessage<KEKONCLOOEG>, IMessage, IEquatable<KEKONCLOOEG>, IDeepCloneable<KEKONCLOOEG>, IBufferMessage
{
	private static readonly MessageParser<KEKONCLOOEG> MMNJJHHIGGP = new MessageParser<KEKONCLOOEG>(() => new KEKONCLOOEG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KAPFLDAODCJ = 1;

	private bool CFPGMINJHLJ;

	public const int JIOAIPDCMGI = 2;

	private uint NOJDOBHCJIO;

	public const int NHODKBLNIAB = 3;

	private static readonly MapField<uint, uint>.Codec OCGNPPNKOHN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> BKIOPCGACNA = new MapField<uint, uint>();

	public const int HCADNPFCBOA = 4;

	private static readonly MapField<ulong, NMHBECAIFPC>.Codec DHIAFGLDONF = new MapField<ulong, NMHBECAIFPC>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, NMHBECAIFPC.IDHIIDONIOL), 34u);

	private readonly MapField<ulong, NMHBECAIFPC> KJHDPMEKIEL = new MapField<ulong, NMHBECAIFPC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KEKONCLOOEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AMIMBJODCHH
	{
		get
		{
			return CFPGMINJHLJ;
		}
		set
		{
			CFPGMINJHLJ = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CFAGEAGKLIM => BKIOPCGACNA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, NMHBECAIFPC> NHPBMHOLNIJ => KJHDPMEKIEL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KEKONCLOOEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AMIMBJODCHH != FAGMGGJEEDO.AMIMBJODCHH)
		{
			return false;
		}
		if (PPIOEMOGIAI != FAGMGGJEEDO.PPIOEMOGIAI)
		{
			return false;
		}
		if (!CFAGEAGKLIM.Equals(FAGMGGJEEDO.CFAGEAGKLIM))
		{
			return false;
		}
		if (!NHPBMHOLNIJ.Equals(FAGMGGJEEDO.NHPBMHOLNIJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEKONCLOOEG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEKONCLOOEG(KEKONCLOOEG FAGMGGJEEDO)
		: this()
	{
		CFPGMINJHLJ = FAGMGGJEEDO.CFPGMINJHLJ;
		NOJDOBHCJIO = FAGMGGJEEDO.NOJDOBHCJIO;
		BKIOPCGACNA = FAGMGGJEEDO.BKIOPCGACNA.Clone();
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AMIMBJODCHH)
		{
			num += 2;
		}
		if (PPIOEMOGIAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPIOEMOGIAI);
		}
		num += BKIOPCGACNA.CalculateSize(OCGNPPNKOHN);
		num += KJHDPMEKIEL.CalculateSize(DHIAFGLDONF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				AMIMBJODCHH = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				PPIOEMOGIAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BKIOPCGACNA.AddEntriesFrom(ref NJLELAOLJLP, OCGNPPNKOHN);
				break;
			case 34u:
				KJHDPMEKIEL.AddEntriesFrom(ref NJLELAOLJLP, DHIAFGLDONF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AMIMBJODCHH)
		{
			num ^= AMIMBJODCHH.GetHashCode();
		}
		if (PPIOEMOGIAI != 0)
		{
			num ^= PPIOEMOGIAI.GetHashCode();
		}
		num ^= CFAGEAGKLIM.GetHashCode();
		num ^= NHPBMHOLNIJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AMIMBJODCHH)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(AMIMBJODCHH);
		}
		if (PPIOEMOGIAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPIOEMOGIAI);
		}
		BKIOPCGACNA.WriteTo(ref PIDKCNDGKEF, OCGNPPNKOHN);
		KJHDPMEKIEL.WriteTo(ref PIDKCNDGKEF, DHIAFGLDONF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KEKONCLOOEG Clone()
	{
		return new KEKONCLOOEG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEKONCLOOEG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KEKONCLOOEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AMIMBJODCHH)
			{
				AMIMBJODCHH = FAGMGGJEEDO.AMIMBJODCHH;
			}
			if (FAGMGGJEEDO.PPIOEMOGIAI != 0)
			{
				PPIOEMOGIAI = FAGMGGJEEDO.PPIOEMOGIAI;
			}
			BKIOPCGACNA.Add(FAGMGGJEEDO.BKIOPCGACNA);
			KJHDPMEKIEL.Add(FAGMGGJEEDO.KJHDPMEKIEL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
