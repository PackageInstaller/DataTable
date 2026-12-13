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

	public static YunShanMapNewSkillUIController Create(Transform _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XYJNewSkillPanel.prefab"), _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		YunShanMapNewSkillUIController yunShanMapNewSkillUIController = GameObjectUtility.AddControllerToGameObject<YunShanMapNewSkillUIController>(gameObject);
		yunShanMapNewSkillUIController.m_panelStateCtrl.SetToUIStateExtra("Close", true);
		return yunShanMapNewSkillUIController;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescItemUIController>(m_skillDescItemRoot);
	}

	public void UpdateView(int _1, int _1, bool _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		m_charNewSkillText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_YunShanNewSkill), configDataCharacterInfo?.Name);
		if (_1)
		{
			m_skillDescCtrl.UpdatePassiveSkillInfoWithId(_1, 0, configDataCharacterInfo?.IsGiantism ?? false, _1: true, null);
		}
		else
		{
			m_skillDescCtrl.UpdatePositiveSkillInfoWithId(_1, 0, configDataCharacterInfo?.IsGiantism ?? false, _1: true, null);
		}
	}
}
