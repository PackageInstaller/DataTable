using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeScienceEnter")]
public class PageHomeScienceEnter : Page
{
	protected const string ONCLICK_TYPE2 = "onclick_type2";

	protected const string ONCLICK_TYPE3 = "onclick_type3";

	protected const string ONCLICK_TYPE1 = "onclick_type1";

	protected const string NUM_1 = "num_1";

	protected const string NUM_2 = "num_2";

	protected const string NUM_3 = "num_3";

	protected const string PROGRESS_1 = "progress_1";

	protected const string PROGRESS_2 = "progress_2";

	protected const string PROGRESS_3 = "progress_3";

	protected LButtonBinderWrap<UnityAction> m_onclickType2;

	protected LButtonBinderWrap<UnityAction> m_onclickType3;

	protected LButtonBinderWrap<UnityAction> m_onclickType1;

	protected LTextMeshProUGUIBinderWrap<string> m_num1;

	protected LTextMeshProUGUIBinderWrap<string> m_num2;

	protected LTextMeshProUGUIBinderWrap<string> m_num3;

	protected LSliderBinderWrapFloat m_progress1;

	protected LSliderBinderWrapFloat m_progress2;

	protected LSliderBinderWrapFloat m_progress3;

	protected const string ROOT_TRANS = "rootTrans";

	protected const string ANIMATION_1 = "animation_1";

	protected const string ANIMATION_2 = "animation_2";

	protected const string ANIMATION_3 = "animation_3";

	protected const string IMG_BG = "img_Bg";

	protected RectTransform m_rootTrans;

	protected LAnimation m_animation1;

	protected LAnimation m_animation2;

	protected LAnimation m_animation3;

	protected LImage m_imgBg;

	public static readonly string Name = "pageHomeScienceEnter";

	private const int TOP_LAYER = 15;

	private const string HOME_SCIENCE_PRE_PATH = "Timeline/UI/HomeScience/pre_Home_Technology_Homelv{0}.prefab";

	private const string ANIMATIONIN = "anim_science_enter_cell";

	private const string BGIMAGEPATH = "Assets/ResourcesAssets/UI/Texture/HomeScience/tex_homescience_bg0{0}__z81.jpg";

