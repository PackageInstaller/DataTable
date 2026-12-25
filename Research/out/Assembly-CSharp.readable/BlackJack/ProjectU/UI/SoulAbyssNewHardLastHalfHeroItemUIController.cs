using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardLastHalfHeroItemUIController : UIControllerBase
{
	private int m_index;

	[AutoBind("./JobGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signRoot;

	[AutoBind("./JobGroup/PropertyChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_signStateCtrl;

	[AutoBind("./ChooseImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./JobImage1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_careerStateCtrl;

	[AutoBind("./JobImage1/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_careerImage;

	[AutoBind("./JobImage/LLRJobEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_careerLLRObj;

	[AutoBind("./AvatarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./GradeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./JobImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroCareerImage;

	[AutoBind("./JobImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroSignImage;

	[AutoBind("./GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	public event Action<int> EventOnButtonClick;

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
	}

	public void UpdateItem(int p1, AbyssChallengePosEffectInfo p2, int p3)
	{
		m_index = p1;
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)p2.Career);
		CharacterUIUtility.ShowSign(p2.Sign, m_signStateCtrl);
		m_careerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo.NormalIconPath);
		if (p3 != 0)
		{
			m_stateCtrl.SetToUIStateExtra("Common");
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p3);
			if (staticActor != null)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
				ConfigDataCareerInfo configDataCareerInfo2 = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
				m_heroCareerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo2.NormalIconPath);
				m_heroSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalIconPath);
				m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(p3);
				m_levelText.SetTextSafely(staticActor._0024WgC());
				UIUtility.SetCircleRarityImgByCharId(p3, staticActor._0024aGC(), m_rarityImage);
				SetActorSignActiveState(p2.Sign == configDataCharacterInfo.ActorSign);
				m_careerStateCtrl.SetToUIStateExtra((configDataCharacterInfo.Career == p2.Career) ? "HighLight" : "Common");
				m_careerLLRObj.SetActiveSafely(CharacterUtil.IsURLCollectionChr(p3));
			}
		}
		else
		{
			SetActorSignActiveState(p1: false);
			m_careerStateCtrl.SetToUIStateExtra("Common");
			m_stateCtrl.SetToUIStateExtra("Add");
		}
	}

	private void SetActorSignActiveState(bool p1)
	{
		foreach (GameObject child in m_signRoot.GetChildren())
		{
			if (child.activeSelf && child.transform.name.Contains("Group"))
			{
				child.GetComponent<CommonUIStateController>().SetToUIStateExtra(p1 ? "HighLight" : "Common");
			}
		}
	}

	public void RefreshSelectState(int p1)
	{
		m_selectStateCtrl.SetToUIStateExtra((p1 == m_index) ? "Select" : "Unselect");
	}

	public void UpdateNormalItem(CharSimpleInfo p1)
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		m_selectStateCtrl.SetToUIStateExtra("Unselect");
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		m_heroCareerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo.NormalIconPath);
		m_heroSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalIconPath);
		m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(p1.CharId);
		m_levelText.SetTextSafely(p1.CharLevel);
		UIUtility.SetCircleRarityImgByCharId(p1.CharId, p1._0024HGb(), m_rarityImage);
		m_careerLLRObj.SetActiveSafely(CharacterUtil.IsURLCollectionChr(p1.CharId));
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_index);
		}
	}
}
