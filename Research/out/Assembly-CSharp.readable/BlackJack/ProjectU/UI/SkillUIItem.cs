using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillUIItem : UIControllerBase
{
	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_passiveTag;

	public void UpdateInfo(string p1, SkillTypeEnum p2, IStaticActor p3 = null, BattleActorInfo p4 = null)
	{
		p1 = ((p4 != null) ? CommonUtility.GetEffectSkinSkillIcon(p4.BattleActor, p1) : CommonUtility.GetEffectSkinSkillIcon(p3, p1));
		m_icon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(p1);
		m_icon.SetActiveSafely(p2: true);
		m_passiveTag.SetActiveSafely(p2 == SkillTypeEnum.PassiveSkill);
	}

	public void Hide()
	{
		m_icon.SetActiveSafely(p2: false);
		m_passiveTag.SetActiveSafely(p2: false);
	}
}
