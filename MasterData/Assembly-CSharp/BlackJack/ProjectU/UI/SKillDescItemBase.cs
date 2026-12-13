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

	protected void EventOnClickLinkText(string _1, string _1)
	{
		if (int.TryParse(_1, out var result) && EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(_1, result);
		}
	}

	public void UpdateSkillName(Text _1, string _1)
	{
		if (_1 != null)
		{
			_1.text = _1;
		}
	}

	public void UpdateSkillDesc(UnderscoreLinkText _1, string _1)
	{
		if (_1 != null)
		{
			_1.SetContentText(_1);
		}
	}

	public void UpdateSkillIcon(Image _1, string _1, BattleActorInfo _1 = null)
	{
		if (_1 != null)
		{
			if (_1 != null)
			{
				_1 = CommonUtility.GetEffectSkinSkillIcon(_1.BattleActor, _1);
			}
			Sprite resource = Singleton<LoaderManager>.Instance.GetResource<Sprite>(_1);
			_1.sprite = ((resource == null) ? AssetUtility.GetSprite(_1) : resource);
		}
	}
}
