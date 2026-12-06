using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NMFBEEKMLHC : IMessage<NMFBEEKMLHC>, IMessage, IEquatable<NMFBEEKMLHC>, IDeepCloneable<NMFBEEKMLHC>, IBufferMessage
{
	private static readonly MessageParser<NMFBEEKMLHC> MMNJJHHIGGP = new MessageParser<NMFBEEKMLHC>(() => new NMFBEEKMLHC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HIIKFCODIDI = 1;

	private static readonly MapField<uint, JGEJDADBKBG>.Codec HFKBPNGLMEG = new MapField<uint, JGEJDADBKBG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGEJDADBKBG.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JGEJDADBKBG> AOFNEBPJKMM = new MapField<uint, JGEJDADBKBG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NMFBEEKMLHC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, JGEJDADBKBG> GEPANONDPMF => AOFNEBPJKMM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMFBEEKMLHC(NMFBEEKMLHC FAGMGGJEEDO)
		: this()
	{
		AOFNEBPJKMM = FAGMGGJEEDO.AOFNEBPJKMM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMFBEEKMLHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GEPANONDPMF.Equals(FAGMGGJEEDO.GEPANONDPMF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMFBEEKMLHC Clone()
	{
		return new NMFBEEKMLHC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				AOFNEBPJKMM.AddEntriesFrom(ref NJLELAOLJLP, HFKBPNGLMEG);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMFBEEKMLHC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NMFBEEKMLHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AOFNEBPJKMM.Add(FAGMGGJEEDO.AOFNEBPJKMM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMFBEEKMLHC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AOFNEBPJKMM.CalculateSize(HFKBPNGLMEG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AOFNEBPJKMM.WriteTo(ref PIDKCNDGKEF, HFKBPNGLMEG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GEPANONDPMF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
