using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IDKPGIMNNJC : IMessage<IDKPGIMNNJC>, IMessage, IEquatable<IDKPGIMNNJC>, IDeepCloneable<IDKPGIMNNJC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IDKPGIMNNJC> MMNJJHHIGGP = new MessageParser<IDKPGIMNNJC>(() => new IDKPGIMNNJC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKNGKMLHHJC = 1;

	private PHLLHIOEKEE IEHIGGJDGAB;

	public const int PLFJNGDNNKK = 2;

	private static readonly FieldCodec<uint> OBLHFPHALCP = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AKNMKJBIIAG = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDKPGIMNNJC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(64);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHLLHIOEKEE GJPPMAPDKKF
	{
		get
		{
			return IEHIGGJDGAB;
		}
		set
		{
			IEHIGGJDGAB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PFJDPKLMFBG => AKNMKJBIIAG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IEHIGGJDGAB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GJPPMAPDKKF);
		}
		num += AKNMKJBIIAG.CalculateSize(OBLHFPHALCP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDKPGIMNNJC(IDKPGIMNNJC FAGMGGJEEDO)
		: this()
	{
		IEHIGGJDGAB = ((FAGMGGJEEDO.IEHIGGJDGAB != null) ? FAGMGGJEEDO.IEHIGGJDGAB.Clone() : null);
		AKNMKJBIIAG = FAGMGGJEEDO.AKNMKJBIIAG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IDKPGIMNNJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GJPPMAPDKKF, FAGMGGJEEDO.GJPPMAPDKKF))
		{
			return false;
		}
		if (!AKNMKJBIIAG.Equals(FAGMGGJEEDO.AKNMKJBIIAG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (IEHIGGJDGAB == null)
				{
					GJPPMAPDKKF = new PHLLHIOEKEE();
				}
				NJLELAOLJLP.ReadMessage(GJPPMAPDKKF);
				break;
			case 16u:
			case 18u:
				AKNMKJBIIAG.AddEntriesFrom(ref NJLELAOLJLP, OBLHFPHALCP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEHIGGJDGAB != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GJPPMAPDKKF);
		}
		AKNMKJBIIAG.WriteTo(ref PIDKCNDGKEF, OBLHFPHALCP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29007u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDKPGIMNNJC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDKPGIMNNJC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEHIGGJDGAB != null)
		{
			num ^= GJPPMAPDKKF.GetHashCode();
		}
		num ^= AKNMKJBIIAG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IDKPGIMNNJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IEHIGGJDGAB != null)
		{
			if (IEHIGGJDGAB == null)
			{
				GJPPMAPDKKF = new PHLLHIOEKEE();
			}
			GJPPMAPDKKF.MergeFrom(FAGMGGJEEDO.GJPPMAPDKKF);
		}
		AKNMKJBIIAG.Add(FAGMGGJEEDO.AKNMKJBIIAG);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDKPGIMNNJC Clone()
	{
		return new IDKPGIMNNJC(this);
	}
}
