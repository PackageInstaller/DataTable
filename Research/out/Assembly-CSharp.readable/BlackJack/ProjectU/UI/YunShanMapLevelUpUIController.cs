using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanMapLevelUpUIController : UIControllerBase
{
	private const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJTeamUpgradePanel.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/BottomGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelUpText;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public static YunShanMapLevelUpUIController Create(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJTeamUpgradePanel.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		YunShanMapLevelUpUIController yunShanMapLevelUpUIController = GameObjectUtility.AddControllerToGameObject<YunShanMapLevelUpUIController>(gameObject);
		yunShanMapLevelUpUIController.m_panelStateCtrl.SetToUIStateExtra("Close", p2: true);
		return yunShanMapLevelUpUIController;
	}

	public void UpdateView(int p1)
	{
		m_levelUpText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_YunShanTeamLevelUp), p1);
	}
}
