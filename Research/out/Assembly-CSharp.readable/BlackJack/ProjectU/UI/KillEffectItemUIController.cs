using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class KillEffectItemUIController : UIControllerBase
{
	public int m_killEffectId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./CardImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cardImage;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./QaulityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_zhuanshuObj;

	[AutoBind("./HeadDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroHeadImage;

	[AutoBind("./SelectImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockState;

	[AutoBind("./ZhuangBei", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipObj;

	[AutoBind("./ZhuangBei/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_equipText;

	[AutoBind("./GuanMing", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guanMingObj;

	public void RefreshUI(int p1, int p2)
	{
		m_killEffectId = p1;
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1);
		if (configDataCharacterKillEffectInfo == null)
		{
			Debug.LogError($"killEffectConfig==null killEffectConfigId:{p1}");
			return;
		}
		bool flag = GameStaticVar.gamePlayer._0024wvd(p1);
		m_lockState.SetToUIStateExtra(flag ? "Normal" : "Darken", p2: true);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCharacterKillEffectInfo.UnlockItemId);
		m_mainUIState.SetToUIStateExtra((configDataItemInfo.Rarity == Rarity.Rarity_SSR) ? "DianCang" : "Normal", p2: true);
		m_nameText.text = configDataCharacterKillEffectInfo.Name;
		m_cardImage.sprite = AssetUtility.GetSprite(configDataCharacterKillEffectInfo.Icon);
		m_zhuanshuObj.SetActiveSafely(configDataCharacterKillEffectInfo.OwnerCharIdList.Count > 0);
		HashSet<int> hashSet = GameStaticVar.gamePlayer._0024xvd(p1);
		if (flag)
		{
			int slotCount = GameStaticVar.gamePlayer._0024qoD(p1).SlotCount;
			int num = hashSet?.Count ?? 0;
			m_equipObj.SetActiveSafely(p2: true);
			m_equipText.text = $"{num}/{slotCount}";
		}
		else
		{
			m_equipObj.SetActiveSafely(p2: false);
		}
		if (hashSet != null && p2 != 0 && hashSet.Contains(p2))
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			if (staticActor == null)
			{
				Debug.LogError($"actor==null showCharId:{p2}");
				m_heroHeadImage.SetActiveSafely(p2: false);
				return;
			}
			m_heroHeadImage.SetActiveSafely(p2: true);
			m_heroHeadImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath(staticActor._0024JJC()));
		}
		else
		{
			m_heroHeadImage.SetActiveSafely(p2: false);
		}
		m_guanMingObj.SetActiveSafely(!string.IsNullOrEmpty(configDataCharacterKillEffectInfo.VerticalLabel));
	}

	public void RefreshSkillEffectUI(int p1, int p2)
	{
		m_killEffectId = p1;
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(p1);
		if (configDataCharacterSkillEffectInfo == null)
		{
			Debug.LogError($"skillEffectConfig==null killEffectConfigId:{p1}");
			return;
		}
		m_lockState.SetToUIStateExtra("Normal");
		m_mainUIState.SetToUIStateExtra("Normal");
		m_nameText.text = configDataCharacterSkillEffectInfo.Name;
		m_cardImage.sprite = AssetUtility.GetSprite(configDataCharacterSkillEffectInfo.Icon);
		m_zhuanshuObj.SetActiveSafely(p2: false);
		m_equipObj.SetActiveSafely(p2: false);
		m_heroHeadImage.SetActiveSafely(p2: false);
		m_guanMingObj.SetActiveSafely(p2: false);
	}

	public void SetSelectUI(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}
}
