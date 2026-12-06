using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHKDGOFLGDE : IMessage<LHKDGOFLGDE>, IMessage, IEquatable<LHKDGOFLGDE>, IDeepCloneable<LHKDGOFLGDE>, IBufferMessage
{
	private static readonly MessageParser<LHKDGOFLGDE> MMNJJHHIGGP = new MessageParser<LHKDGOFLGDE>(() => new LHKDGOFLGDE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDELAJOIECE = 1;

	private OHBLIGOICHM BFPNPOCNICF;

	public const int PIBCHPNFLGB = 2;

	private LIKEKBKPGIK IOANEGECDGK;

	public const int CEKOOKIEEED = 3;

	private static readonly FieldCodec<IJEMNMAAECG> JJOEPJPNCOE = FieldCodec.ForMessage(26u, IJEMNMAAECG.IDHIIDONIOL);

	private readonly RepeatedField<IJEMNMAAECG> AIMGIMELPAI = new RepeatedField<IJEMNMAAECG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LHKDGOFLGDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(43);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHBLIGOICHM FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIKEKBKPGIK MINEBGHIHKO
	{
		get
		{
			return IOANEGECDGK;
		}
		set
		{
			IOANEGECDGK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<IJEMNMAAECG> DHNLPEJJABB => AIMGIMELPAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHKDGOFLGDE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFPNPOCNICF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
		}
		if (IOANEGECDGK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MINEBGHIHKO);
		}
		AIMGIMELPAI.WriteTo(ref PIDKCNDGKEF, JJOEPJPNCOE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHKDGOFLGDE(LHKDGOFLGDE FAGMGGJEEDO)
		: this()
	{
		BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
		IOANEGECDGK = ((FAGMGGJEEDO.IOANEGECDGK != null) ? FAGMGGJEEDO.IOANEGECDGK.Clone() : null);
		AIMGIMELPAI = FAGMGGJEEDO.AIMGIMELPAI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LHKDGOFLGDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
		{
			return false;
		}
		if (!object.Equals(MINEBGHIHKO, FAGMGGJEEDO.MINEBGHIHKO))
		{
			return false;
		}
		if (!AIMGIMELPAI.Equals(FAGMGGJEEDO.AIMGIMELPAI))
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
				if (BFPNPOCNICF == null)
				{
					FFAHJOPCPBL = new OHBLIGOICHM();
				}
				NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
				break;
			case 18u:
				if (IOANEGECDGK == null)
				{
					MINEBGHIHKO = new LIKEKBKPGIK();
				}
				NJLELAOLJLP.ReadMessage(MINEBGHIHKO);
				break;
			case 26u:
				AIMGIMELPAI.AddEntriesFrom(ref NJLELAOLJLP, JJOEPJPNCOE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHKDGOFLGDE Clone()
	{
		return new LHKDGOFLGDE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHKDGOFLGDE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BFPNPOCNICF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
		}
		if (IOANEGECDGK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MINEBGHIHKO);
		}
		num += AIMGIMELPAI.CalculateSize(JJOEPJPNCOE);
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
		if (BFPNPOCNICF != null)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (IOANEGECDGK != null)
		{
			num ^= MINEBGHIHKO.GetHashCode();
		}
		num ^= AIMGIMELPAI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LHKDGOFLGDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BFPNPOCNICF != null)
		{
			if (BFPNPOCNICF == null)
			{
				FFAHJOPCPBL = new OHBLIGOICHM();
			}
			FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
		}
		if (FAGMGGJEEDO.IOANEGECDGK != null)
		{
			if (IOANEGECDGK == null)
			{
				MINEBGHIHKO = new LIKEKBKPGIK();
			}
			MINEBGHIHKO.MergeFrom(FAGMGGJEEDO.MINEBGHIHKO);
		}
		AIMGIMELPAI.Add(FAGMGGJEEDO.AIMGIMELPAI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
