using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CGOIDBGHHEK : IMessage<CGOIDBGHHEK>, IMessage, IEquatable<CGOIDBGHHEK>, IDeepCloneable<CGOIDBGHHEK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CGOIDBGHHEK> MMNJJHHIGGP = new MessageParser<CGOIDBGHHEK>(() => new CGOIDBGHHEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GNHDJFKFFBF = 2;

	private static readonly FieldCodec<DNDFEJLBELI.FCHPLCNBJOF.GICBECNGAAC> LCKNPBLHAFP = FieldCodec.ForMessage(18u, DNDFEJLBELI.FCHPLCNBJOF.GICBECNGAAC.IDHIIDONIOL);

	private readonly RepeatedField<DNDFEJLBELI.FCHPLCNBJOF.GICBECNGAAC> OGPECADBACO = new RepeatedField<DNDFEJLBELI.FCHPLCNBJOF.GICBECNGAAC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CGOIDBGHHEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DNDFEJLBELI.FCHPLCNBJOF.GICBECNGAAC> NJBFHPBJMMG => OGPECADBACO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12101u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CGOIDBGHHEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OGPECADBACO.Equals(FAGMGGJEEDO.OGPECADBACO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGOIDBGHHEK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += OGPECADBACO.CalculateSize(LCKNPBLHAFP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGOIDBGHHEK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGOIDBGHHEK Clone()
	{
		return new CGOIDBGHHEK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OGPECADBACO.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CGOIDBGHHEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OGPECADBACO.Add(FAGMGGJEEDO.OGPECADBACO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGOIDBGHHEK(CGOIDBGHHEK FAGMGGJEEDO)
		: this()
	{
		OGPECADBACO = FAGMGGJEEDO.OGPECADBACO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 18)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				OGPECADBACO.AddEntriesFrom(ref NJLELAOLJLP, LCKNPBLHAFP);
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OGPECADBACO.WriteTo(ref PIDKCNDGKEF, LCKNPBLHAFP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
