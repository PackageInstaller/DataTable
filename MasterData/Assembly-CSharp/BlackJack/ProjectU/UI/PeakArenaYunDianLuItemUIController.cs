using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaYunDianLuItemUIController : ScrollItemBaseUIController
{
	public Action<int> ActionOnSkinClick;

	public Action<PeakArenaChampionInfo> ActionOnChampionClick;

	private PeakArenaYunDianLuItemData m_itemData;

	private CharacterSkinItemHeadUIController m_skinHeadCtrl;

	private bool m_isInited;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemStateCtrl;

	[AutoBind("./CharHeadState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_chaStateCtrl;

	[AutoBind("./CharHeadState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charButton;

	[AutoBind("./CharHeadState/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharHeadState/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./CharHeadState/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./LevelImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelRoot;

	[AutoBind("./LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameTagDunmmy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_nameTagDummy;

	[AutoBind("./HeroSkinItemHead_6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skinRoot;

	[AutoBind("./TitText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ConsecutiveTagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_consecutiveTag;

	public void Init()
	{
		if (!m_isInited)
		{
			m_isInited = true;
			base.Init(this);
			RegisterItemClickEvent(OnItemButtonClick);
		}
	}

	public void UpdateItem(PeakArenaYunDianLuItemData p1)
	{
		m_itemData = p1;
		if (m_itemData == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		UpdateSeasonTitle();
		UpdateChampion();
		UpdateSeasonSkin();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skinHeadCtrl = GameObjectUtility.AddControllerToGameObject<CharacterSkinItemHeadUIController>(m_skinRoot);
		SetButtonClickListener("m_charButton", OnChampionHeadClick);
	}

	private void UpdateSeasonTitle()
	{
		string p = string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(m_itemData.PlayOffSeasonNum));
		m_titleText.SetTextSafely(p);
	}

	private void UpdateChampion()
	{
		bool flag = HasChampionInfo();
		m_itemStateCtrl.SetToUIStateExtra("Normal");
		m_chaStateCtrl.SetToUIStateExtra(flag ? "Light" : "Grey");
		UpdateConsecutiveTag(flag ? m_itemData.ConsecutiveWinCount : 0);
		if (flag)
		{
			PeakArenaChampionInfo championInfo = m_itemData.ChampionInfo;
			UIUtility.SetPlayerHeadIcon(championInfo.HeadIcon, m_charImage, m_rarityImage, m_headFrameDummy);
			UIUtility.SetPlayerNameplate(m_nameTagDummy, championInfo.EquipTitleId);
			m_levelText.SetTextSafely(championInfo.Level);
			m_nameText.SetTextSafely(championInfo.Name);
		}
	}

	private bool HasChampionInfo()
	{
		if (m_itemData == null || !m_itemData.IsSeasonFinished || m_itemData.ChampionInfo == null)
		{
			if (m_itemData == null)
			{
				Debug.LogWarning("PeakArenaYunDianLuItemUIController HasChampionInfo m_itemData is null");
			}
			else
			{
				Debug.LogWarning("PeakArenaYunDianLuItemUIController HasChampionInfo m_itemData.IsSeasonFinished " + m_itemData.IsSeasonFinished + " m_itemData.ChampionInfo is null " + (m_itemData.ChampionInfo == null));
			}
			return false;
		}
		int num;
		if (!string.IsNullOrEmpty(m_itemData.ChampionInfo.UserId))
		{
			num = ((m_itemData.ChampionInfo.UserId != "0") ? 1 : 0);
			if (num != 0)
			{
				goto IL_00c8;
			}
		}
		else
		{
			num = 0;
		}
		Debug.LogWarning("PeakArenaYunDianLuItemUIController HasChampionInfo result is false because UserId is " + m_itemData.ChampionInfo.UserId);
		goto IL_00c8;
		IL_00c8:
		return (byte)num != 0;
	}

	private void UpdateSeasonSkin()
	{
		if (m_itemData.SeasonSkin <= 0)
		{
			m_skinRoot.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(m_itemData.SeasonSkin);
		if (configDataCharacterSkinInfo == null)
		{
			m_skinRoot.SetActiveSafely(p2: false);
			return;
		}
		m_skinRoot.SetActiveSafely(p2: true);
		m_skinHeadCtrl?.ShowItem(configDataCharacterSkinInfo, p2: true, p3: false);
	}

	private void UpdateConsecutiveTag(int p1)
	{
		if (m_consecutiveTag == null)
		{
			return;
		}
		m_consecutiveTag.SetActiveSafely(p2: false);
		if (p1 >= 2)
		{
			GameObjectUtility.DestroyChildren(m_consecutiveTag.gameObject);
			GameObject asset = AssetUtility.GetAsset<GameObject>($"Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/ChampionTagPrefab/{p1}TimesChampion.prefab");
			if (!(asset == null))
			{
				m_consecutiveTag.SetActiveSafely(p2: true);
				GameObjectInstanteUtil.Instantiate(asset, m_consecutiveTag);
			}
		}
	}

	private void OnItemButtonClick(UIControllerBase p1)
	{
		if (m_itemData != null && m_itemData.SeasonSkin > 0)
		{
			ActionOnSkinClick?.Invoke(m_itemData.SeasonSkin);
		}
	}

	private void OnChampionHeadClick(UIControllerBase p1)
	{
		PeakArenaChampionInfo validChampionInfo = GetValidChampionInfo();
		if (validChampionInfo != null)
		{
			ActionOnChampionClick?.Invoke(validChampionInfo);
		}
	}

	private PeakArenaChampionInfo GetValidChampionInfo()
	{
		if (m_itemData == null || !m_itemData.IsSeasonFinished || m_itemData.ChampionInfo == null)
		{
			return null;
		}
		PeakArenaChampionInfo championInfo = m_itemData.ChampionInfo;
		if (string.IsNullOrEmpty(championInfo.UserId) || championInfo.UserId == "0")
		{
			return null;
		}
		return championInfo;
	}
}
