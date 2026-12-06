using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DNAEADGJCNL : IMessage<DNAEADGJCNL>, IMessage, IEquatable<DNAEADGJCNL>, IDeepCloneable<DNAEADGJCNL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DNAEADGJCNL> MMNJJHHIGGP = new MessageParser<DNAEADGJCNL>(() => new DNAEADGJCNL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PFCLPAGHADN = 1;

	private static readonly FieldCodec<CAEGLBFAMDG> IJLGBDEOODH = FieldCodec.ForMessage(10u, CAEGLBFAMDG.IDHIIDONIOL);

	private readonly RepeatedField<CAEGLBFAMDG> CDMAHKGMPEO = new RepeatedField<CAEGLBFAMDG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DNAEADGJCNL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CAEGLBFAMDG> GMIPJNKIHKE => CDMAHKGMPEO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNAEADGJCNL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNAEADGJCNL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DNAEADGJCNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CDMAHKGMPEO.Add(FAGMGGJEEDO.CDMAHKGMPEO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNAEADGJCNL Clone()
	{
		return new DNAEADGJCNL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNAEADGJCNL(DNAEADGJCNL FAGMGGJEEDO)
		: this()
	{
		CDMAHKGMPEO = FAGMGGJEEDO.CDMAHKGMPEO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CDMAHKGMPEO.CalculateSize(IJLGBDEOODH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CDMAHKGMPEO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DNAEADGJCNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CDMAHKGMPEO.Equals(FAGMGGJEEDO.CDMAHKGMPEO))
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
				CDMAHKGMPEO.AddEntriesFrom(ref NJLELAOLJLP, IJLGBDEOODH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CDMAHKGMPEO.WriteTo(ref PIDKCNDGKEF, IJLGBDEOODH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10629u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
