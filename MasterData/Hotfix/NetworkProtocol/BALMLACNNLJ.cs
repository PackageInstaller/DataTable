using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BALMLACNNLJ : IMessage<BALMLACNNLJ>, IMessage, IEquatable<BALMLACNNLJ>, IDeepCloneable<BALMLACNNLJ>, IBufferMessage
{
	private static readonly MessageParser<BALMLACNNLJ> MMNJJHHIGGP = new MessageParser<BALMLACNNLJ>(() => new BALMLACNNLJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DBJHPKGBPAL = 1;

	private ulong DLJKOKDPLNJ;

	public const int OELOJMBEAOP = 2;

	private PKGAMGGALAG.JANPAGKLBHA.KEJIOLGOBGO OAEALIJCKOI;

	public const int IAKOEGDLMHP = 3;

	private static readonly FieldCodec<ulong> DJGNNJDFMDI = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> CEDMCLBOINE = new RepeatedField<ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BALMLACNNLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChannelMessageReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong NGFGGPDAOIH
	{
		get
		{
			return DLJKOKDPLNJ;
		}
		set
		{
			DLJKOKDPLNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKGAMGGALAG.JANPAGKLBHA.KEJIOLGOBGO KHFNKFFHFAL
	{
		get
		{
			return OAEALIJCKOI;
		}
		set
		{
			OAEALIJCKOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> IFFBGMOJJLA => CEDMCLBOINE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BALMLACNNLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NGFGGPDAOIH != FAGMGGJEEDO.NGFGGPDAOIH)
		{
			return false;
		}
		if (!object.Equals(KHFNKFFHFAL, FAGMGGJEEDO.KHFNKFFHFAL))
		{
			return false;
		}
		if (!CEDMCLBOINE.Equals(FAGMGGJEEDO.CEDMCLBOINE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NGFGGPDAOIH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(NGFGGPDAOIH);
		}
		if (OAEALIJCKOI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KHFNKFFHFAL);
		}
		CEDMCLBOINE.WriteTo(ref PIDKCNDGKEF, DJGNNJDFMDI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BALMLACNNLJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NGFGGPDAOIH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NGFGGPDAOIH);
		}
		if (OAEALIJCKOI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHFNKFFHFAL);
		}
		num += CEDMCLBOINE.CalculateSize(DJGNNJDFMDI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BALMLACNNLJ Clone()
	{
		return new BALMLACNNLJ(this);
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
				NGFGGPDAOIH = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				if (OAEALIJCKOI == null)
				{
					KHFNKFFHFAL = new PKGAMGGALAG.JANPAGKLBHA.KEJIOLGOBGO();
				}
				NJLELAOLJLP.ReadMessage(KHFNKFFHFAL);
				break;
			case 24u:
			case 26u:
				CEDMCLBOINE.AddEntriesFrom(ref NJLELAOLJLP, DJGNNJDFMDI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NGFGGPDAOIH != 0L)
		{
			num ^= NGFGGPDAOIH.GetHashCode();
		}
		if (OAEALIJCKOI != null)
		{
			num ^= KHFNKFFHFAL.GetHashCode();
		}
		num ^= CEDMCLBOINE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BALMLACNNLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NGFGGPDAOIH != 0L)
		{
			NGFGGPDAOIH = FAGMGGJEEDO.NGFGGPDAOIH;
		}
		if (FAGMGGJEEDO.OAEALIJCKOI != null)
		{
			if (OAEALIJCKOI == null)
			{
				KHFNKFFHFAL = new PKGAMGGALAG.JANPAGKLBHA.KEJIOLGOBGO();
			}
			KHFNKFFHFAL.MergeFrom(FAGMGGJEEDO.KHFNKFFHFAL);
		}
		CEDMCLBOINE.Add(FAGMGGJEEDO.CEDMCLBOINE);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BALMLACNNLJ(BALMLACNNLJ FAGMGGJEEDO)
		: this()
	{
		DLJKOKDPLNJ = FAGMGGJEEDO.DLJKOKDPLNJ;
		OAEALIJCKOI = ((FAGMGGJEEDO.OAEALIJCKOI != null) ? FAGMGGJEEDO.OAEALIJCKOI.Clone() : null);
		CEDMCLBOINE = FAGMGGJEEDO.CEDMCLBOINE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BALMLACNNLJ);
	}
}
