using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WeaponRefineUIController : UIControllerBase
{
	private WeaponManualItemDetailsCtrl m_weaponDetailsCtrl;

	private ComposeLianHuaSuccessUIController m_refineSuccessCtrl;

	private ComposeLianHuaWeaponSuccessUIController m_refineWeaponResultCtrl;

	public Action ActionOnBackBtnClick;

	public Action<WeaponInfo> ActionOnRefineBtnClick;

	public Action<ItemType, int, int> ActionOnItemApproach;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./WeaponPanel/LevelUpAni", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refineAnimState;

	[AutoBind("./WeaponPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weaponLevelCircleState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./WeaponPanel/ItemBGImage/ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_weaponIcon;

	[AutoBind("./WeaponPanel/TitleGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImg;

	[AutoBind("./WeaponPanel/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponName;

	[AutoBind("./WeaponPanel/StoryGroup/ScrollView/Viewport/Content/StoryText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_storyText;

	[AutoBind("./Margin/MainPanel/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_weaponLevelTitleState;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel1Before;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level1/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel1After;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level2/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel2Before;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level2/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel2After;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level3/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel3Before;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level3/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel3After;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level4/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel4Before;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level4/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel4After;

	[AutoBind("./Margin/MainPanel/LevelGroup/Level5/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_weaponLevel5Before;

	[AutoBind("./Margin/MainPanel/WeaponItemDetails", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_weaponDetailsRoot;

	[AutoBind("./LianHuaSucceedPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_refineSuccessPanelRoot;

	[AutoBind("./SoulIntensifyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_refineResultPanelRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_weaponDetailsCtrl = m_weaponDetailsRoot.AddPrefabController<WeaponManualItemDetailsCtrl>();
		m_weaponDetailsCtrl.EventOnRefine -= OnRefineBtnCb;
		m_weaponDetailsCtrl.EventOnRefine += OnRefineBtnCb;
		m_weaponDetailsCtrl.EventItemApproach -= OnItemApproach;
		m_weaponDetailsCtrl.EventItemApproach += OnItemApproach;
		m_refineSuccessCtrl = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaSuccessUIController>(m_refineSuccessPanelRoot);
		m_refineWeaponResultCtrl = GameObjectUtility.AddControllerToGameObject<ComposeLianHuaWeaponSuccessUIController>(m_refineResultPanelRoot);
		m_backBtn.AddClickListener(OnBackBtnClick);
		m_explainBtn.AddClickListener(OnExplainBtnClick);
	}

	public void ShowUI(WeaponInfo _1, bool _1 = true)
	{
		m_weaponIcon.SetSpriteSafely(AssetUtility.GetSprite(_1.Config.GradeInfos.get_Item(_1.Grade).Icon));
		m_storyText.SetTextSafely(_1.Config.GradeInfos.get_Item(_1.Grade).Desc);
		UIUtility.SetRareImg(m_qualityImg, _1.Config.GradeInfos.get_Item(_1.Grade).Rarity);
		m_weaponName.SetTextSafely(_1.Config.GradeInfos.get_Item(_1.Grade).Name);
		m_weaponLevel1Before.text = StringTableId.StringTableId_DivineWeaponLevel1.GetString();
		Text weaponLevel1After = m_weaponLevel1After;
		string text = (m_weaponLevel2Before.text = StringTableId.StringTableId_DivineWeaponLevel2.GetString());
		weaponLevel1After.text = text;
		Text weaponLevel2After = m_weaponLevel2After;
		text = (m_weaponLevel3Before.text = StringTableId.StringTableId_DivineWeaponLevel3.GetString());
		weaponLevel2After.text = text;
		Text weaponLevel3After = m_weaponLevel3After;
		text = (m_weaponLevel4Before.text = StringTableId.StringTableId_DivineWeaponLevel4.GetString());
		weaponLevel3After.text = text;
		Text weaponLevel4After = m_weaponLevel4After;
		text = (m_weaponLevel5Before.text = StringTableId.StringTableId_DivineWeaponLevel5.GetString());
		weaponLevel4After.text = text;
		int num = Math.Min(_1.Grade + 1, _1.Config.GradeInfos.Count - 1);
		string text6 = (_1.Grade + 1).ToString();
		m_weaponLevelCircleState.SetToUIStateExtra(text6);
		m_weaponLevelTitleState.SetToUIStateExtra(text6);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1.Config.GradeInfos.get_Item(num);
		m_weaponDetailsCtrl.ShowView(configDataWeaponGradeInfo, num, _1, configDataWeaponGradeInfo.NeedRecipeId);
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public void ShowWeaponSuccess(int _1)
	{
		StaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1) as StaticActor;
		if (staticActor != null)
		{
			m_refineSuccessCtrl.ShowWeaponSuccess(staticActor, () =>
			{
				m_refineWeaponResultCtrl.ShowWeaponSuccess(staticActor);
			});
		}
	}

	private void OnBackBtnClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}

	private void OnRefineBtnCb(WeaponInfo _1, BagItem _1)
	{
		if (ActionOnRefineBtnClick != null)
		{
			ActionOnRefineBtnClick(_1);
		}
	}

	public void ShowRefineAnim(Action _1)
	{
		m_refineAnimState.SetToUIStateExtra("Show", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnExplainBtnClick()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_DivineWeaponRefine);
	}

	private void OnItemApproach(ItemType _1, int _1, int _1)
	{
		if (ActionOnItemApproach != null)
		{
			ActionOnItemApproach(_1, _1, _1);
		}
	}
}
