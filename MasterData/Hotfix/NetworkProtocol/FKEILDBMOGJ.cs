using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FKEILDBMOGJ : IMessage<FKEILDBMOGJ>, IMessage, IEquatable<FKEILDBMOGJ>, IDeepCloneable<FKEILDBMOGJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FKEILDBMOGJ> MMNJJHHIGGP = new MessageParser<FKEILDBMOGJ>(() => new FKEILDBMOGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int NIJOIAFJJHO = 2;

	private bool CJLLPMHLOMO;

	public const int DAFHBEMCFMG = 3;

	private static readonly FieldCodec<JNGHCLDEGDI> EEHNFBMAMPM = FieldCodec.ForMessage(26u, JNGHCLDEGDI.IDHIIDONIOL);

	private readonly RepeatedField<JNGHCLDEGDI> GPDFIMFKKCF = new RepeatedField<JNGHCLDEGDI>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FKEILDBMOGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JICBBPKPFFC
	{
		get
		{
			return CJLLPMHLOMO;
		}
		set
		{
			CJLLPMHLOMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JNGHCLDEGDI> EAIDKDPDABO => GPDFIMFKKCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FKEILDBMOGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (JICBBPKPFFC != FAGMGGJEEDO.JICBBPKPFFC)
		{
			return false;
		}
		if (!GPDFIMFKKCF.Equals(FAGMGGJEEDO.GPDFIMFKKCF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKEILDBMOGJ()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 10429u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FKEILDBMOGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.JICBBPKPFFC)
			{
				JICBBPKPFFC = FAGMGGJEEDO.JICBBPKPFFC;
			}
			GPDFIMFKKCF.Add(FAGMGGJEEDO.GPDFIMFKKCF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKEILDBMOGJ(FKEILDBMOGJ FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		CJLLPMHLOMO = FAGMGGJEEDO.CJLLPMHLOMO;
		GPDFIMFKKCF = FAGMGGJEEDO.GPDFIMFKKCF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (JICBBPKPFFC)
		{
			num += 2;
		}
		num += GPDFIMFKKCF.CalculateSize(EEHNFBMAMPM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (JICBBPKPFFC)
		{
			num ^= JICBBPKPFFC.GetHashCode();
		}
		num ^= GPDFIMFKKCF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKEILDBMOGJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				JICBBPKPFFC = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				GPDFIMFKKCF.AddEntriesFrom(ref NJLELAOLJLP, EEHNFBMAMPM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKEILDBMOGJ Clone()
	{
		return new FKEILDBMOGJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (JICBBPKPFFC)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(JICBBPKPFFC);
		}
		GPDFIMFKKCF.WriteTo(ref PIDKCNDGKEF, EEHNFBMAMPM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
