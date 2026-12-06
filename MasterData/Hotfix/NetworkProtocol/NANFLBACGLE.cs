using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NANFLBACGLE : IMessage<NANFLBACGLE>, IMessage, IEquatable<NANFLBACGLE>, IDeepCloneable<NANFLBACGLE>, IBufferMessage
{
	private static readonly MessageParser<NANFLBACGLE> MMNJJHHIGGP = new MessageParser<NANFLBACGLE>(() => new NANFLBACGLE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DGFDCLGIKLC = 1;

	private GNJHPKDHNBK FAEKCGMAMMM;

	public const int GEPDFIIGFEL = 2;

	private LGJNBJLJAJH KLAHHHLJHNM;

	public const int DNNCGGCMHNO = 4;

	private bool DOAEONDPPPE;

	public const int ACMJDAFOPJF = 6;

	private static readonly FieldCodec<uint> ENIKGGGLCJN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JDGBOJPGDJN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NANFLBACGLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GNJHPKDHNBK NDOHFEGLJOC
	{
		get
		{
			return FAEKCGMAMMM;
		}
		set
		{
			FAEKCGMAMMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LGJNBJLJAJH KKNFJLHGALG
	{
		get
		{
			return KLAHHHLJHNM;
		}
		set
		{
			KLAHHHLJHNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IOPBHEECAFM
	{
		get
		{
			return DOAEONDPPPE;
		}
		set
		{
			DOAEONDPPPE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BNJCDIBACNG => JDGBOJPGDJN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FAEKCGMAMMM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDOHFEGLJOC);
		}
		if (KLAHHHLJHNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKNFJLHGALG);
		}
		if (IOPBHEECAFM)
		{
			num += 2;
		}
		num += JDGBOJPGDJN.CalculateSize(ENIKGGGLCJN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NANFLBACGLE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FAEKCGMAMMM != null)
		{
			num ^= NDOHFEGLJOC.GetHashCode();
		}
		if (KLAHHHLJHNM != null)
		{
			num ^= KKNFJLHGALG.GetHashCode();
		}
		if (IOPBHEECAFM)
		{
			num ^= IOPBHEECAFM.GetHashCode();
		}
		num ^= JDGBOJPGDJN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NANFLBACGLE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NANFLBACGLE(NANFLBACGLE FAGMGGJEEDO)
		: this()
	{
		FAEKCGMAMMM = ((FAGMGGJEEDO.FAEKCGMAMMM != null) ? FAGMGGJEEDO.FAEKCGMAMMM.Clone() : null);
		KLAHHHLJHNM = ((FAGMGGJEEDO.KLAHHHLJHNM != null) ? FAGMGGJEEDO.KLAHHHLJHNM.Clone() : null);
		DOAEONDPPPE = FAGMGGJEEDO.DOAEONDPPPE;
		JDGBOJPGDJN = FAGMGGJEEDO.JDGBOJPGDJN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NANFLBACGLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FAEKCGMAMMM != null)
		{
			if (FAEKCGMAMMM == null)
			{
				NDOHFEGLJOC = new GNJHPKDHNBK();
			}
			NDOHFEGLJOC.MergeFrom(FAGMGGJEEDO.NDOHFEGLJOC);
		}
		if (FAGMGGJEEDO.KLAHHHLJHNM != null)
		{
			if (KLAHHHLJHNM == null)
			{
				KKNFJLHGALG = new LGJNBJLJAJH();
			}
			KKNFJLHGALG.MergeFrom(FAGMGGJEEDO.KKNFJLHGALG);
		}
		if (FAGMGGJEEDO.IOPBHEECAFM)
		{
			IOPBHEECAFM = FAGMGGJEEDO.IOPBHEECAFM;
		}
		JDGBOJPGDJN.Add(FAGMGGJEEDO.JDGBOJPGDJN);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NANFLBACGLE Clone()
	{
		return new NANFLBACGLE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NANFLBACGLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NDOHFEGLJOC, FAGMGGJEEDO.NDOHFEGLJOC))
		{
			return false;
		}
		if (!object.Equals(KKNFJLHGALG, FAGMGGJEEDO.KKNFJLHGALG))
		{
			return false;
		}
		if (IOPBHEECAFM != FAGMGGJEEDO.IOPBHEECAFM)
		{
			return false;
		}
		if (!JDGBOJPGDJN.Equals(FAGMGGJEEDO.JDGBOJPGDJN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FAEKCGMAMMM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NDOHFEGLJOC);
		}
		if (KLAHHHLJHNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(KKNFJLHGALG);
		}
		if (IOPBHEECAFM)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(IOPBHEECAFM);
		}
		JDGBOJPGDJN.WriteTo(ref PIDKCNDGKEF, ENIKGGGLCJN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				if (FAEKCGMAMMM == null)
				{
					NDOHFEGLJOC = new GNJHPKDHNBK();
				}
				NJLELAOLJLP.ReadMessage(NDOHFEGLJOC);
				break;
			case 18u:
				if (KLAHHHLJHNM == null)
				{
					KKNFJLHGALG = new LGJNBJLJAJH();
				}
				NJLELAOLJLP.ReadMessage(KKNFJLHGALG);
				break;
			case 32u:
				IOPBHEECAFM = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
			case 50u:
				JDGBOJPGDJN.AddEntriesFrom(ref NJLELAOLJLP, ENIKGGGLCJN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
