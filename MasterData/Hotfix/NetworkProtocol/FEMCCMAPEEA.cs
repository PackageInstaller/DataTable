using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FEMCCMAPEEA : IMessage<FEMCCMAPEEA>, IMessage, IEquatable<FEMCCMAPEEA>, IDeepCloneable<FEMCCMAPEEA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FEMCCMAPEEA> MMNJJHHIGGP = new MessageParser<FEMCCMAPEEA>(() => new FEMCCMAPEEA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKCKPKKHDLE = 1;

	private static readonly FieldCodec<uint> CDOBCEJHKNK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LPAFGMKPMCF = new RepeatedField<uint>();

	public const int JKGFACKKACP = 2;

	private uint HBKCMAECECF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FEMCCMAPEEA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(137);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AKAJAJADOPP => LPAFGMKPMCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FEKLIJBAEAJ
	{
		get
		{
			return HBKCMAECECF;
		}
		set
		{
			HBKCMAECECF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEMCCMAPEEA Clone()
	{
		return new FEMCCMAPEEA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEMCCMAPEEA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEMCCMAPEEA(FEMCCMAPEEA FAGMGGJEEDO)
		: this()
	{
		LPAFGMKPMCF = FAGMGGJEEDO.LPAFGMKPMCF.Clone();
		HBKCMAECECF = FAGMGGJEEDO.HBKCMAECECF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FEMCCMAPEEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LPAFGMKPMCF.Equals(FAGMGGJEEDO.LPAFGMKPMCF))
		{
			return false;
		}
		if (FEKLIJBAEAJ != FAGMGGJEEDO.FEKLIJBAEAJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29148u;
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
			case 10u:
				LPAFGMKPMCF.AddEntriesFrom(ref NJLELAOLJLP, CDOBCEJHKNK);
				break;
			case 16u:
				FEKLIJBAEAJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LPAFGMKPMCF.CalculateSize(CDOBCEJHKNK);
		if (FEKLIJBAEAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEKLIJBAEAJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEMCCMAPEEA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LPAFGMKPMCF.WriteTo(ref PIDKCNDGKEF, CDOBCEJHKNK);
		if (FEKLIJBAEAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FEKLIJBAEAJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
		num ^= LPAFGMKPMCF.GetHashCode();
		if (FEKLIJBAEAJ != 0)
		{
			num ^= FEKLIJBAEAJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FEMCCMAPEEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LPAFGMKPMCF.Add(FAGMGGJEEDO.LPAFGMKPMCF);
			if (FAGMGGJEEDO.FEKLIJBAEAJ != 0)
			{
				FEKLIJBAEAJ = FAGMGGJEEDO.FEKLIJBAEAJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
