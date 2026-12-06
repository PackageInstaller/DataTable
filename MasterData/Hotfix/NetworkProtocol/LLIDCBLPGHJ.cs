using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LLIDCBLPGHJ : IMessage<LLIDCBLPGHJ>, IMessage, IEquatable<LLIDCBLPGHJ>, IDeepCloneable<LLIDCBLPGHJ>, IBufferMessage
{
	private static readonly MessageParser<LLIDCBLPGHJ> MMNJJHHIGGP = new MessageParser<LLIDCBLPGHJ>(() => new LLIDCBLPGHJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KLJMNFICAFC = 1;

	private static readonly MapField<uint, DPDENFIDFMB>.Codec JJPNDJHEFPN = new MapField<uint, DPDENFIDFMB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DPDENFIDFMB.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DPDENFIDFMB> IHPPKGLJOAA = new MapField<uint, DPDENFIDFMB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LLIDCBLPGHJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, DPDENFIDFMB> FELOLLKHBDD => IHPPKGLJOAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LLIDCBLPGHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IHPPKGLJOAA.Add(FAGMGGJEEDO.IHPPKGLJOAA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LLIDCBLPGHJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FELOLLKHBDD.Equals(FAGMGGJEEDO.FELOLLKHBDD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LLIDCBLPGHJ Clone()
	{
		return new LLIDCBLPGHJ(this);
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
				IHPPKGLJOAA.AddEntriesFrom(ref NJLELAOLJLP, JJPNDJHEFPN);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FELOLLKHBDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LLIDCBLPGHJ(LLIDCBLPGHJ FAGMGGJEEDO)
		: this()
	{
		IHPPKGLJOAA = FAGMGGJEEDO.IHPPKGLJOAA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLIDCBLPGHJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LLIDCBLPGHJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IHPPKGLJOAA.CalculateSize(JJPNDJHEFPN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IHPPKGLJOAA.WriteTo(ref PIDKCNDGKEF, JJPNDJHEFPN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
}
