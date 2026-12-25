using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleFaBaoAttachEnergyEffectUI : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Root/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Root/ScrollView/Viewport/Content/Description", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_description;

	public CloseSelfUIWhenClickOut m_closeSelfUI;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JianghuEffectDescriptionPanel.prefab";

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeSelfUI = gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUI.AddSelfUIFromRoot(gameObject);
		m_closeSelfUI.EventOnCloseUI += () =>
		{
			ShowOrHideUI(p1: false);
		};
	}

	public static BattleFaBaoAttachEnergyEffectUI Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleFaBaoAttachEnergyEffectUI>(Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JianghuEffectDescriptionPanel.prefab"), p1));
	}

	public void RefreshUI(int p1)
	{
		m_scrollView.ScrollToTop();
		ConfigDataFaBaoAttachEnergyInfo configDataFaBaoAttachEnergyInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoAttachEnergyInfo(p1);
		m_description.text = configDataFaBaoAttachEnergyInfo.EffectDesc;
	}

	public void ShowOrHideUI(bool p1)
	{
		if (p1)
		{
			m_closeSelfUI.OpenUI();
		}
		m_mainUIState.SetToUIStateExtra(p1 ? "Show" : "Close");
	}
}
