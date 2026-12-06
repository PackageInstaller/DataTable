using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GNFMFBEDFAF : IMessage<GNFMFBEDFAF>, IMessage, IEquatable<GNFMFBEDFAF>, IDeepCloneable<GNFMFBEDFAF>, IBufferMessage
{
	private static readonly MessageParser<GNFMFBEDFAF> MMNJJHHIGGP = new MessageParser<GNFMFBEDFAF>(() => new GNFMFBEDFAF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GIMCMGBDADO = 1;

	private CJHEBIFPAIF NAJGFJAGDGJ;

	public const int CGFJNLJOGLE = 2;

	private static readonly FieldCodec<int> BPOPLPCNJIM = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> AFHEJLGIDKB = new RepeatedField<int>();

	public const int JNLMBFCNNLI = 3;

	private static readonly FieldCodec<int> POJABBLMHBF = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> IEJINBIPDOP = new RepeatedField<int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GNFMFBEDFAF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(23);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CJHEBIFPAIF BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ABJMHMEFHOE => AFHEJLGIDKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> FLPJGEBEKOJ => IEJINBIPDOP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GNFMFBEDFAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BEILDEGLDFI, FAGMGGJEEDO.BEILDEGLDFI))
		{
			return false;
		}
		if (!AFHEJLGIDKB.Equals(FAGMGGJEEDO.AFHEJLGIDKB))
		{
			return false;
		}
		if (!IEJINBIPDOP.Equals(FAGMGGJEEDO.IEJINBIPDOP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NAJGFJAGDGJ != null)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		num ^= AFHEJLGIDKB.GetHashCode();
		num ^= IEJINBIPDOP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GNFMFBEDFAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NAJGFJAGDGJ != null)
		{
			if (NAJGFJAGDGJ == null)
			{
				BEILDEGLDFI = new CJHEBIFPAIF();
			}
			BEILDEGLDFI.MergeFrom(FAGMGGJEEDO.BEILDEGLDFI);
		}
		AFHEJLGIDKB.Add(FAGMGGJEEDO.AFHEJLGIDKB);
		IEJINBIPDOP.Add(FAGMGGJEEDO.IEJINBIPDOP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNFMFBEDFAF Clone()
	{
		return new GNFMFBEDFAF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NAJGFJAGDGJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BEILDEGLDFI);
		}
		AFHEJLGIDKB.WriteTo(ref PIDKCNDGKEF, BPOPLPCNJIM);
		IEJINBIPDOP.WriteTo(ref PIDKCNDGKEF, POJABBLMHBF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNFMFBEDFAF()
	{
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
				if (NAJGFJAGDGJ == null)
				{
					BEILDEGLDFI = new CJHEBIFPAIF();
				}
				NJLELAOLJLP.ReadMessage(BEILDEGLDFI);
				break;
			case 16u:
			case 18u:
				AFHEJLGIDKB.AddEntriesFrom(ref NJLELAOLJLP, BPOPLPCNJIM);
				break;
			case 24u:
			case 26u:
				IEJINBIPDOP.AddEntriesFrom(ref NJLELAOLJLP, POJABBLMHBF);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NAJGFJAGDGJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEILDEGLDFI);
		}
		num += AFHEJLGIDKB.CalculateSize(BPOPLPCNJIM);
		num += IEJINBIPDOP.CalculateSize(POJABBLMHBF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNFMFBEDFAF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNFMFBEDFAF(GNFMFBEDFAF FAGMGGJEEDO)
		: this()
	{
		NAJGFJAGDGJ = ((FAGMGGJEEDO.NAJGFJAGDGJ != null) ? FAGMGGJEEDO.NAJGFJAGDGJ.Clone() : null);
		AFHEJLGIDKB = FAGMGGJEEDO.AFHEJLGIDKB.Clone();
		IEJINBIPDOP = FAGMGGJEEDO.IEJINBIPDOP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
