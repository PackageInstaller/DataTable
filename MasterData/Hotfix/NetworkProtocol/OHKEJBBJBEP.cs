using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OHKEJBBJBEP : IMessage<OHKEJBBJBEP>, IMessage, IEquatable<OHKEJBBJBEP>, IDeepCloneable<OHKEJBBJBEP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class HPHEJPIMEIJ
	{
		public enum MIPLLDDKHHF
		{
			[OriginalName("North")]
			North,
			[OriginalName("NorthEast")]
			NorthEast,
			[OriginalName("East")]
			East,
			[OriginalName("SouthEast")]
			SouthEast,
			[OriginalName("South")]
			South,
			[OriginalName("SouthWest")]
			SouthWest,
			[OriginalName("West")]
			West,
			[OriginalName("NorthWest")]
			NorthWest
		}
	}

	private static readonly MessageParser<OHKEJBBJBEP> MMNJJHHIGGP = new MessageParser<OHKEJBBJBEP>(() => new OHKEJBBJBEP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NAPENFAAGBJ = 3;

	private ByteString NJIAJAFBAOO = ByteString.Empty;

	public const int PBEIPAOPPNI = 4;

	private ByteString OKGPEHFHIFE = ByteString.Empty;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OHKEJBBJBEP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString KCBPPAKNGHJ
	{
		get
		{
			return NJIAJAFBAOO;
		}
		set
		{
			NJIAJAFBAOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString OICFCEEJBCD
	{
		get
		{
			return OKGPEHFHIFE;
		}
		set
		{
			OKGPEHFHIFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KCBPPAKNGHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(KCBPPAKNGHJ);
		}
		if (OICFCEEJBCD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(OICFCEEJBCD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHKEJBBJBEP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHKEJBBJBEP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OHKEJBBJBEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KCBPPAKNGHJ.Length != 0)
			{
				KCBPPAKNGHJ = FAGMGGJEEDO.KCBPPAKNGHJ;
			}
			if (FAGMGGJEEDO.OICFCEEJBCD.Length != 0)
			{
				OICFCEEJBCD = FAGMGGJEEDO.OICFCEEJBCD;
			}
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KCBPPAKNGHJ.Length != 0)
		{
			num ^= KCBPPAKNGHJ.GetHashCode();
		}
		if (OICFCEEJBCD.Length != 0)
		{
			num ^= OICFCEEJBCD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHKEJBBJBEP Clone()
	{
		return new OHKEJBBJBEP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OHKEJBBJBEP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KCBPPAKNGHJ != FAGMGGJEEDO.KCBPPAKNGHJ)
		{
			return false;
		}
		if (OICFCEEJBCD != FAGMGGJEEDO.OICFCEEJBCD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHKEJBBJBEP(OHKEJBBJBEP FAGMGGJEEDO)
		: this()
	{
		NJIAJAFBAOO = FAGMGGJEEDO.NJIAJAFBAOO;
		OKGPEHFHIFE = FAGMGGJEEDO.OKGPEHFHIFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 26u:
				KCBPPAKNGHJ = NJLELAOLJLP.ReadBytes();
				break;
			case 34u:
				OICFCEEJBCD = NJLELAOLJLP.ReadBytes();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KCBPPAKNGHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteBytes(KCBPPAKNGHJ);
		}
		if (OICFCEEJBCD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteBytes(OICFCEEJBCD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
