using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CharacterView : UIBase
{
	private static readonly string GROWUP_TRAIT_BG_PATH = "GrowupTraitBg";

	private static readonly string TRAIT_BG_PREFIX = "board_";

	[Header("2D")]
	public Transform trans_panel2D;

	public UILabel label_2d3d;

	[Header("3D")]
	public Transform trans_panel3D;

	public UITexture uiTex_bodyTex;

	public UITexture uiTexture_character;

	public Transform trans_switchLarge;

	public Transform trans_3dTouchSensor;

	[Header("角色特质背景")]
	public UITexture uiTexture_traitBg;

	[Header("滑动条")]
	public Transform trans_slider;

	public UISlider silder_distance;

	private GameData_CharacterPlayer _buddyData;

	private ModelImageMgr.ModelRoot _mr;

	private bool isShow2D;

	private bool isLarge;

	private float LARGE_SIZE = 1f;

	private static readonly string CHARACTERVIEW_USAGE_LABEL = "CharacterView";

	public override void Init()
	{
		base.Init();
		silder_distance.value = 0.5f;
		LARGE_SIZE = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_CHARACTER_LARGE_SIZE);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_Character__ViweInitPanel>(InitPanel);
		MonoSingleton<ModelImageMgr>.Get().MoveCamera(Vector3.zero, 0f);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_Character__ViweInitPanel>(InitPanel);
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
	}

	private void InitPanel(GameData_CharacterPlayer in_buddyData)
	{
		_buddyData = in_buddyData;
		if (_buddyData == null)
		{
			closeMe();
			return;
		}
		RefreshModel();
		Switch2DTo3D();
		SwitchModelLarge();
	}

	private void RefreshModel()
	{
		GameData_Model defaultModelOfBuddy = DataMisc.GetDefaultModelOfBuddy(_buddyData.ID);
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
		GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(_buddyData.ID);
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
		base.CB_BottomBack();
		if (_mr != null && _mr.mi != null)
		{
			_mr.mi.ResetModelRotate();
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
