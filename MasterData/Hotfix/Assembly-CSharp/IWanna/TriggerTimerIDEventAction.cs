using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class TriggerTimerIDEventAction : IWannaTriggerActionBase
{
	public uint TimerId;

	public override FOHNHKDCDHO Type
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void GGMBBFPLMHH()
	{
	}

	public override bool DGFCIHCNDKP()
	{
		CEGJEFDDHMG.IMEHFOJFKKB.NNHDFHAEKPG(TimerId);
		return true;
	}

	protected override void BBPHGANHJIP(IEOCGBMOEHB JDNMKPCKAOB, IDictionary<string, string> DMLAAAJAFLL)
	{
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("TimerId", out value))
		{
			TimerId = Convert.ToUInt32(value);
		}
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"TimerId:{TimerId},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}
}
