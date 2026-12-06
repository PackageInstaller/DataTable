using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class GOKKBKJGFBI : IMessage<GOKKBKJGFBI>, IMessage, IEquatable<GOKKBKJGFBI>, IDeepCloneable<GOKKBKJGFBI>, IBufferMessage
{
	private static readonly MessageParser<GOKKBKJGFBI> MMNJJHHIGGP = new MessageParser<GOKKBKJGFBI>(() => new GOKKBKJGFBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KEMMBKNFKOO = 1;

	private HKDEGLLPAMK JNILCCIIGHN;

	public const int PLLJBPNNIJF = 2;

	private CHAADCFJHMH FMFLHHDEMED;

	public const int LKPBJFDBGIJ = 3;

	private static readonly FieldCodec<PFDJEIJMIDA> CDJAKNNAJPL = FieldCodec.ForMessage(26u, PFDJEIJMIDA.IDHIIDONIOL);

	private readonly RepeatedField<PFDJEIJMIDA> BBNALJPIKLN = new RepeatedField<PFDJEIJMIDA>();

	public const int FGFNILHAJJN = 4;

	private AIENNFFOJEB LBDIEMPGFAC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GOKKBKJGFBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public HKDEGLLPAMK HIHOHJPGHJA
	{
		get
		{
			return JNILCCIIGHN;
		}
		set
		{
			JNILCCIIGHN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public CHAADCFJHMH JOGOPOIAKBA
	{
		get
		{
			return FMFLHHDEMED;
		}
		set
		{
			FMFLHHDEMED = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<PFDJEIJMIDA> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public AIENNFFOJEB HBCPBNJCBNM
	{
		get
		{
			return LBDIEMPGFAC;
		}
		set
		{
			LBDIEMPGFAC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JNILCCIIGHN != null)
		{
			num ^= HIHOHJPGHJA.GetHashCode();
		}
		if (FMFLHHDEMED != null)
		{
			num ^= JOGOPOIAKBA.GetHashCode();
		}
		num ^= BBNALJPIKLN.GetHashCode();
		if (LBDIEMPGFAC != null)
		{
			num ^= HBCPBNJCBNM.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GOKKBKJGFBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HIHOHJPGHJA, FAGMGGJEEDO.HIHOHJPGHJA))
		{
			return false;
		}
		if (!object.Equals(JOGOPOIAKBA, FAGMGGJEEDO.JOGOPOIAKBA))
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!object.Equals(HBCPBNJCBNM, FAGMGGJEEDO.HBCPBNJCBNM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOKKBKJGFBI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GOKKBKJGFBI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JNILCCIIGHN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(HIHOHJPGHJA);
		}
		if (FMFLHHDEMED != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(JOGOPOIAKBA);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (LBDIEMPGFAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HBCPBNJCBNM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GOKKBKJGFBI Clone()
	{
		return new GOKKBKJGFBI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JNILCCIIGHN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HIHOHJPGHJA);
		}
		if (FMFLHHDEMED != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JOGOPOIAKBA);
		}
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (LBDIEMPGFAC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HBCPBNJCBNM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GOKKBKJGFBI(GOKKBKJGFBI FAGMGGJEEDO)
		: this()
	{
		JNILCCIIGHN = ((FAGMGGJEEDO.JNILCCIIGHN != null) ? FAGMGGJEEDO.JNILCCIIGHN.Clone() : null);
		FMFLHHDEMED = ((FAGMGGJEEDO.FMFLHHDEMED != null) ? FAGMGGJEEDO.FMFLHHDEMED.Clone() : null);
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		LBDIEMPGFAC = ((FAGMGGJEEDO.LBDIEMPGFAC != null) ? FAGMGGJEEDO.LBDIEMPGFAC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GOKKBKJGFBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JNILCCIIGHN != null)
		{
			if (JNILCCIIGHN == null)
			{
				HIHOHJPGHJA = new HKDEGLLPAMK();
			}
			HIHOHJPGHJA.MergeFrom(FAGMGGJEEDO.HIHOHJPGHJA);
		}
		if (FAGMGGJEEDO.FMFLHHDEMED != null)
		{
			if (FMFLHHDEMED == null)
			{
				JOGOPOIAKBA = new CHAADCFJHMH();
			}
			JOGOPOIAKBA.MergeFrom(FAGMGGJEEDO.JOGOPOIAKBA);
		}
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.LBDIEMPGFAC != null)
		{
			if (LBDIEMPGFAC == null)
			{
				HBCPBNJCBNM = new AIENNFFOJEB();
			}
			HBCPBNJCBNM.MergeFrom(FAGMGGJEEDO.HBCPBNJCBNM);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (JNILCCIIGHN == null)
				{
					HIHOHJPGHJA = new HKDEGLLPAMK();
				}
				NJLELAOLJLP.ReadMessage(HIHOHJPGHJA);
				break;
			case 18u:
				if (FMFLHHDEMED == null)
				{
					JOGOPOIAKBA = new CHAADCFJHMH();
				}
				NJLELAOLJLP.ReadMessage(JOGOPOIAKBA);
				break;
			case 26u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 34u:
				if (LBDIEMPGFAC == null)
				{
					HBCPBNJCBNM = new AIENNFFOJEB();
				}
				NJLELAOLJLP.ReadMessage(HBCPBNJCBNM);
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
}
