using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONNKLNIDOEF : global::LINLNMOMNGG<CABFBFIIAEI>, IMessage<ONNKLNIDOEF>, IMessage, IEquatable<ONNKLNIDOEF>, IDeepCloneable<ONNKLNIDOEF>
{
	private static readonly MessageParser<ONNKLNIDOEF> MMNJJHHIGGP = new MessageParser<ONNKLNIDOEF>(() => new ONNKLNIDOEF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CABFBFIIAEI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CABFBFIIAEI.IDHIIDONIOL);

	private readonly RepeatedField<CABFBFIIAEI> LOMMLHFDEBO = new RepeatedField<CABFBFIIAEI>();

	[DebuggerNonUserCode]
	public static MessageParser<ONNKLNIDOEF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcyclePropReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CABFBFIIAEI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONNKLNIDOEF);
	}

	[DebuggerNonUserCode]
	public ONNKLNIDOEF Clone()
	{
		return new ONNKLNIDOEF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONNKLNIDOEF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ONNKLNIDOEF(ONNKLNIDOEF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(ONNKLNIDOEF FAGMGGJEEDO)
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
	public ONNKLNIDOEF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<CABFBFIIAEI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
