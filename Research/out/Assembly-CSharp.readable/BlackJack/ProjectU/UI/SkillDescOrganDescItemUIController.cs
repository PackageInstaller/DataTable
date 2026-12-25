using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SkillDescOrganDescItemUIController : SKillDescItemBase
{
	[AutoBind("./ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollRect;

	[AutoBind("./ScrollRect/ViewPort/Desc/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_text;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_text.OnLinkClick.RemoveAllListeners();
		m_text.OnLinkClick.AddListener(EventOnClickLinkText);
	}

	public void RefreshUI(ConfigDataSelfBuildSectOrganLevelInfo p1)
	{
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1.Feature);
		if (configDataPassiveSkillInfo == null)
		{
			Debug.LogError($"featureInfo==null FeatureId:{p1.Feature}");
		}
		else
		{
			m_text.text = configDataPassiveSkillInfo.Desc;
		}
	}
}
