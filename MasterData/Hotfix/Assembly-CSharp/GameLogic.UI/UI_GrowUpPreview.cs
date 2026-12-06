using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_GrowUpPreview : UIBase
{
	private static readonly string GROWUP_TRAIT_BG_PATH = "GrowupTraitBg";

	private static readonly string TRAIT_BG_PREFIX = "board_";

	private static readonly string GROWUP_USAGE_LABEL = "Growup";

	[Header("角色模型")]
	public UITexture uiTexture_character;

	[Header("角色特质背景")]
	public UITexture uiTexture_traitBg;

	[Header("角色基础信息")]
	public UILabel uilabel_level;

	public UILabel uILabel_levelText;

	public UILabel uilabel_name;

	public UILabel uilabel_subName;

	public UI2DSprite sprite_trait;

	public UI2DSprite sprite_element;

	public Transform[] trans_starList = new Transform[5];

	public UIComponent_buddy uicomp_buddy;

	private Ctrl_Growup _ctrl_growup;

	private ModelImageMgr.ModelRoot _mr;

	private UIPage_Character _uiPage_character;

	private bool _freezed;

	private Buddy _buddy;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Preview_OpenGrowUp>(CallBack_RefreshUI);
		_uiPage_character = arrUIPage[0] as UIPage_Character;
		_ctrl_growup = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Growup>();
		PlayAnim("Cloud", "CloudLoop");
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Preview_OpenGrowUp>(CallBack_RefreshUI);
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (gameObject.layer == 8 && _freezed)
		{
			MonoSingleton<ModelImageMgr>.Get().Record(_mr);
			_freezed = false;
		}
		else if (gameObject.layer != 8 && !_freezed)
		{
			MonoSingleton<ModelImageMgr>.Get().Freeze(_mr);
			_freezed = true;
		}
	}

	public void CB_ClickLock()
	{
		CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText140"));
	}

	public void CB_OpenCharacterView()
	{
		CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.SystemNotOpen));
	}

	public void CB_SwitchDim()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Name_FloatText.SystemNotOpen,
			string.Empty
		});
	}

	public void CB_GotoSkillOverview()
	{
		if (_buddy != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SkillUpgrade });
			Character bindChar = _buddy.BindChar;
			Dictionary<int, Skill> skillDict = bindChar.SkillSystem.SkillDict;
			List<GameData_Skill> buddySkillIDs = bindChar.SkillSystem.GetBuddySkillIDs();
			List<Skill> list = new List<Skill>();
			for (int i = 0; i < buddySkillIDs.Count; i++)
			{
				Skill value = null;
				skillDict.TryGetValue(buddySkillIDs.get_Item(i).ID, out value);
				list.Add(value);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_SkillUpgrade_UpdateBaseInfo>()?.Invoke(_buddy, list);
		}
	}

	private void CallBack_RefreshUI(int buddyId)
	{
		_buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(buddyId, isMax: true);
		if (_buddy != null)
		{
			CallBack_InitModel();
			CallBack_RefreshBaseInfo();
			CallBack_RefreshTrait();
			CallBack_PlayAction();
			_uiPage_character.RefreshPreviewUI(_buddy);
		}
	}

	private void CallBack_InitModel()
	{
		GameData_Model defaultModelOfBuddy = DataMisc.GetDefaultModelOfBuddy(_buddy.ID);
		if (defaultModelOfBuddy != null)
		{
			int modelImageGrowup = defaultModelOfBuddy.modelImageGrowup;
			GameData_ModelImage data = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(modelImageGrowup);
			if (data != null)
			{
				(int, int) pixelDimension = MonoSingleton<GUIRoot>.Get().GetPixelDimension(uiTexture_character.width, uiTexture_character.height);
				int item = pixelDimension.Item1;
				int item2 = pixelDimension.Item2;
				_mr = MonoSingleton<ModelImageMgr>.Get().RefreshMI(data, defaultModelOfBuddy.ID, PrefabName, GROWUP_USAGE_LABEL, ModelType.Show, item, item2, (bool stage) =>
				{
					if (!stage)
					{
						MonoSingleton<ModelImageMgr>.Get().SetModelImageConvert2SRGB(active: true);
					}
				});
			}
		}
		if (_mr != null && _mr.mi != null)
		{
			uiTexture_character.mainTexture = _mr.mi.tex;
		}
		else
		{
			uiTexture_character.mainTexture = null;
		}
		PlayAnim("BuddySwitchBg", "LayerSwitch");
	}

	private void CallBack_RefreshTrait()
	{
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(_buddy.ID);
		if (data != null)
		{
			int num = GLMisc.ParseStringToInt(data.element_type);
			uiTexture_traitBg.mainTexture = GLMisc.LoadUITexture(TRAIT_BG_PREFIX + num, GROWUP_TRAIT_BG_PATH);
		}
	}

	private void CallBack_PlayAction()
	{
		if (_buddy.Data != null)
		{
			GameData_Model defaultModelOfBuddy = DataMisc.GetDefaultModelOfBuddy(_buddy.Data.ID);
			if (defaultModelOfBuddy != null)
			{
				_mr.PlayAction(defaultModelOfBuddy.growupAction);
			}
		}
	}

	private void CallBack_RefreshBaseInfo()
	{
		int iD = _buddy.ID;
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(iD);
		if (data == null)
		{
			return;
		}
		int buddyLvEdge = DataMisc.GetBuddyLvEdge(iD, _buddy.LevelBreak);
		GLMisc.SetText(uilabel_level, buddyLvEdge + "/ " + buddyLvEdge);
		int type = GLMisc.ParseStringToInt(data.element_type);
		Color elementColor = CommonColor.GetElementColor(type);
		GLMisc.SetText(uilabel_name, data.name);
		GLMisc.SetText(uilabel_subName, data.nameSub, elementColor);
		GLMisc.SetUI2DSprite(sprite_element, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type));
		GLMisc.SetColor(sprite_element, elementColor);
		Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("Trait" + data.attackType);
		GLMisc.SetUI2DSprite(sprite_trait, sprite);
		GameData_CharacterPlayer data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(iD);
		if (data2 != null)
		{
			for (int i = 0; i < trans_starList.Length; i++)
			{
				GLMisc.SetActive(trans_starList[i], i < data2.buddyStar);
			}
			uicomp_buddy.RefreshData(_buddy);
		}
	}

	public void CallBack_ClickTraitBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AttributeDetails });
		Singleton<SignalManager>.Get().Find<Signal_UIPop_AttributeDetails_InitPanel>()?.Invoke(0, _buddy);
	}

	public void CallBack_ClickElementBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AttributeDetails });
		Singleton<SignalManager>.Get().Find<Signal_UIPop_AttributeDetails_InitPanel>()?.Invoke(1, _buddy);
	}
}
