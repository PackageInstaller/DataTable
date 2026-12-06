using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJOJFOLNNEF : global::LINLNMOMNGG<AHBNJLPOPOA>, IMessage<BJOJFOLNNEF>, IMessage, IEquatable<BJOJFOLNNEF>, IDeepCloneable<BJOJFOLNNEF>
{
	private static readonly MessageParser<BJOJFOLNNEF> MMNJJHHIGGP = new MessageParser<BJOJFOLNNEF>(() => new BJOJFOLNNEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AHBNJLPOPOA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AHBNJLPOPOA.IDHIIDONIOL);

	private readonly RepeatedField<AHBNJLPOPOA> LOMMLHFDEBO = new RepeatedField<AHBNJLPOPOA>();

	[DebuggerNonUserCode]
	public static MessageParser<BJOJFOLNNEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveAvgReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AHBNJLPOPOA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AHBNJLPOPOA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BJOJFOLNNEF Clone()
	{
		return new BJOJFOLNNEF(this);
	}

	[DebuggerNonUserCode]
	public BJOJFOLNNEF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJOJFOLNNEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJOJFOLNNEF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BJOJFOLNNEF(BJOJFOLNNEF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BJOJFOLNNEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
