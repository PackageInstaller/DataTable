using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EDBNJANLCMB : IMessage<EDBNJANLCMB>, IMessage, IEquatable<EDBNJANLCMB>, IDeepCloneable<EDBNJANLCMB>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JINIIMNNLCO
	{
		public enum ELAPLPDGHIH
		{
			[OriginalName("NotPass")]
			NotPass,
			[OriginalName("Finished")]
			Finished,
			[OriginalName("NewPass")]
			NewPass
		}
	}

	private static readonly MessageParser<EDBNJANLCMB> MMNJJHHIGGP = new MessageParser<EDBNJANLCMB>(() => new EDBNJANLCMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGKFBHKANLA = 1;

	private static readonly MapField<uint, uint>.Codec KEBGIDGAJKF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> ANIGEPFCIAD = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EDBNJANLCMB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CBLHHMLLKCE => ANIGEPFCIAD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EDBNJANLCMB Clone()
	{
		return new EDBNJANLCMB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CBLHHMLLKCE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDBNJANLCMB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ANIGEPFCIAD.WriteTo(ref PIDKCNDGKEF, KEBGIDGAJKF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EDBNJANLCMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ANIGEPFCIAD.Add(FAGMGGJEEDO.ANIGEPFCIAD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDBNJANLCMB(EDBNJANLCMB FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				ANIGEPFCIAD.AddEntriesFrom(ref NJLELAOLJLP, KEBGIDGAJKF);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ANIGEPFCIAD.CalculateSize(KEBGIDGAJKF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EDBNJANLCMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CBLHHMLLKCE.Equals(FAGMGGJEEDO.CBLHHMLLKCE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDBNJANLCMB);
	}
}
