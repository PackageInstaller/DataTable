using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ADNNANPKMMO : IMessage<ADNNANPKMMO>, IMessage, IEquatable<ADNNANPKMMO>, IDeepCloneable<ADNNANPKMMO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ADNNANPKMMO> MMNJJHHIGGP = new MessageParser<ADNNANPKMMO>(() => new ADNNANPKMMO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGOECJMOCLC = 1;

	private string BIEBIKNGKIC = "";

	public const int AKMCPJMJFHH = 2;

	private string IGFNIBMPELF = "";

	public const int HGFHHCNFODA = 3;

	private bool OEIJCPAIFOM;

	public const int BIBOJALDHHK = 4;

	private uint IMKOFBAJBII;

	public const int JPKNPDLNHFP = 5;

	private uint MNCOAKOCBKF;

	public const int EGBJCDFMHGB = 6;

	private DKBLEJMPCPE PNILCIBEBOB;

	public const int MEFLGCHBACO = 7;

	private static readonly FieldCodec<uint> GLNLBEFCDDM = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CKACONHNDPE = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ADNNANPKMMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string JJOCFLFDMEB
	{
		get
		{
			return IGFNIBMPELF;
		}
		set
		{
			IGFNIBMPELF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PCEABPNNHDP
	{
		get
		{
			return OEIJCPAIFOM;
		}
		set
		{
			OEIJCPAIFOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEPCNPBNCON
	{
		get
		{
			return IMKOFBAJBII;
		}
		set
		{
			IMKOFBAJBII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FBNJHONFMOB
	{
		get
		{
			return MNCOAKOCBKF;
		}
		set
		{
			MNCOAKOCBKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKBLEJMPCPE NHEALLGIAOD
	{
		get
		{
			return PNILCIBEBOB;
		}
		set
		{
			PNILCIBEBOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> ABFBMMMEEHJ => CKACONHNDPE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADNNANPKMMO(ADNNANPKMMO FAGMGGJEEDO)
		: this()
	{
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		IGFNIBMPELF = FAGMGGJEEDO.IGFNIBMPELF;
		OEIJCPAIFOM = FAGMGGJEEDO.OEIJCPAIFOM;
		IMKOFBAJBII = FAGMGGJEEDO.IMKOFBAJBII;
		MNCOAKOCBKF = FAGMGGJEEDO.MNCOAKOCBKF;
		PNILCIBEBOB = ((FAGMGGJEEDO.PNILCIBEBOB != null) ? FAGMGGJEEDO.PNILCIBEBOB.Clone() : null);
		CKACONHNDPE = FAGMGGJEEDO.CKACONHNDPE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(JJOCFLFDMEB);
		}
		if (PCEABPNNHDP)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(PCEABPNNHDP);
		}
		if (IEPCNPBNCON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FBNJHONFMOB);
		}
		if (PNILCIBEBOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NHEALLGIAOD);
		}
		CKACONHNDPE.WriteTo(ref PIDKCNDGKEF, GLNLBEFCDDM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 10u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				JJOCFLFDMEB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				PCEABPNNHDP = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				IEPCNPBNCON = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FBNJHONFMOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (PNILCIBEBOB == null)
				{
					NHEALLGIAOD = new DKBLEJMPCPE();
				}
				NJLELAOLJLP.ReadMessage(NHEALLGIAOD);
				break;
			case 56u:
			case 58u:
				CKACONHNDPE.AddEntriesFrom(ref NJLELAOLJLP, GLNLBEFCDDM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ADNNANPKMMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.JJOCFLFDMEB.Length != 0)
		{
			JJOCFLFDMEB = FAGMGGJEEDO.JJOCFLFDMEB;
		}
		if (FAGMGGJEEDO.PCEABPNNHDP)
		{
			PCEABPNNHDP = FAGMGGJEEDO.PCEABPNNHDP;
		}
		if (FAGMGGJEEDO.IEPCNPBNCON != 0)
		{
			IEPCNPBNCON = FAGMGGJEEDO.IEPCNPBNCON;
		}
		if (FAGMGGJEEDO.FBNJHONFMOB != 0)
		{
			FBNJHONFMOB = FAGMGGJEEDO.FBNJHONFMOB;
		}
		if (FAGMGGJEEDO.PNILCIBEBOB != null)
		{
			if (PNILCIBEBOB == null)
			{
				NHEALLGIAOD = new DKBLEJMPCPE();
			}
			NHEALLGIAOD.MergeFrom(FAGMGGJEEDO.NHEALLGIAOD);
		}
		CKACONHNDPE.Add(FAGMGGJEEDO.CKACONHNDPE);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJOCFLFDMEB);
		}
		if (PCEABPNNHDP)
		{
			num += 2;
		}
		if (IEPCNPBNCON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCNPBNCON);
		}
		if (FBNJHONFMOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNJHONFMOB);
		}
		if (PNILCIBEBOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHEALLGIAOD);
		}
		num += CKACONHNDPE.CalculateSize(GLNLBEFCDDM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADNNANPKMMO Clone()
	{
		return new ADNNANPKMMO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADNNANPKMMO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (JJOCFLFDMEB.Length != 0)
		{
			num ^= JJOCFLFDMEB.GetHashCode();
		}
		if (PCEABPNNHDP)
		{
			num ^= PCEABPNNHDP.GetHashCode();
		}
		if (IEPCNPBNCON != 0)
		{
			num ^= IEPCNPBNCON.GetHashCode();
		}
		if (FBNJHONFMOB != 0)
		{
			num ^= FBNJHONFMOB.GetHashCode();
		}
		if (PNILCIBEBOB != null)
		{
			num ^= NHEALLGIAOD.GetHashCode();
		}
		num ^= CKACONHNDPE.GetHashCode();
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
		return Equals(FAGMGGJEEDO as ADNNANPKMMO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 21906u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ADNNANPKMMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (JJOCFLFDMEB != FAGMGGJEEDO.JJOCFLFDMEB)
		{
			return false;
		}
		if (PCEABPNNHDP != FAGMGGJEEDO.PCEABPNNHDP)
		{
			return false;
		}
		if (IEPCNPBNCON != FAGMGGJEEDO.IEPCNPBNCON)
		{
			return false;
		}
		if (FBNJHONFMOB != FAGMGGJEEDO.FBNJHONFMOB)
		{
			return false;
		}
		if (!object.Equals(NHEALLGIAOD, FAGMGGJEEDO.NHEALLGIAOD))
		{
			return false;
		}
		if (!CKACONHNDPE.Equals(FAGMGGJEEDO.CKACONHNDPE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
