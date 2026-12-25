using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanMapNewSkillUIController : UIControllerBase
{
	private const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJNewSkillPanel.prefab";

	private SkillDescItemUIController m_skillDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./Detail/TopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charNewSkillText;

	[AutoBind("./Detail/BottomGroup/SkillDescItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescItemRoot;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	public static YunShanMapNewSkillUIController Create(Transform p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJNewSkillPanel.prefab"), p1, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		YunShanMapNewSkillUIController yunShanMapNewSkillUIController = GameObjectUtility.AddControllerToGameObject<YunShanMapNewSkillUIController>(gameObject);
		yunShanMapNewSkillUIController.m_panelStateCtrl.SetToUIStateExtra("Close", p2: true);
		return yunShanMapNewSkillUIController;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescItemUIController>(m_skillDescItemRoot);
	}

	public void UpdateView(int p1, int p2, bool p3)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		m_charNewSkillText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_YunShanNewSkill), configDataCharacterInfo?.Name);
		if (p3)
		{
			m_skillDescCtrl.UpdatePassiveSkillInfoWithId(p2, 0, configDataCharacterInfo?.IsGiantism ?? false, p4: true, null);
		}
		else
		{
			m_skillDescCtrl.UpdatePositiveSkillInfoWithId(p2, 0, configDataCharacterInfo?.IsGiantism ?? false, p4: true, null);
		}
	}
}
