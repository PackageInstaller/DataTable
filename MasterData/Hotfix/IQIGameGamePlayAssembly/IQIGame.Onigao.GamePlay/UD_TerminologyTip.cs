using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UD_TerminologyTip : UIBaseData
{
	public int cfgTerminologyID;

	public Vector2 screenPosition = Vector2.zero;

	public static UD_TerminologyTip Create(int cfgID, Vector2 screenPosition)
	{
		UD_TerminologyTip uD_TerminologyTip = ClassPool<UD_TerminologyTip>.Get();
		uD_TerminologyTip.cfgTerminologyID = cfgID;
		uD_TerminologyTip.screenPosition = screenPosition;
		return uD_TerminologyTip;
	}

	public override void OnPoolReset()
	{
		cfgTerminologyID = 0;
		screenPosition = Vector2.zero;
	}
}
