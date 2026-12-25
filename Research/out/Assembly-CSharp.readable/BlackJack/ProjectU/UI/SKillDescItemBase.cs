using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SKillDescItemBase : UIControllerBase
{
	private List<SkillFormatInfo> m_formatDesc;

	public event Action<string, int> EventOnLinkTextClick;

	protected void EventOnClickLinkText(string p1, string p2)
	{
		if (int.TryParse(p2, out var result) && EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(p1, result);
		}
	}

	public void UpdateSkillName(Text p1, string p2)
	{
		if (p1 != null)
		{
			p1.text = p2;
		}
	}

	public void UpdateSkillDesc(UnderscoreLinkText p1, string p2)
	{
		if (p1 != null)
		{
			p1.SetContentText(p2);
		}
	}

	public void UpdateSkillIcon(Image p1, string p2, BattleActorInfo p3 = null)
	{
		if (p1 != null)
		{
			if (p3 != null)
			{
				p2 = CommonUtility.GetEffectSkinSkillIcon(p3.BattleActor, p2);
			}
			Sprite resource = Singleton<LoaderManager>.Instance.GetResource<Sprite>(p2);
			p1.sprite = ((resource == null) ? AssetUtility.GetSprite(p2) : resource);
		}
	}
}
