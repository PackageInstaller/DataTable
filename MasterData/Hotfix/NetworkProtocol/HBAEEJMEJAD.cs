using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBAEEJMEJAD : IMessage<HBAEEJMEJAD>, IMessage, IEquatable<HBAEEJMEJAD>, IDeepCloneable<HBAEEJMEJAD>, IBufferMessage
{
	private static readonly MessageParser<HBAEEJMEJAD> MMNJJHHIGGP = new MessageParser<HBAEEJMEJAD>(() => new HBAEEJMEJAD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FOAFDMHANAP = 1;

	private static readonly MapField<int, JBJAOLALBLO>.Codec EPGGPIGIBGC = new MapField<int, JBJAOLALBLO>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, JBJAOLALBLO.IDHIIDONIOL), 10u);

	private readonly MapField<int, JBJAOLALBLO> CJLJHPKHELD = new MapField<int, JBJAOLALBLO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HBAEEJMEJAD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, JBJAOLALBLO> OODKBGFDMIL => CJLJHPKHELD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBAEEJMEJAD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CJLJHPKHELD.WriteTo(ref PIDKCNDGKEF, EPGGPIGIBGC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBAEEJMEJAD Clone()
	{
		return new HBAEEJMEJAD(this);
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
				CJLJHPKHELD.AddEntriesFrom(ref NJLELAOLJLP, EPGGPIGIBGC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CJLJHPKHELD.CalculateSize(EPGGPIGIBGC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HBAEEJMEJAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OODKBGFDMIL.Equals(FAGMGGJEEDO.OODKBGFDMIL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBAEEJMEJAD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HBAEEJMEJAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CJLJHPKHELD.Add(FAGMGGJEEDO.CJLJHPKHELD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OODKBGFDMIL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBAEEJMEJAD(HBAEEJMEJAD FAGMGGJEEDO)
		: this()
	{
		CJLJHPKHELD = FAGMGGJEEDO.CJLJHPKHELD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