	private GameObject m_cameraPre;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rootTrans = bind.GetComponent<RectTransform>("rootTrans");
		m_animation1 = bind.GetComponent<LAnimation>("animation_1");
		m_animation2 = bind.GetComponent<LAnimation>("animation_2");
		m_animation3 = bind.GetComponent<LAnimation>("animation_3");
		m_imgBg = bind.GetComponent<LImage>("img_Bg");
		m_onclickType2 = new LButtonBinderWrap<UnityAction>("onclick_type2", bind);
		m_onclickType3 = new LButtonBinderWrap<UnityAction>("onclick_type3", bind);
		m_onclickType1 = new LButtonBinderWrap<UnityAction>("onclick_type1", bind);
		m_num1 = new LTextMeshProUGUIBinderWrap<string>("num_1", bind);
		m_num2 = new LTextMeshProUGUIBinderWrap<string>("num_2", bind);
		m_num3 = new LTextMeshProUGUIBinderWrap<string>("num_3", bind);
		m_progress1 = new LSliderBinderWrapFloat("progress_1", bind);
		m_progress2 = new LSliderBinderWrapFloat("progress_2", bind);
		m_progress3 = new LSliderBinderWrapFloat("progress_3", bind);
	}

	public override void Created()
	{
		m_onclickType1.Add = () =>
		{
			OpenPageHomeScience(1);
		};
		m_onclickType2.Add = () =>
		{
			OpenPageHomeScience(2);
		};
		m_onclickType3.Add = () =>
		{
			OpenPageHomeScience(3);
		};
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (GetIsTopLayer(options) && m_rootTrans != null)
		{
			m_rootTrans.gameObject.layer = 15;
		}
		ulong num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		string key = $"pageHomeScienceEnter_{num}";
		int nextDayTime = GetNextDayTime(TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")));
		PlayerPrefsUtility.SetInt(key, nextDayTime);
		GameAudioManager.PlaySound("Play_SFX_System_UI_Tech_Menu_Open");
		InitPage();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<ETechnologyEvent>.instance.RegisterEvent(ETechnologyEvent.SyncTechTypeInfo, OnTechnologyEvent);
		EventAdapter<ETechnologyEvent>.instance.RegisterEvent(ETechnologyEvent.SyncTechInfo, OnTechnologyEvent);
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<ETechnologyEvent>.instance.UnregisterEvent(ETechnologyEvent.SyncTechTypeInfo, OnTechnologyEvent);
		EventAdapter<ETechnologyEvent>.instance.UnregisterEvent(ETechnologyEvent.SyncTechInfo, OnTechnologyEvent);
		GameAudioManager.PlaySound("Play_SFX_System_UI_Tech_Menu_Close");
	}

	private void LoadVirtualCamera()
	{
		if (AzurWorld.HomeMgr != null && AzurWorld.HomeMgr.isInHome)
		{
			int num = ((AzurWorld.HomeMgr.OnGetHomeLevel() <= 1) ? 1 : 2);
			string address = $"Timeline/UI/HomeScience/pre_Home_Technology_Homelv{num}.prefab";
			m_cameraPre = PrefabManager.Instance.Instantiate(address, EAssetOperationModule.Home);
			AzurWorld.HUDMgr?.SetAllVisible(visible: false, "pageHomeScienceEnter");
		}
	}

	private void UnloadVirtualCamera()
	{
		if (m_cameraPre != null)
		{
			PrefabManager.Instance.Destroy(m_cameraPre);
			m_cameraPre = null;
		}
		AzurWorld.HUDMgr?.SetAllVisible(visible: true, "pageHomeScienceEnter");
	}

	private void InitPage()
	{
		m_imgBg.LoadSprite($"Assets/ResourcesAssets/UI/Texture/HomeScience/tex_homescience_bg0{AzurWorld.HomeMgr.SceneModule.OnGetHomeLevel()}__z81.jpg", isAtlas: false);
		Refresh();
		m_animation1.playAnimation = "anim_science_enter_cell";
		m_animation2.playAnimation = "anim_science_enter_cell";
		m_animation3.playAnimation = "anim_science_enter_cell";
	}

	private void OnTechnologyEvent(ETechnologyEvent id, VarList args)
	{
		Refresh();
	}

	private void Refresh()
	{
		TechnologyStore store = TechnologyStore.GetStore();
		int validActivatedTechnologyNumByType = store.GetValidActivatedTechnologyNumByType(1);
		int validActivatedTechnologyNumByType2 = store.GetValidActivatedTechnologyNumByType(2);
		int validActivatedTechnologyNumByType3 = store.GetValidActivatedTechnologyNumByType(3);
		m_num1.Value = validActivatedTechnologyNumByType.ToString();
		m_num2.Value = validActivatedTechnologyNumByType2.ToString();
		m_num3.Value = validActivatedTechnologyNumByType3.ToString();
		float value = (float)validActivatedTechnologyNumByType / (float)store.GetTechnologyNodeNumByType(1);
		float value2 = (float)validActivatedTechnologyNumByType2 / (float)store.GetTechnologyNodeNumByType(2);
		float value3 = (float)validActivatedTechnologyNumByType3 / (float)store.GetTechnologyNodeNumByType(3);
		m_progress1.Value = value;
		m_progress2.Value = value2;
		m_progress3.Value = value3;
	}

	private void OpenPageHomeScience(int selectId)
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_TechLine_Click");
		UIManager.Open("pageHomeScienceMain", new PageHomeScienceMainOptions
		{
			selectType = selectId,
			isTopLayer = false,
			isFromEnterPage = true
		});
	}

	private static int GetNextDayTime(int hour)
	{
		DateTime dateTime = TimeUtility.TimestampToDateTime(TimeUtility.NowServer);
		if (dateTime.Hour >= hour)
		{
			dateTime = dateTime.AddDays(1.0);
		}
		return (int)TimeUtility.DateTimeToTimestamp(new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, hour, 0, 0));
	}

	private static bool GetIsTopLayer(UIOptions uiOptions)
	{
		if (uiOptions is PageHomeScienceEnterOptions pageHomeScienceEnterOptions)
		{
			return pageHomeScienceEnterOptions.isTopLayer;
		}
		if (uiOptions is LuaUIOptions { table: not null, table: var table } && table.ContainsKey("isTopLayer"))
		{
			return table.Get<bool>("isTopLayer");
		}
		return false;
	}

	public bool Check(UIOptions options)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(702);
	}
}
