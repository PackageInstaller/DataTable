using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CatalogCharacter : UIBase
{
	public string GROWUP_TRAIT_BG_PATH = "GrowupTraitBg";

	public string TRAIT_BG_PREFIX = "board_";

	public Transform trans_btnSwitch2D3D;

	[Header("2D")]
	public Transform trans_panel2D;

	public UILabel label_2d3d;

	[Header("3D")]
	public Transform trans_panel3D;

	public UITexture uiTex_bodyTex;

	public UITexture uiTexture_character;

	public Transform trans_switchLarge;

	public Transform trans_3dTouchSensor;

	[Header("\ufffd\ufffdɫ\ufffd\ufffd\ufffdʱ\ufffd\ufffd\ufffd")]
	public UITexture uiTexture_traitBg;

	[Header("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
	public Transform trans_slider;

	public UISlider silder_distance;

	[Header("\ufffd\ufffdɫԤ\ufffd\ufffd")]
	public Transform trans_catalog;

	public UILabel label_name;

	public UI2DSprite sprite_prop;

	public UI2DSprite sprite_element;

	public UILabel label_element;

	public UIController ctrl_star;

	public UILabel label_level;

	public DEffect_Toggle toggle_attr;

	public Transform trans_attr;

	public Transform trans_lock;

	private int characterId;

	private ModelImageMgr.ModelRoot _mr;

	private bool isShow2D;

	private bool isLarge;

	private float LARGE_SIZE = 1f;

	private static readonly string CHARACTERVIEW_USAGE_LABEL = "CharacterView";

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogCharacterTitle", PrefabName);
	}

	public override void Init()
	{
		base.Init();
		silder_distance.value = 0.5f;
		LARGE_SIZE = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_CHARACTER_LARGE_SIZE);
		characterId = Singleton<CatalogMgr>.Get().CurShowBuddy.ID;
		RefreshModel();
		Switch2DTo3D();
		SwitchModelLarge();
		GLMisc.SetActive(trans_catalog, in_enable: true);
		GLMisc.SetActive(trans_btnSwitch2D3D, in_enable: false);
		RefreshCatalog();
		MonoSingleton<ModelImageMgr>.Get().MoveCamera(Vector3.zero, 0f);
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		ShowOverlayProcess();
		Switch2DTo3D();
		if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_CatalogSkill))
		{
			GLMisc.SetActive(trans_catalog, in_enable: true);
		}
	}

	public override void Term()
	{
		base.Term();
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
	}

	private void RefreshModel()
	{
		GameData_Model defaultModelOfBuddy = DataMisc.GetDefaultModelOfBuddy(characterId);
		if (defaultModelOfBuddy != null)
		{
			int modelImageView = defaultModelOfBuddy.modelImageView;
			GameData_ModelImage data = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(modelImageView);
			(int, int) pixelDimension = MonoSingleton<GUIRoot>.Get().GetPixelDimension(uiTexture_character.width, uiTexture_character.height);
			int item = pixelDimension.Item1;
			int item2 = pixelDimension.Item2;
			_mr = MonoSingleton<ModelImageMgr>.Get().RefreshMI(data, defaultModelOfBuddy.ID, PrefabName, CHARACTERVIEW_USAGE_LABEL, ModelType.Show, item, item2, (bool stage) =>
			{
				if (!stage)
				{
					MonoSingleton<ModelImageMgr>.Get().SetModelImageConvert2SRGB(active: true);
				}
			});
		}
		if (_mr != null && _mr.mi != null)
		{
			uiTexture_character.mainTexture = _mr.mi.tex;
		}
		else
		{
			uiTexture_character.mainTexture = null;
		}
		GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(characterId);
		uiTex_bodyTex.mainTexture = GLMisc.LoadUITexture(data2?.icon, GlobalConfig.CHARACTER_VIEW);
		uiTexture_traitBg.mainTexture = GLMisc.LoadUITexture(TRAIT_BG_PREFIX + data2.element_type, GROWUP_TRAIT_BG_PATH);
	}

	private void Switch2DTo3D()
	{
		GLMisc.SetText(label_2d3d, isShow2D ? "3D" : "2D");
		GLMisc.SetActive(trans_panel3D, !isShow2D);
		GLMisc.SetActive(trans_panel2D, isShow2D);
	}

	private void SwitchModelLarge()
	{
		if (isLarge)
		{
			uiTexture_character.transform.localScale = new Vector3(LARGE_SIZE, LARGE_SIZE, LARGE_SIZE);
			uiTexture_character.transform.localPosition = new Vector3(0f, 200f, 0f);
			silder_distance.Set(0.5f, notify: false);
		}
		else
		{
			uiTexture_character.transform.localScale = Vector3.one;
			uiTexture_character.transform.localPosition = new Vector3(0f, 200f, 0f);
		}
	}

	private void RefreshCatalog()
	{
		Buddy curShowBuddy = Singleton<CatalogMgr>.Get().CurShowBuddy;
		GLMisc.SetText(label_name, curShowBuddy.BindChar.Data.name);
		ctrl_star.Switch(curShowBuddy.Data.buddyStar);
		sprite_prop.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_TRAIT + curShowBuddy.BindChar.Data.attackType);
		int type = GLMisc.ParseStringToInt(curShowBuddy.BindChar.Data.element_type);
		Color elementColor = CommonColor.GetElementColor(type);
		GLMisc.SetText(label_element, curShowBuddy.BindChar.Data.nameSub, elementColor);
		sprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type);
		sprite_element.color = elementColor;
		int buddyLvMax = DataMisc.GetBuddyLvMax(characterId);
		GLMisc.SetText(label_level, $"{curShowBuddy.Level}/ {buddyLvMax}");
		CharacterAttribute attributes = curShowBuddy.BindChar.GetAttributes();
		GLMisc.SetText(trans_attr, "Attr_hp/label_attrNum", attributes.GetValue(CharacterAttribKey.HP).ToString());
		GLMisc.SetText(trans_attr, "Attr_attack/label_attrNum", attributes.GetValue(CharacterAttribKey.Attack).ToString());
		GLMisc.SetText(trans_attr, "Attr_defence/label_attrNum", attributes.GetValue(CharacterAttribKey.Defence).ToString());
		GLMisc.SetActive(trans_lock, Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(curShowBuddy.ID) == null);
	}

	public void CallBack_OnClickToggleStartLevel()
	{
		if (toggle_attr.Index != 0)
		{
			Singleton<CatalogMgr>.Get().SetCurShowBuddyLevelMin();
			toggle_attr.SwitchTo(0, RefreshCatalog);
		}
	}

	public void CallBack_OnClickToggleFullLevel()
	{
		if (toggle_attr.Index != 1)
		{
			Singleton<CatalogMgr>.Get().SetCurShowBuddyLevelMax();
			toggle_attr.SwitchTo(1, RefreshCatalog);
		}
	}

	public void CallBack_OnClickSkillBtn()
	{
		GLMisc.SetActive(trans_catalog, in_enable: false);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogSkill });
		Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogSkill_RefreshData>()?.Invoke(Singleton<CatalogMgr>.Get().CurShowBuddy);
	}

	public void CallBack_OnClickTalentBtn()
	{
		Singleton<DataModelManager>.Get().GetModel<TalentModel>().CurrentBuddy = Singleton<CatalogMgr>.Get().CurShowBuddy;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogTalent });
	}

	public void CallBack_OnClickAwakeBtn()
	{
		GLMisc.SetActive(trans_catalog, in_enable: false);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CatalogAwaken });
		Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogAwake_RefreshData>()?.Invoke(Singleton<CatalogMgr>.Get().CurShowBuddy);
	}

	public void CallBack_OnClickDetailBtn()
	{
		GLMisc.SetActive(trans_catalog, in_enable: false);
		GLMisc.SetActive(trans_btnSwitch2D3D, in_enable: true);
	}

	public void CallBack_OnValueChange()
	{
		float y = (0.5f - silder_distance.value) * -3000f;
		uiTexture_character.transform.localPosition = new Vector3(0f, y, 0f);
	}

	public void CallBack_OnDragModel()
	{
		float val = uiTexture_character.transform.localPosition.y / 3000f + 0.5f;
		silder_distance.Set(val, notify: false);
	}

	public void Btn_switchModelLarge()
	{
		isLarge = !isLarge;
		SwitchModelLarge();
	}

	public void Btn_switch2DTo3D()
	{
		isShow2D = !isShow2D;
		Switch2DTo3D();
	}

	public override void CB_BottomBack()
	{
		if (trans_btnSwitch2D3D.gameObject.activeSelf)
		{
			isShow2D = false;
			Switch2DTo3D();
			GLMisc.SetActive(trans_catalog, in_enable: true);
			GLMisc.SetActive(trans_btnSwitch2D3D, in_enable: false);
		}
		else
		{
			base.CB_BottomBack();
			if (_mr != null && _mr.mi != null)
			{
				_mr.mi.ResetModelRotate();
			}
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
