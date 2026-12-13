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

	public void UpdateItem(int _1, AbyssChallengePosEffectInfo _1, int _1)
	{
		m_index = _1;
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)_1.Career);
		CharacterUIUtility.ShowSign(_1.Sign, m_signStateCtrl);
		m_careerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo.NormalIconPath);
		if (_1 != 0)
		{
			m_stateCtrl.SetToUIStateExtra("Common");
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
			if (staticActor != null)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
				ConfigDataCareerInfo configDataCareerInfo2 = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
				m_heroCareerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo2.NormalIconPath);
				m_heroSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalIconPath);
				m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(_1);
				m_levelText.SetTextSafely(staticActor._0024fbC());
				UIUtility.SetCircleRarityImgByCharId(_1, staticActor._0024IbC(), m_rarityImage);
				SetActorSignActiveState(_1.Sign == configDataCharacterInfo.ActorSign);
				m_careerStateCtrl.SetToUIStateExtra((configDataCharacterInfo.Career == _1.Career) ? "HighLight" : "Common");
				m_careerLLRObj.SetActiveSafely(CharacterUtil.IsURLCollectionChr(_1));
			}
		}
		else
		{
			SetActorSignActiveState(_1: false);
			m_careerStateCtrl.SetToUIStateExtra("Common");
			m_stateCtrl.SetToUIStateExtra("Add");
		}
	}

	private void SetActorSignActiveState(bool _1)
	{
		foreach (GameObject child in m_signRoot.GetChildren())
		{
			if (child.activeSelf && child.transform.name.Contains("Group"))
			{
				child.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1 ? "HighLight" : "Common");
			}
		}
	}

	public void RefreshSelectState(int _1)
	{
		m_selectStateCtrl.SetToUIStateExtra((_1 == m_index) ? "Select" : "Unselect");
	}

	public void UpdateNormalItem(CharSimpleInfo _1)
	{
		m_stateCtrl.SetToUIStateExtra("Normal");
		m_selectStateCtrl.SetToUIStateExtra("Unselect");
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)configDataCharacterInfo.Career);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)configDataCharacterInfo.ActorSign);
		m_heroCareerImage.sprite = AssetUtility.GetSprite(configDataCareerInfo.NormalIconPath);
		m_heroSignImage.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalIconPath);
		m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(_1.CharId);
		m_levelText.SetTextSafely(_1.CharLevel);
		UIUtility.SetCircleRarityImgByCharId(_1.CharId, _1._0024zFb(), m_rarityImage);
		m_careerLLRObj.SetActiveSafely(CharacterUtil.IsURLCollectionChr(_1.CharId));
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_index);
		}
	}
}
