using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class TriggerEventAction : IWannaTriggerActionBase
{
	public uint TriggerId;

	public override FOHNHKDCDHO Type
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("TriggerId", out value))
		{
			TriggerId = Convert.ToUInt32(value);
		}
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"TriggerId:{TriggerId},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override bool DGFCIHCNDKP()
	{
		CEGJEFDDHMG.IMEHFOJFKKB.IKGHMDCJEMH(TriggerId);
		return true;
	}

	public override void GGMBBFPLMHH()
	{
	}
}
