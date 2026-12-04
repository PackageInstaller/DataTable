using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UD_MoneyPanelInfo : UIBaseData
{
	public int cid { get; set; }

	public RectTransform targetAlignedTransform { get; set; }

	public UD_MoneyPanelInfo Sync(int cid, RectTransform transform)
	{
		this.cid = cid;
		targetAlignedTransform = transform;
		return this;
	}

	public void Clear()
	{
		cid = 0;
		targetAlignedTransform = null;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_MoneyPanelInfo NewFromPool()
	{
		return ClassPool<UD_MoneyPanelInfo>.Get();
	}
}
