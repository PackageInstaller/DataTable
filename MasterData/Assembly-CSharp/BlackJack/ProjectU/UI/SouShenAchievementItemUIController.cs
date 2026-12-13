using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenAchievementItemUIController : UIControllerBase
{
	private int m_achievementId;

	private SouShenCardSimpleShortItemUIController m_cardCtrl;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./TitleGroup/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./WinPointGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_processImage;

	[AutoBind("./CardGroup/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardRoot;

	[AutoBind("./PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getButton;

	[AutoBind("./PasteButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getButtonStateCtrl;

	public event Action<int> EventOnGetButtonClick;

	public event Action<int> EventOnCardDetailButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodShortCardPrefab.prefab"), m_cardRoot.transform);
		m_cardCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleShortItemUIController>(gameObject);
		m_cardCtrl.Init();
		SouShenCardSimpleShortItemUIController cardCtrl = m_cardCtrl;
		cardCtrl.EventOnDetailButtonClick = (Action<int>)Delegate.Combine(cardCtrl.EventOnDetailButtonClick, new Action<int>(OnCardDetailButtonClick));
		SetButtonClickListener("m_getButton", OnGetButtonClick);
	}

	public void UpdateItem(int _1)
	{
		m_achievementId = _1;
		ConfigDataSouShenAchieveTypeRewardInfo configDataSouShenAchieveTypeRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAchieveTypeRewardInfo(_1);
		int needPoint = configDataSouShenAchieveTypeRewardInfo.NeedPoint;
		int num = GameStaticVar.gamePlayer._0024KzD((SouShenAchieveType)_1);
		m_processText.text = $"<size=40><color=#EF924AFF>{num}</color></size>/{needPoint}";
		m_processImage.fillAmount = (float)num * 1f / (float)needPoint;
		m_nameText.text = configDataSouShenAchieveTypeRewardInfo.Name;
		m_descText.text = configDataSouShenAchieveTypeRewardInfo.Desc;
		m_cardCtrl.UpdateItem(configDataSouShenAchieveTypeRewardInfo.RewardCardID);
		int _2;
		if (GameStaticVar.gamePlayer._0024lzD((SouShenAchieveType)_1))
		{
			m_getButtonStateCtrl.SetToUIStateExtra("Reached");
		}
		else if (GameStaticVar.gamePlayer._0024kzD((SouShenAchieveType)_1, out _2))
		{
			m_getButtonStateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_getButtonStateCtrl.SetToUIStateExtra("Grey");
		}
	}

	private void OnGetButtonClick(UIControllerBase _1)
	{
		if (EventOnGetButtonClick != null)
		{
			EventOnGetButtonClick(m_achievementId);
		}
	}

	private void OnCardDetailButtonClick(int _1)
	{
		if (EventOnCardDetailButtonClick != null)
		{
			EventOnCardDetailButtonClick(_1);
		}
	}
}
