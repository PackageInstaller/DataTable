using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameResulHeroItemUIController : UIControllerBase
{
	private HotSpringRoleInteractInfo m_roleInteractInfo;

	[AutoBind("./HeartGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heartUIStateCtrl;

	[AutoBind("./FirstShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showUIStateCtrl;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./HeartGroup/Progressbar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImage;

	[AutoBind("./HeartGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_likabilityText;

	public void UpdateView(HotSpringRoleInteractInfo p1)
	{
		if (p1 != null)
		{
			m_roleInteractInfo = p1;
			int roleShowInfoID = ConfigDataLoader.Instance.GetConfigDataHotSpringRoleInfo(p1.RoleId).RoleShowInfoID;
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(roleShowInfoID);
			int ownerCharId = configDataCharacterShowInfo.OwnerCharId;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(ownerCharId);
			if (configDataCharacterInfo != null)
			{
				m_charImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.CircleHead);
				UIUtility.SetCircleRarityImgByCharId(configDataCharacterInfo.ID, configDataCharacterInfo.Rarity, m_rarityImage);
			}
		}
	}

	public void PlayShowAnim()
	{
		m_showUIStateCtrl.SetToUIStateExtra("1stShow");
		int feeling = GameStaticVar.gamePlayer._0024gYd(m_roleInteractInfo.RoleId).Feeling;
		StartCoroutine(IncreaseHeartFill(0f, feeling));
		StartCoroutine(IncreaseFeelingNumber(0f, m_roleInteractInfo.Feeling));
	}

	private IEnumerator IncreaseFeelingNumber(float p1, float p2)
	{
		float num = 1f;
		float increasePerSecond = (p2 - p1) / num;
		float currentNumber = p1;
		while (currentNumber < p2)
		{
			float num2 = increasePerSecond * Time.deltaTime;
			currentNumber += num2;
			if (currentNumber >= p2)
			{
				currentNumber = p2;
			}
			m_likabilityText.text = $"+{((int)currentNumber).ToString()}";
			yield return null;
		}
		m_likabilityText.text = $"+{((int)p2).ToString()}";
	}

	private IEnumerator IncreaseHeartFill(float p1, float p2)
	{
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = GameStaticVar.gamePlayer._0024vde();
		int maxFeeling = configDataHotSpringGameInfo.MaxFeeling;
		float num = 1f;
		float increasePerSecond = (p2 - p1) / num;
		float currentNumber = p1;
		while (currentNumber < p2)
		{
			float num2 = increasePerSecond * Time.deltaTime;
			currentNumber += num2;
			if (currentNumber >= p2)
			{
				currentNumber = p2;
			}
			_ = currentNumber;
			m_progressImage.fillAmount = currentNumber / (float)maxFeeling;
			yield return null;
		}
		m_progressImage.fillAmount = p2 / (float)maxFeeling;
		if ((int)currentNumber == maxFeeling)
		{
			m_heartUIStateCtrl.SetToUIStateExtra("Show");
		}
	}
}
