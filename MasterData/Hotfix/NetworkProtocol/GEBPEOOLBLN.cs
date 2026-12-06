using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GEBPEOOLBLN : IMessage<GEBPEOOLBLN>, IMessage, IEquatable<GEBPEOOLBLN>, IDeepCloneable<GEBPEOOLBLN>, IBufferMessage
{
	public enum JCAJHNMMCDN
	{
		None = 0,
		NrtLineUpExtra = 2,
		HighLvPvpLineUpExtra = 3
	}

	private static readonly MessageParser<GEBPEOOLBLN> MMNJJHHIGGP = new MessageParser<GEBPEOOLBLN>(() => new GEBPEOOLBLN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBOEKIONMBI = 1;

	private static readonly FieldCodec<ADICMNFOKOA> OMKNKBFIHFH = FieldCodec.ForMessage(10u, ADICMNFOKOA.IDHIIDONIOL);

	private readonly RepeatedField<ADICMNFOKOA> NOAPBDNBHKD = new RepeatedField<ADICMNFOKOA>();

	public const int PMEDDAOGCOF = 2;

	public const int NONLIABLPOO = 3;

	public const int LKPBJFDBGIJ = 4;

	private ECPAPIINCNE BBNALJPIKLN;

	private object EJAAPEFDGPF;

	private JCAJHNMMCDN LLFLPKCBCOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GEBPEOOLBLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(28);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ADICMNFOKOA> JMFFBCCOEKL => NOAPBDNBHKD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MODBAALMGHH ACDEFHPJFMN
	{
		get
		{
			if (LLFLPKCBCOF != JCAJHNMMCDN.NrtLineUpExtra)
			{
				return null;
			}
			return (MODBAALMGHH)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? JCAJHNMMCDN.NrtLineUpExtra : JCAJHNMMCDN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJEHEEHDAMK EEEMPNLDDPD
	{
		get
		{
			if (LLFLPKCBCOF != JCAJHNMMCDN.HighLvPvpLineUpExtra)
			{
				return null;
			}
			return (AJEHEEHDAMK)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? JCAJHNMMCDN.HighLvPvpLineUpExtra : JCAJHNMMCDN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ECPAPIINCNE NNLNCDFHMCM
	{
		get
		{
			return BBNALJPIKLN;
		}
		set
		{
			BBNALJPIKLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JCAJHNMMCDN NKPBLBNDFCH => LLFLPKCBCOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GEBPEOOLBLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		NOAPBDNBHKD.Add(FAGMGGJEEDO.NOAPBDNBHKD);
		if (FAGMGGJEEDO.BBNALJPIKLN != null)
		{
			if (BBNALJPIKLN == null)
			{
				NNLNCDFHMCM = new ECPAPIINCNE();
			}
			NNLNCDFHMCM.MergeFrom(FAGMGGJEEDO.NNLNCDFHMCM);
		}
		switch (FAGMGGJEEDO.NKPBLBNDFCH)
		{
		case JCAJHNMMCDN.NrtLineUpExtra:
			if (ACDEFHPJFMN == null)
			{
				ACDEFHPJFMN = new MODBAALMGHH();
			}
			ACDEFHPJFMN.MergeFrom(FAGMGGJEEDO.ACDEFHPJFMN);
			break;
		case JCAJHNMMCDN.HighLvPvpLineUpExtra:
			if (EEEMPNLDDPD == null)
			{
				EEEMPNLDDPD = new AJEHEEHDAMK();
			}
			EEEMPNLDDPD.MergeFrom(FAGMGGJEEDO.EEEMPNLDDPD);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GEBPEOOLBLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NOAPBDNBHKD.Equals(FAGMGGJEEDO.NOAPBDNBHKD))
		{
			return false;
		}
		if (!object.Equals(ACDEFHPJFMN, FAGMGGJEEDO.ACDEFHPJFMN))
		{
			return false;
		}
		if (!object.Equals(EEEMPNLDDPD, FAGMGGJEEDO.EEEMPNLDDPD))
		{
			return false;
		}
		if (!object.Equals(NNLNCDFHMCM, FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (NKPBLBNDFCH != FAGMGGJEEDO.NKPBLBNDFCH)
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
				NOAPBDNBHKD.AddEntriesFrom(ref NJLELAOLJLP, OMKNKBFIHFH);
				break;
			case 18u:
			{
				MODBAALMGHH mODBAALMGHH = new MODBAALMGHH();
				if (LLFLPKCBCOF == JCAJHNMMCDN.NrtLineUpExtra)
				{
					mODBAALMGHH.MergeFrom(ACDEFHPJFMN);
				}
				NJLELAOLJLP.ReadMessage(mODBAALMGHH);
				ACDEFHPJFMN = mODBAALMGHH;
				break;
			}
			case 26u:
			{
				AJEHEEHDAMK aJEHEEHDAMK = new AJEHEEHDAMK();
				if (LLFLPKCBCOF == JCAJHNMMCDN.HighLvPvpLineUpExtra)
				{
					aJEHEEHDAMK.MergeFrom(EEEMPNLDDPD);
				}
				NJLELAOLJLP.ReadMessage(aJEHEEHDAMK);
				EEEMPNLDDPD = aJEHEEHDAMK;
				break;
			}
			case 34u:
				if (BBNALJPIKLN == null)
				{
					NNLNCDFHMCM = new ECPAPIINCNE();
				}
				NJLELAOLJLP.ReadMessage(NNLNCDFHMCM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NOAPBDNBHKD.WriteTo(ref PIDKCNDGKEF, OMKNKBFIHFH);
		if (LLFLPKCBCOF == JCAJHNMMCDN.NrtLineUpExtra)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ACDEFHPJFMN);
		}
		if (LLFLPKCBCOF == JCAJHNMMCDN.HighLvPvpLineUpExtra)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EEEMPNLDDPD);
		}
		if (BBNALJPIKLN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NNLNCDFHMCM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEBPEOOLBLN Clone()
	{
		return new GEBPEOOLBLN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEBPEOOLBLN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEBPEOOLBLN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void FMFCHAEMEBE()
	{
		LLFLPKCBCOF = JCAJHNMMCDN.None;
		EJAAPEFDGPF = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NOAPBDNBHKD.GetHashCode();
		if (LLFLPKCBCOF == JCAJHNMMCDN.NrtLineUpExtra)
		{
			num ^= ACDEFHPJFMN.GetHashCode();
		}
		if (LLFLPKCBCOF == JCAJHNMMCDN.HighLvPvpLineUpExtra)
		{
			num ^= EEEMPNLDDPD.GetHashCode();
		}
		if (BBNALJPIKLN != null)
		{
			num ^= NNLNCDFHMCM.GetHashCode();
		}
		num ^= (int)LLFLPKCBCOF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		num += NOAPBDNBHKD.CalculateSize(OMKNKBFIHFH);
		if (LLFLPKCBCOF == JCAJHNMMCDN.NrtLineUpExtra)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACDEFHPJFMN);
		}
		if (LLFLPKCBCOF == JCAJHNMMCDN.HighLvPvpLineUpExtra)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEEMPNLDDPD);
		}
		if (BBNALJPIKLN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNLNCDFHMCM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEBPEOOLBLN(GEBPEOOLBLN FAGMGGJEEDO)
		: this()
	{
		NOAPBDNBHKD = FAGMGGJEEDO.NOAPBDNBHKD.Clone();
		BBNALJPIKLN = ((FAGMGGJEEDO.BBNALJPIKLN != null) ? FAGMGGJEEDO.BBNALJPIKLN.Clone() : null);
		switch (FAGMGGJEEDO.NKPBLBNDFCH)
		{
		case JCAJHNMMCDN.NrtLineUpExtra:
			ACDEFHPJFMN = FAGMGGJEEDO.ACDEFHPJFMN.Clone();
			break;
		case JCAJHNMMCDN.HighLvPvpLineUpExtra:
			EEEMPNLDDPD = FAGMGGJEEDO.EEEMPNLDDPD.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
