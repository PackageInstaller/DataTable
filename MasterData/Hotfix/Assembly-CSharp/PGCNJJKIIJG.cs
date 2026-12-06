using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class PGCNJJKIIJG : IWannaTriggerActionBase
{
	public string HPNPBPMDPOL;

	public override FOHNHKDCDHO NLCEOGLCJCH
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("LogStr", out value))
		{
			HPNPBPMDPOL = value;
		}
	}

	public override void GGMBBFPLMHH()
	{
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LogStr:" + HPNPBPMDPOL + ",");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override bool DGFCIHCNDKP()
	{
		Debug.LogError("[IWannaLogAction]: " + HPNPBPMDPOL);
		return true;
	}
}
