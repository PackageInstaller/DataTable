using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MJPDIIHNOKK : IMessage<MJPDIIHNOKK>, IMessage, IEquatable<MJPDIIHNOKK>, IDeepCloneable<MJPDIIHNOKK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MJPDIIHNOKK> MMNJJHHIGGP = new MessageParser<MJPDIIHNOKK>(() => new MJPDIIHNOKK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PPILMCNJAIA = 1;

	private static readonly FieldCodec<DLPPKGMLIID> KBPOHMFLLIH = FieldCodec.ForMessage(10u, DLPPKGMLIID.IDHIIDONIOL);

	private readonly RepeatedField<DLPPKGMLIID> JFGDOPAGDHB = new RepeatedField<DLPPKGMLIID>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MJPDIIHNOKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(87);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DLPPKGMLIID> KHPLPJKICCD => JFGDOPAGDHB;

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
				JFGDOPAGDHB.AddEntriesFrom(ref NJLELAOLJLP, KBPOHMFLLIH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MJPDIIHNOKK()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 11163u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JFGDOPAGDHB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJPDIIHNOKK Clone()
	{
		return new MJPDIIHNOKK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JFGDOPAGDHB.CalculateSize(KBPOHMFLLIH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MJPDIIHNOKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JFGDOPAGDHB.Equals(FAGMGGJEEDO.JFGDOPAGDHB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJPDIIHNOKK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JFGDOPAGDHB.WriteTo(ref PIDKCNDGKEF, KBPOHMFLLIH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MJPDIIHNOKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JFGDOPAGDHB.Add(FAGMGGJEEDO.JFGDOPAGDHB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MJPDIIHNOKK(MJPDIIHNOKK FAGMGGJEEDO)
		: this()
	{
		JFGDOPAGDHB = FAGMGGJEEDO.JFGDOPAGDHB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
