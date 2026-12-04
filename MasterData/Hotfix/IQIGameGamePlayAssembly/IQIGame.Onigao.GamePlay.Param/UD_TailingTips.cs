using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay.Param;

public class UD_TailingTips : UIBaseData
{
	public int viewType;

	public int cid;

	public Action startAction;

	public static UD_TailingTips Create(int viewType, int cid = 0, Action startAction = null)
	{
		UD_TailingTips uD_TailingTips = ClassPool<UD_TailingTips>.Get();
		uD_TailingTips.viewType = viewType;
		uD_TailingTips.cid = cid;
		uD_TailingTips.startAction = startAction;
		return uD_TailingTips;
	}

	public override void OnPoolReset()
	{
		viewType = 0;
		cid = 0;
		startAction = null;
	}
}
