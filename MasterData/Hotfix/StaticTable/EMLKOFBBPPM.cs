using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMLKOFBBPPM : global::LINLNMOMNGG<HDNJLPJHINA>, IMessage<EMLKOFBBPPM>, IMessage, IEquatable<EMLKOFBBPPM>, IDeepCloneable<EMLKOFBBPPM>
{
	private static readonly MessageParser<EMLKOFBBPPM> MMNJJHHIGGP = new MessageParser<EMLKOFBBPPM>(() => new EMLKOFBBPPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HDNJLPJHINA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HDNJLPJHINA.IDHIIDONIOL);

	private readonly RepeatedField<HDNJLPJHINA> LOMMLHFDEBO = new RepeatedField<HDNJLPJHINA>();

	[DebuggerNonUserCode]
	public static MessageParser<EMLKOFBBPPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreSidetagNewLabelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HDNJLPJHINA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EMLKOFBBPPM(EMLKOFBBPPM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<HDNJLPJHINA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(EMLKOFBBPPM FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EMLKOFBBPPM Clone()
	{
		return new EMLKOFBBPPM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMLKOFBBPPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EMLKOFBBPPM()
	{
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMLKOFBBPPM);
	}
}
