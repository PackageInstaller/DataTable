using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldFeaturedCharacterItemUIController : UIControllerBase
{
	[AutoBind("./HeroHead/HeroHeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./HeroHead/NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_description;

	public void Refresh(ConfigDataMajorBattleFieldFeaturedCharacterInfo p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharacterId);
		if (configDataCharacterInfo == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] P03 featured character config missing CharacterId:" + p1.CharacterId, LogType.Error);
			return;
		}
		m_name.SetTextSafely(configDataCharacterInfo.Name);
		m_icon.SetSpriteSafely(configDataCharacterInfo.GetCharacterCircleHeadIconPath());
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
