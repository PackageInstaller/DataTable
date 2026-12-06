using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGLDGJKODAC : IMessage<KGLDGJKODAC>, IMessage, IEquatable<KGLDGJKODAC>, IDeepCloneable<KGLDGJKODAC>, IBufferMessage
{
	private static readonly MessageParser<KGLDGJKODAC> MMNJJHHIGGP = new MessageParser<KGLDGJKODAC>(() => new KGLDGJKODAC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MPEMJMLDCMC = 1;

	private static readonly FieldCodec<GGDOJHAJOOC> JFFENANLLHA = FieldCodec.ForMessage(10u, GGDOJHAJOOC.IDHIIDONIOL);

	private readonly RepeatedField<GGDOJHAJOOC> PMCKPLIDMKN = new RepeatedField<GGDOJHAJOOC>();

	public const int CAOEIFLFLNK = 2;

	private GGDOJHAJOOC HPFOIBPBNLF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KGLDGJKODAC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GGDOJHAJOOC> BPAMDEBIHLO => PMCKPLIDMKN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGDOJHAJOOC ODLIFPGDDFM
	{
		get
		{
			return HPFOIBPBNLF;
		}
		set
		{
			HPFOIBPBNLF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KGLDGJKODAC(KGLDGJKODAC FAGMGGJEEDO)
		: this()
	{
		PMCKPLIDMKN = FAGMGGJEEDO.PMCKPLIDMKN.Clone();
		HPFOIBPBNLF = ((FAGMGGJEEDO.HPFOIBPBNLF != null) ? FAGMGGJEEDO.HPFOIBPBNLF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KGLDGJKODAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PMCKPLIDMKN.Equals(FAGMGGJEEDO.PMCKPLIDMKN))
		{
			return false;
		}
		if (!object.Equals(ODLIFPGDDFM, FAGMGGJEEDO.ODLIFPGDDFM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGLDGJKODAC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KGLDGJKODAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		PMCKPLIDMKN.Add(FAGMGGJEEDO.PMCKPLIDMKN);
		if (FAGMGGJEEDO.HPFOIBPBNLF != null)
		{
			if (HPFOIBPBNLF == null)
			{
				ODLIFPGDDFM = new GGDOJHAJOOC();
			}
			ODLIFPGDDFM.MergeFrom(FAGMGGJEEDO.ODLIFPGDDFM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGLDGJKODAC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				PMCKPLIDMKN.AddEntriesFrom(ref NJLELAOLJLP, JFFENANLLHA);
				break;
			case 18u:
				if (HPFOIBPBNLF == null)
				{
					ODLIFPGDDFM = new GGDOJHAJOOC();
				}
				NJLELAOLJLP.ReadMessage(ODLIFPGDDFM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KGLDGJKODAC Clone()
	{
		return new KGLDGJKODAC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PMCKPLIDMKN.GetHashCode();
		if (HPFOIBPBNLF != null)
		{
			num ^= ODLIFPGDDFM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PMCKPLIDMKN.CalculateSize(JFFENANLLHA);
		if (HPFOIBPBNLF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODLIFPGDDFM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PMCKPLIDMKN.WriteTo(ref PIDKCNDGKEF, JFFENANLLHA);
		if (HPFOIBPBNLF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ODLIFPGDDFM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
