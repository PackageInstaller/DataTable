using System;
using Google.Protobuf;
using LogEngine;

public class BFCJMANMJJF
{
	public static BFCJMANMJJF IJBBEDPNIMC = new BFCJMANMJJF
	{
		FKIIPJDABHC = OOBABDMOAKP.Failed
	};

	public OOBABDMOAKP FKIIPJDABHC;

	public IMessage FDGEILFLDCM;

	public uint PAPJDGEPNMB;

	public (T, OOBABDMOAKP) KOBMOFCIPGB<T>() where T : IMessage
	{
		T val = default;
		try
		{
			val = (T)FDGEILFLDCM;
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(string.Format("[RPC诊断] 结果强转失败 期望={0} 实收={1} code={2} ex={3}", typeof(T).Name, FDGEILFLDCM?.GetType().Name ?? "null", FKIIPJDABHC, ex.Message));
		}
		if (val == null)
		{
			LoggerHelper.Error(string.Format("[RPC诊断] 结果为空 期望={0} 实收={1} code={2}", typeof(T).Name, (FDGEILFLDCM == null) ? "null" : FDGEILFLDCM.GetType().Name, FKIIPJDABHC));
		}
		return (val, FKIIPJDABHC);
	}

	public BFCJMANMJJF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
