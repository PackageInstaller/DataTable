using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEMGBIAJHBB : global::LINLNMOMNGG<IEJJCOCMEEI>, IMessage<BEMGBIAJHBB>, IMessage, IEquatable<BEMGBIAJHBB>, IDeepCloneable<BEMGBIAJHBB>
{
	private static readonly MessageParser<BEMGBIAJHBB> MMNJJHHIGGP = new MessageParser<BEMGBIAJHBB>(() => new BEMGBIAJHBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IEJJCOCMEEI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IEJJCOCMEEI.IDHIIDONIOL);

	private readonly RepeatedField<IEJJCOCMEEI> LOMMLHFDEBO = new RepeatedField<IEJJCOCMEEI>();

	[DebuggerNonUserCode]
	public static MessageParser<BEMGBIAJHBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGmReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IEJJCOCMEEI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IEJJCOCMEEI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEMGBIAJHBB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BEMGBIAJHBB FAGMGGJEEDO)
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
	public BEMGBIAJHBB()
	{
	}

	[DebuggerNonUserCode]
	public BEMGBIAJHBB Clone()
	{
		return new BEMGBIAJHBB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEMGBIAJHBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BEMGBIAJHBB(BEMGBIAJHBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
