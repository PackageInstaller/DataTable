using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGDAOKGJLOM : IMessage<AGDAOKGJLOM>, IMessage, IEquatable<AGDAOKGJLOM>, IDeepCloneable<AGDAOKGJLOM>, IBufferMessage
{
	private static readonly MessageParser<AGDAOKGJLOM> MMNJJHHIGGP = new MessageParser<AGDAOKGJLOM>(() => new AGDAOKGJLOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MAGOKFADIIP = 1;

	private uint FLJFLIKAKCJ;

	public const int EPMGMOPFDMO = 2;

	private JNNOPMJGDFF HGLPJDDMKIM;

	public const int KIKFDODOACD = 3;

	private static readonly FieldCodec<PDIGOCPAIDE> FIDHJHLMFPC = FieldCodec.ForMessage(26u, PDIGOCPAIDE.IDHIIDONIOL);

	private readonly RepeatedField<PDIGOCPAIDE> AFCKLKEJFDE = new RepeatedField<PDIGOCPAIDE>();

	public const int KGLCGPBHJAA = 4;

	private static readonly FieldCodec<GCENHIFKCIF> JABENHOIKFG = FieldCodec.ForMessage(34u, GCENHIFKCIF.IDHIIDONIOL);

	private readonly RepeatedField<GCENHIFKCIF> OECIDFNJLBM = new RepeatedField<GCENHIFKCIF>();

	public const int HNPIPHFOBJA = 5;

	private static readonly FieldCodec<PBNNMNLLBDO> OIEAGPJIOHG = FieldCodec.ForMessage(42u, PBNNMNLLBDO.IDHIIDONIOL);

	private readonly RepeatedField<PBNNMNLLBDO> BDEMBBKIPLN = new RepeatedField<PBNNMNLLBDO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AGDAOKGJLOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HIEIAKBBOAE
	{
		get
		{
			return FLJFLIKAKCJ;
		}
		set
		{
			FLJFLIKAKCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JNNOPMJGDFF GOELMPBOIIP
	{
		get
		{
			return HGLPJDDMKIM;
		}
		set
		{
			HGLPJDDMKIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PDIGOCPAIDE> LGJKMGFNMMA => AFCKLKEJFDE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GCENHIFKCIF> BCCCLNIGICL => OECIDFNJLBM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PBNNMNLLBDO> EOOHBHDPOND => BDEMBBKIPLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AGDAOKGJLOM Clone()
	{
		return new AGDAOKGJLOM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGDAOKGJLOM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGDAOKGJLOM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AGDAOKGJLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HIEIAKBBOAE != 0)
		{
			HIEIAKBBOAE = FAGMGGJEEDO.HIEIAKBBOAE;
		}
		if (FAGMGGJEEDO.HGLPJDDMKIM != null)
		{
			if (HGLPJDDMKIM == null)
			{
				GOELMPBOIIP = new JNNOPMJGDFF();
			}
			GOELMPBOIIP.MergeFrom(FAGMGGJEEDO.GOELMPBOIIP);
		}
		AFCKLKEJFDE.Add(FAGMGGJEEDO.AFCKLKEJFDE);
		OECIDFNJLBM.Add(FAGMGGJEEDO.OECIDFNJLBM);
		BDEMBBKIPLN.Add(FAGMGGJEEDO.BDEMBBKIPLN);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HIEIAKBBOAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIEIAKBBOAE);
		}
		if (HGLPJDDMKIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOELMPBOIIP);
		}
		num += AFCKLKEJFDE.CalculateSize(FIDHJHLMFPC);
		num += OECIDFNJLBM.CalculateSize(JABENHOIKFG);
		num += BDEMBBKIPLN.CalculateSize(OIEAGPJIOHG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 8u:
				HIEIAKBBOAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (HGLPJDDMKIM == null)
				{
					GOELMPBOIIP = new JNNOPMJGDFF();
				}
				NJLELAOLJLP.ReadMessage(GOELMPBOIIP);
				break;
			case 26u:
				AFCKLKEJFDE.AddEntriesFrom(ref NJLELAOLJLP, FIDHJHLMFPC);
				break;
			case 34u:
				OECIDFNJLBM.AddEntriesFrom(ref NJLELAOLJLP, JABENHOIKFG);
				break;
			case 42u:
				BDEMBBKIPLN.AddEntriesFrom(ref NJLELAOLJLP, OIEAGPJIOHG);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HIEIAKBBOAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HIEIAKBBOAE);
		}
		if (HGLPJDDMKIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOELMPBOIIP);
		}
		AFCKLKEJFDE.WriteTo(ref PIDKCNDGKEF, FIDHJHLMFPC);
		OECIDFNJLBM.WriteTo(ref PIDKCNDGKEF, JABENHOIKFG);
		BDEMBBKIPLN.WriteTo(ref PIDKCNDGKEF, OIEAGPJIOHG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AGDAOKGJLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HIEIAKBBOAE != FAGMGGJEEDO.HIEIAKBBOAE)
		{
			return false;
		}
		if (!object.Equals(GOELMPBOIIP, FAGMGGJEEDO.GOELMPBOIIP))
		{
			return false;
		}
		if (!AFCKLKEJFDE.Equals(FAGMGGJEEDO.AFCKLKEJFDE))
		{
			return false;
		}
		if (!OECIDFNJLBM.Equals(FAGMGGJEEDO.OECIDFNJLBM))
		{
			return false;
		}
		if (!BDEMBBKIPLN.Equals(FAGMGGJEEDO.BDEMBBKIPLN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AGDAOKGJLOM(AGDAOKGJLOM FAGMGGJEEDO)
		: this()
	{
		FLJFLIKAKCJ = FAGMGGJEEDO.FLJFLIKAKCJ;
		HGLPJDDMKIM = ((FAGMGGJEEDO.HGLPJDDMKIM != null) ? FAGMGGJEEDO.HGLPJDDMKIM.Clone() : null);
		AFCKLKEJFDE = FAGMGGJEEDO.AFCKLKEJFDE.Clone();
		OECIDFNJLBM = FAGMGGJEEDO.OECIDFNJLBM.Clone();
		BDEMBBKIPLN = FAGMGGJEEDO.BDEMBBKIPLN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HIEIAKBBOAE != 0)
		{
			num ^= HIEIAKBBOAE.GetHashCode();
		}
		if (HGLPJDDMKIM != null)
		{
			num ^= GOELMPBOIIP.GetHashCode();
		}
		num ^= AFCKLKEJFDE.GetHashCode();
		num ^= OECIDFNJLBM.GetHashCode();
		num ^= BDEMBBKIPLN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
