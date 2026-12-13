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

	public void UpdateInfo(string _1, SkillTypeEnum _1, IStaticActor _1 = null, BattleActorInfo _1 = null)
	{
		_1 = ((_1 != null) ? CommonUtility.GetEffectSkinSkillIcon(_1.BattleActor, _1) : CommonUtility.GetEffectSkinSkillIcon(_1, _1));
		m_icon.sprite = Singleton<LoaderManager>.Instance.GetResource<Sprite>(_1);
		m_icon.SetActiveSafely(_1: true);
		m_passiveTag.SetActiveSafely(_1 == SkillTypeEnum.PassiveSkill);
	}

	public void Hide()
	{
		m_icon.SetActiveSafely(_1: false);
		m_passiveTag.SetActiveSafely(_1: false);
	}
}
