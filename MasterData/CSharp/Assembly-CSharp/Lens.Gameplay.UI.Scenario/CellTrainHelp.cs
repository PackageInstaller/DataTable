using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class CellTrainHelp : UIModule
{
	protected const string ACTIVE_PET = "active_pet";

	protected const string ACTIVE_ROLE = "active_role";

	protected const string IMG_PET = "img_pet";

	protected const string IMG_ROLE = "img_role";

	protected const string TXT_ATTR = "txt_attr";

	protected const string TXT_ROLE = "txt_role";

	protected const string GO_BOND = "go_bond";

	protected const string ON_CLICK = "onClick";

	protected const string MODULE_BOND_BAR = "module_bondBar";

	protected const string GO_ADD = "go_add";

	protected const string GO_BOND_BG = "go_bondBg";

	protected const string IMG_ATTR = "img_attr";

	protected const string GO_PET_SHINING = "go_pet_shining";

	protected GameObjectBinderWrapBool m_activePet;

	protected GameObjectBinderWrapBool m_activeRole;

	protected LPhotoImageBinderWrap<string> m_imgPet;

	protected LPhotoImageBinderWrap<string> m_imgRole;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttr;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRole;

	protected GameObjectBinderWrapBool m_goBond;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected UIBindingBinderWrap<ModuleBondBar> m_moduleBondBar;

	protected GameObjectBinderWrapBool m_goAdd;

	protected GameObjectBinderWrapBool m_goBondBg;

	protected LImageBinderWrap<string> m_imgAttr;

	protected GameObjectBinderWrapBool m_goPetShining;

	private int assistID;

	public int AssistID => assistID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activePet = new GameObjectBinderWrapBool("active_pet", bind);
		m_activeRole = new GameObjectBinderWrapBool("active_role", bind);
		m_imgPet = new LPhotoImageBinderWrap<string>("img_pet", bind);
		m_imgRole = new LPhotoImageBinderWrap<string>("img_role", bind);
		m_txtAttr = new LTextMeshProUGUIBinderWrap<string>("txt_attr", bind);
		m_txtRole = new LTextMeshProUGUIBinderWrap<string>("txt_role", bind);
		m_goBond = new GameObjectBinderWrapBool("go_bond", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_moduleBondBar = new UIBindingBinderWrap<ModuleBondBar>("module_bondBar", bind, this);
		m_goAdd = new GameObjectBinderWrapBool("go_add", bind);
		m_goBondBg = new GameObjectBinderWrapBool("go_bondBg", bind);
		m_imgAttr = new LImageBinderWrap<string>("img_attr", bind);
		m_goPetShining = new GameObjectBinderWrapBool("go_pet_shining", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBondBar.Dispose();
	}

	public override void Created()
	{
		m_onClick.Add = OnClickItem;
	}

	public void SetHeroAssist(int assistID, int addValue = 0)
	{
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value) && !(TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, value.level) == null))
		{
			SetHeroAssist(value, addValue);
		}
	}

	public void SetHeroAssist(CulAssistCharData assistCharData, int addValue = 0)
	{
		assistID = assistCharData.id;
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistCharData.id);
		if (data == null)
		{
			return;
		}
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, assistCharData.level);
		if (data2 == null)
		{
			return;
		}
		if (data.assisttype == 1)
		{
			AzurWorld.scenarioManager.SetAssistIcon(bind.Get<LPhotoImage>("img_role"), assistCharData);
			m_activePet.Value = false;
			m_activeRole.Value = true;
		}
		else
		{
			AzurWorld.scenarioManager.SetAssistIcon(bind.Get<LPhotoImage>("img_pet"), assistCharData);
			m_activePet.Value = true;
			m_activeRole.Value = false;
			if (data2.assistTrainAdd.Count == 2)
			{
				int key = data2.assistTrainAdd.get_Item(0);
				int num = data2.assistTrainAdd.get_Item(1);
				TDGameEventsCulAttr data3 = TDBaseTable<TDGameEventsCulAttrTable, TDGameEventsCulAttr, int>.GetData(key);
				if (data3 != null && data3.icon != null && data3.icon.Length > 1)
				{
					m_imgAttr.Value = data3.icon[1];
					m_txtAttr.Value = num.ToString();
				}
			}
			m_goPetShining.Value = data2.isflash;
		}
		m_goAdd.Value = false;
		int num2 = (assistCharData.isBondTrain ? data2.bondTrainModifier : data2.assistTrainModifier);
		m_goBond.Value = assistCharData.isBondTrain;
		m_goBondBg.Value = assistCharData.isBondTrain;
		m_txtRole.Value = num2 * 100 / 10000 + "%";
		m_moduleBondBar.Value.SetAssist(assistCharData, addValue);
	}

	private void OnClickItem()
	{
		if (!(TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistID) == null))
		{
			AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value);
			TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, value.level);
			if (!(data == null))
			{
				UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
				uITipBubbleParams.prefabPath = "UI/Pages/Scenario/Tips/cellRaisingTipText.prefab";
				uITipBubbleParams.moduleType = typeof(CellRaisingTipText);
				uITipBubbleParams.trans = bind.Get<LButton>("onClick").transform;
				uITipBubbleParams.pointTo = 2;
				uITipBubbleParams.bCanTouch = true;
				uITipBubbleParams.alpha = 1f;
				uITipBubbleParams.borderDistance = new Vector2(20f, 20f);
				uITipBubbleParams.transSize = new Vector2(0f, -10f);
				uITipBubbleParams.posOffset = new Vector3(94f, 0f, 0f);
				uITipBubbleParams.bHideArrow = false;
				CellRaisingTipTextParams cellRaisingTipTextParams = ClassManager.Get<CellRaisingTipTextParams>();
				cellRaisingTipTextParams.txtTitle = $"【{data.name.value}】";
				cellRaisingTipTextParams.txtDesc = data.desc.value;
				uITipBubbleParams.moduleOptions = cellRaisingTipTextParams;
				UIManager.Open("pageTipBubbleNew", uITipBubbleParams);
			}
		}
	}
}
