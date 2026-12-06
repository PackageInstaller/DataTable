using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class TimerTickTrigger : IWannaTriggerBase
{
	[SerializeField]
	private float timer;

	private float curTimer;

	public override HFHNMKGMMKO Type
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	protected override void EPAEMFLAKDN()
	{
		curTimer = 0f;
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"timer:{timer},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	protected override IGLBBNGNMDB HPEMFOAJBLD()
	{
		if (mEvent == null)
		{
			return IGLBBNGNMDB.Complete;
		}
		curTimer += Time.deltaTime;
		if (curTimer < timer)
		{
			return IGLBBNGNMDB.Running;
		}
		return CEIFFJFKOJH();
	}

	public override void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		IDictionary<string, string> dictionary = NEDKNALGBBO(JDNMKPCKAOB);
		string value = string.Empty;
		if (dictionary.TryGetValue("timer", out value))
		{
			timer = Convert.ToSingle(value);
		}
	}
}
