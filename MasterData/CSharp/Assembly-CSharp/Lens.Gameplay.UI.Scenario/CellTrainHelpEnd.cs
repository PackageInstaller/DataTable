using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class CellTrainHelpEnd : UIModule
{
	public enum DataSource
	{
		Runtime,
		EndBook
	}

	protected const string ACTIVE_PET = "active_pet";

	protected const string ACTIVE_ROLE = "active_role";

	protected const string IMG_PET = "img_pet";

	protected const string IMG_ROLE = "img_role";

	protected const string TXT_PET = "txt_pet";

	protected const string ON_CLICK = "onClick";

	protected const string MODULE_BOND_BAR = "module_bondBar";

	protected const string ACTIVE_PET_SHINING_FX = "active_petShiningFx";

	protected GameObjectBinderWrapBool m_activePet;

	protected GameObjectBinderWrapBool m_activeRole;

	protected LPhotoImageBinderWrap<string> m_imgPet;

	protected LPhotoImageBinderWrap<string> m_imgRole;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPet;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected UIBindingBinderWrap<ModuleBondBar> m_moduleBondBar;

	protected GameObjectBinderWrapBool m_activePetShiningFx;

	private int assistID;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activePet = new GameObjectBinderWrapBool("active_pet", bind);
		m_activeRole = new GameObjectBinderWrapBool("active_role", bind);
		m_imgPet = new LPhotoImageBinderWrap<string>("img_pet", bind);
		m_imgRole = new LPhotoImageBinderWrap<string>("img_role", bind);
		m_txtPet = new LTextMeshProUGUIBinderWrap<string>("txt_pet", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_moduleBondBar = new UIBindingBinderWrap<ModuleBondBar>("module_bondBar", bind, this);
		m_activePetShiningFx = new GameObjectBinderWrapBool("active_petShiningFx", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBondBar.Dispose();
	}

	public override void Created()
	{
	}

	public void SetHeroAssist(int assistID, DataSource source = DataSource.Runtime)
	{
		if (!AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistID, out var value))
		{
			return;
		}
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistID, value.level);
		if (!(data == null))
		{
			SetHeroAssistEnding(value, source);
			if (!value.isBondTrain)
			{
				_ = data.assistTrainModifier;
			}
			else
			{
				_ = data.bondTrainModifier;
			}
			m_moduleBondBar.Value.SetAssistID(assistID);
		}
	}

	public void SetHeroAssistEnding(CulAssistCharData assistCharData, DataSource source = DataSource.EndBook)
	{
		assistID = assistCharData.id;
		TDGameEventsCulAssist data = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistCharData.id);
		if (data == null)
		{
			return;
		}
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistCharData.id, assistCharData.level);
		if (!(data2 == null))
		{
			AzurWorld.scenarioManager.SetAssistIcon(bind.Get<LPhotoImage>("img_role"), assistCharData);
			m_activePet.Value = false;
			m_activeRole.Value = true;
			m_activePetShiningFx.Value = data.assisttype != 1 && data2.isflash;
			if (source == DataSource.EndBook)
			{
				m_moduleBondBar.Value.SetAssistEndBook(assistCharData);
			}
			else
			{
				m_moduleBondBar.Value.SetAssist(assistCharData);
			}
		}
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
				uITipBubbleParams.prefabPath = "UI/CommonModules/moduleCommonTipBubbleText.prefab";
				uITipBubbleParams.moduleType = typeof(ModuleCommonTipBubbleText);
				uITipBubbleParams.trans = bind.Get<LButton>("onClick").transform;
				uITipBubbleParams.pointTo = 2;
				uITipBubbleParams.bCanTouch = true;
				uITipBubbleParams.alpha = 1f;
				uITipBubbleParams.borderDistance = new Vector2(20f, 20f);
				uITipBubbleParams.transSize = new Vector2(0f, -10f);
				uITipBubbleParams.posOffset = new Vector3(0f, 30f, 0f);
				uITipBubbleParams.bHideArrow = false;
				CommonTipBubbleTextParams commonTipBubbleTextParams = ClassManager.Get<CommonTipBubbleTextParams>();
				commonTipBubbleTextParams.txtDesc = TDWordsTable.Get(data.desc.value);
				uITipBubbleParams.moduleOptions = commonTipBubbleTextParams;
				UIManager.Open("pageTipBubbleNew", uITipBubbleParams);
			}
		}
	}
}
