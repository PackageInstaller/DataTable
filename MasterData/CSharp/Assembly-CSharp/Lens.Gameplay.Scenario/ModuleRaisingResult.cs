using System;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Scenario;

public class ModuleRaisingResult : UIModule
{
	protected const string LIST_ATTRIBUTE = "list_attribute";

	protected const string ACTIVE_SELF = "active_self";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected const string ACTIVE_IMG_TEXT = "active_img_text";

	protected const string GO_FLOWER = "go_flower";

	protected const string GO_BOND_TRAIN = "go_bondTrain";

	protected const string IMG_TEXT_1 = "img_text_1";

	protected const string IMG_TEXT_2 = "img_text_2";

	protected const string GO_LIST = "go_list";

	protected LListBinderModuleWrap<CellRaisingActorAttributeTrainResult> m_listAttribute;

	protected GameObjectBinderWrapBool m_activeSelf;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected GameObjectBinderWrapBool m_activeImgText;

	protected GameObjectBinderWrapBool m_goFlower;

	protected GameObjectBinderWrapBool m_goBondTrain;

	protected LImageBinderWrap<string> m_imgText1;

	protected LImageBinderWrap<string> m_imgText2;

	protected GameObjectBinderWrapBool m_goList;

	protected const string AREA_SCENARIO_SHOW = "AreaScenarioShow";

	public string[] artTextPath;

	private bool training;

	private TimerComponent timer;

	public event Action onContinueAvailable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listAttribute = new LListBinderModuleWrap<CellRaisingActorAttributeTrainResult>("list_attribute", bind, this);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_activeImgText = new GameObjectBinderWrapBool("active_img_text", bind);
		m_goFlower = new GameObjectBinderWrapBool("go_flower", bind);
		m_goBondTrain = new GameObjectBinderWrapBool("go_bondTrain", bind);
		m_imgText1 = new LImageBinderWrap<string>("img_text_1", bind);
		m_imgText2 = new LImageBinderWrap<string>("img_text_2", bind);
		m_goList = new GameObjectBinderWrapBool("go_list", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listAttribute.Dispose();
	}

	public override void Created()
	{
		m_onClickBg.Add = OnClickSelf;
		m_listAttribute.SetOnAddAction(OnAddAttributeHandle);
		gameObject.SetActive(value: true);
		gameObject.SetActive(value: false);
		timer = AddComponent<TimerComponent>();
		artTextPath = ((AzurWorld.scenarioManager.RuntimeData.ActivityID != 60001) ? new string[3] { "UI/Texture/Scenario_Cul104001/Tip/tex_104001_trainshow_txt_bad.png", "UI/Texture/Scenario_Cul104001/Tip/tex_104001_trainshow_txt_good.png", "UI/Texture/Scenario_Cul104001/Tip/tex_104001_trainshow_txt_perfect.png" } : new string[3] { "UI/Texture/Scenario/RaisingMain/tex_cul101010_trainshow_txt_bad.png", "UI/Texture/Scenario/RaisingMain/tex_cul101010_trainshow_txt_good.png", "UI/Texture/Scenario/RaisingMain/tex_cul101010_trainshow_txt_perfect.png" });
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTrainResult, OnTrainResult);
		UIPageAreaStateMachine.instance.AddKeyListener(GetParentPageName(), "AreaScenarioShow", EInputKeyType.EBack, OnEBack);
	}

	private void OnEBack(bool isPressed)
	{
		OnClickSelf();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTrainResult, OnTrainResult);
		UIPageAreaStateMachine.instance.RemoveKeyListener(GetParentPageName(), "AreaScenarioShow", EInputKeyType.EBack, OnEBack);
	}

	private void OnTrainResult(EScenarioEvent id, VarList args)
	{
		int num = Math.Clamp(args.GetInt(0) - 1, 0, artTextPath.Length);
		m_imgText1.Value = artTextPath[num];
		m_imgText2.Value = artTextPath[num];
		m_listAttribute.Count = 0;
		m_goList.Value = false;
		m_activeImgText.Value = true;
		m_goFlower.Value = true;
		m_goBondTrain.Value = num == 2;
		training = true;
		UIPageAreaStateMachine.instance.RequireSwitchArea(GetParentPageName(), "TipShowArea");
		timer.AddTimerOnce(DelayShowAttribute, 1.5f);
		switch (num)
		{
		case 0:
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Fail");
			break;
		case 1:
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Success");
			break;
		case 2:
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Success");
			break;
		}
	}

	private void OnAddAttributeHandle(GameObject go, int index, bool _, CellRaisingActorAttributeTrainResult cell)
	{
		int[] attributeKeys = AzurWorld.scenarioManager.RuntimeData.attributeKeys;
		int num = attributeKeys[Math.Clamp(index, 0, attributeKeys.Length - 1)];
		GrowupAttrChangeType key = GrowupAttrChangeType.GrowupAttrChangeTrain;
		cell.SetAttribute(num);
		if (AzurWorld.scenarioManager.RuntimeData.attributeChanged.TryGetValue(key, out var value) && value.TryGetValue(num, out var value2))
		{
			cell.SetAddValue(value2);
		}
	}

	private void DelayShowAttribute(float t)
	{
		StopAnimation("anim_scenarioshow_in");
		training = false;
		m_activeImgText.Value = false;
		m_goFlower.Value = false;
		m_goBondTrain.Value = false;
		m_listAttribute.Count = AzurWorld.scenarioManager.RuntimeData.attributeKeys.Length;
		m_goList.Value = true;
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Ability_Upgrade");
		onContinueAvailable?.Invoke();
	}

	private void OnClickSelf()
	{
		if (!training)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(GetParentPageName(), "AreaScenarioShow", isReplace: false, -1, -1, isPop: true);
			training = false;
			m_goList.Value = false;
			m_listAttribute.Count = 0;
			AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateMain);
		}
	}
}
