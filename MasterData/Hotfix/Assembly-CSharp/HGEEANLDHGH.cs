using System;
using System.Collections.Generic;
using System.Text;
using IWanna;
using UnityEngine;

public class HGEEANLDHGH : IWannaTriggerBase
{
	[SerializeField]
	public uint TriggerId;

	[NonSerialized]
	private bool JECEEFPCJJP;

	public override HFHNMKGMMKO NLCEOGLCJCH => HFHNMKGMMKO.TriggerEventTrigger;

	public override void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		IDictionary<string, string> dictionary = NEDKNALGBBO(JDNMKPCKAOB);
		string value = string.Empty;
		if (dictionary.TryGetValue("TriggerId", out value))
		{
			TriggerId = Convert.ToUInt32(value);
		}
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		JECEEFPCJJP = false;
		CEGJEFDDHMG.IMEHFOJFKKB.LCFMEIBNKCB(TriggerId, DGGKHAFLNLB);
	}

	protected override IGLBBNGNMDB HPEMFOAJBLD()
	{
		if (mStatus == IGLBBNGNMDB.Suspend && !JECEEFPCJJP)
		{
			return IGLBBNGNMDB.Suspend;
		}
		return CEIFFJFKOJH();
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		stringBuilder.Append($"TriggerId:{TriggerId},");
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override void FKBEHNIDJED()
	{
		base.FKBEHNIDJED();
		CEGJEFDDHMG.IMEHFOJFKKB.OCCGLOIMNGF(TriggerId, DGGKHAFLNLB);
	}

	protected override void EPAEMFLAKDN()
	{
		base.EPAEMFLAKDN();
		JECEEFPCJJP = false;
	}

	private void DGGKHAFLNLB()
	{
		JECEEFPCJJP = true;
	}
}
