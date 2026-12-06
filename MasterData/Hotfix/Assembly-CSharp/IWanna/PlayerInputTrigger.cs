using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

[Serializable]
public class PlayerInputTrigger : IWannaTriggerBase
{
	[SerializeField]
	private BBIJOFNPKHE input = BBIJOFNPKHE.LeftMove;

	[NonSerialized]
	private bool mIsExcuting;

	public override HFHNMKGMMKO Type
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void IDFLDEACODM(JOFLICKAFED JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		base.IDFLDEACODM(JDNMKPCKAOB, KAKPGKPKHFL);
		IDictionary<string, string> dictionary = NEDKNALGBBO(JDNMKPCKAOB);
		string value = string.Empty;
		if (dictionary.TryGetValue("input", out value))
		{
			input = (BBIJOFNPKHE)Convert.ToInt32(value);
		}
	}

	public override StringBuilder IHPIDBFMAAJ(JMCDNJHENIL JDNMKPCKAOB)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"input:{(int)input},");
		OBLEOBCPNCO(JDNMKPCKAOB, stringBuilder);
		JDNMKPCKAOB.LJHANMNJMPA(stringBuilder);
		Debug.LogError(stringBuilder.ToString());
		return stringBuilder;
	}

	public override void FKBEHNIDJED()
	{
		base.FKBEHNIDJED();
		LLFGBDBOFJL.IMEHFOJFKKB.MODICEEOPPK<BBIJOFNPKHE>("ON_PLAYER_INPUT", OCOMKLKBDBM);
	}

	protected override void EPAEMFLAKDN()
	{
		base.EPAEMFLAKDN();
		mIsExcuting = false;
	}

	protected override IGLBBNGNMDB HPEMFOAJBLD()
	{
		if (mEvent == null)
		{
			return IGLBBNGNMDB.Complete;
		}
		if (mStatus == IGLBBNGNMDB.Suspend && !mIsExcuting)
		{
			return IGLBBNGNMDB.Suspend;
		}
		return CEIFFJFKOJH();
	}

	public override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		mIsExcuting = false;
		LLFGBDBOFJL.IMEHFOJFKKB.BKLNOBHICGJ<BBIJOFNPKHE>("ON_PLAYER_INPUT", OCOMKLKBDBM);
	}

	private void OCOMKLKBDBM(BBIJOFNPKHE PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB == input)
		{
			mIsExcuting = true;
		}
	}
}
