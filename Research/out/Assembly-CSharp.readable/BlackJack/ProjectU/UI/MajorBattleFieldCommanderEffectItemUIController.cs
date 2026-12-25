using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldCommanderEffectItemUIController : UIControllerBase
{
	[AutoBind("./TitleGroup/JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./TitleGroup/JobText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_description;

	public void Refresh(ConfigDataMajorBattleFieldCommanderEffectGroupInfo p1)
	{
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)p1.Career);
		if (configDataCareerInfo == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] P03 career config missing Career:" + p1.Career, LogType.Error);
			return;
		}
		m_name.SetTextSafely(configDataCareerInfo.Name);
		m_icon.SetSpriteSafely(configDataCareerInfo.RectIconPath);
		m_description.SetTextSafely(p1.Desc);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_description.raycastTarget = true;
		m_description.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public override void Clear()
	{
		if (m_description != null)
		{
			m_description.OnLinkClick.RemoveListener(OnContentLinkTextClick);
		}
		base.Clear();
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		UIUtility.OnContentLinkTextClick(p1, p2, m_description.gameObject);
	}
}
