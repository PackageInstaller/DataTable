using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgGetPet : FlymsgModule
{
	private const string txt_key = "txt_key";

	private const string txt_name = "txt_name";

	private const string grade = "grade";

	private const string module_pixelIcon = "module_pixelIcon";

	private const string icon_grade_rank = "icon_grade_rank";

	private const string img_icon = "img_icon";

	private const string sliderDetail = "sliderDetail";

	private const string active_PetGetHint = "active_PetGetHint";

	private const string active_ShortKey = "active_ShortKey";

	private const string onClick_close = "onClick_close";

	private const string crownIcon = "crownIcon";

	private const string cellItemElement = "cellItemElement";

	private const string expProgress = "expProgress";

	private const string active_tip = "active_tip";

	private const string imgAvatar = "imgAvatar";

	private LuaTable m_PetItem;

	private PetData m_PetData;

	private LTextMeshProUGUI m_TxtPetName;

	private RectTransform m_ImgBgTrans;

	private ModulePixelIcon m_ModulePixelIcon;

	private PlayableDirector m_Director;

	private UnityEvent m_UnityEvent;

	private SignalReceiver m_SignalReceiver;

	private SignalAsset m_SignalAsset;

	private Tween m_CountdownTween;

	private RectTransform m_RectGamepadKey;

	private FlymsgPetCatalog_CellGene m_CellGene;

	private FlymsgPetCatalog_ReportRewardTimes m_ReportRewardTimes;

	private int m_TimerClose;

	private bool m_ClickClose;

	private ulong m_Guid;

	private int m_LatestFrame = -1;

	private float m_FronzeTimeSecond;

	private const float FronzeTimeSecond_GeneProgress = 4.2f;

	private const float FronzeTimeSecond_Gene = 3.5f;

	public override void Created()
	{
		base.Created();
		m_TxtPetName = bind.GetComponent<LTextMeshProUGUI>("txt_petName");
		m_ImgBgTrans = bind.GetComponent<RectTransform>("img_bgTrans");
		m_Director = bind.GetComponent<PlayableDirector>("playableDirector");
		m_SignalReceiver = bind.GetComponent<SignalReceiver>("receiver_timeline");
		m_ModulePixelIcon = AddModule<ModulePixelIcon, GameObject>(this, bind.Get<UIBinding>("module_pixelIcon").gameObject);
		bind.SetAction("onClick_close", Jump);
		m_CellGene = AddModule<FlymsgPetCatalog_CellGene, GameObject>(this, bind.Get<UIBinding>("cellItemElement").gameObject);
		m_RectGamepadKey = bind.GetComponent<RectTransform>("rect_gamepadKey");
		m_ReportRewardTimes = AddModule<FlymsgPetCatalog_ReportRewardTimes, GameObject>(this, bind.Get<UIBinding>("expProgress").gameObject);
	}

	protected override void SetData(object data)
	{
		if (data is LuaTable petItem)
		{
			m_PetItem = petItem;
			m_Guid = m_PetItem.SafeGet<ulong>("guid");
			RefreshPetData();
		}
	}

	private void RefreshPetData()
	{
		m_PetData = ((m_Guid != 0) ? StoreManager.GetStore<PetStore>().GetPet(m_Guid) : null);
	}

	private int GetConfigId()
	{
		if (m_PetData != null)
		{
			return m_PetData.configId;
		}
		return m_PetItem?.SafeGet<int>("id") ?? 0;
	}

	private int GetSpecialType()
	{
		if (m_PetData != null)
		{
			return (int)m_PetData.IsSpecialPet();
		}
		return m_PetItem?.SafeGet<int>("special") ?? 0;
	}

	private string GetPetPixelIconPath(TDPet petTpl, int special)
	{
		if (special != 0 && petTpl.petPixelIconSp != null && petTpl.petPixelIconSp.Count > 0)
		{
			List<string> list = petTpl.petPixelIconSp.get_Item(0);
			int num = special - 1;
			if (list != null && num >= 0 && num < list.Count && !string.IsNullOrEmpty(list.get_Item(num)))
			{
				return list.get_Item(num);
			}
		}
		if (petTpl.petPixelIcon == null || petTpl.petPixelIcon.Length == 0)
		{
			return string.Empty;
		}
		return petTpl.petPixelIcon[0];
	}

	public override void OnShow()
	{
		if (m_LatestFrame == Time.frameCount)
		{
			return;
		}
		m_LatestFrame = Time.frameCount;
		base.OnShow();
		bind.SetFloat("sliderDetail", 1f);
		AudioManager.Play("Play_SFX_System_HUD_General_Hint_L");
		bind.SetString("txt_key", TDWordsTable.Get("notice_kibo_detail_toread"));
		InitAsyncImageLoad();
		RefreshPetData();
		m_ReportRewardTimes.SetData(m_PetData);
		if (m_Guid == 0L)
		{
			CloseFlymsg();
			return;
		}
		if (StoreManager.GetStore<PetStore>().GetPet(m_Guid) == null)
		{
			CloseFlymsg();
			return;
		}
		LuaTable luaTable = LuaShitManager.L_PetStore.DoFunc<LuaTable, LuaTable>("getPetOriginalProperty", m_PetItem);
		int num = luaTable.Get<int>("gradeRank");
		if (num == 0)
		{
			CloseFlymsg();
			return;
		}
		TDPetGrade data = TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetData(num);
		int specialType = GetSpecialType();
		int configId = GetConfigId();
		int num2 = m_PetData?.lv ?? m_PetItem.SafeGet<int>("lv");
		string text = m_PetData?.petName;
		if (string.IsNullOrEmpty(text))
		{
			text = m_PetItem.SafeGet<string>("pet_name");
		}
		float x = Mathf.Clamp(m_TxtPetName.preferredWidth - 104f + 470f, 470f, 570f);
		string val = ((data.gradeScore == null || data.gradeScore.Length == 0) ? string.Empty : data.gradeScore[0]);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configId);
		string petPixelIconPath = GetPetPixelIconPath(data2, specialType);
		if (data.petPixelBase != null && data.petPixelBase.Length != 0)
		{
			_ = data.petPixelBase[0];
		}
		else
		{
			_ = string.Empty;
		}
		Match match = FlymsgPetCatalog.PixelIdRegex.Match(petPixelIconPath);
		string text2 = (match.Success ? match.Value : string.Empty);
		string path = "UI/Icon/Pet/tex_icon_pet_" + text2 + ".png";
		_ = $"OnShow gradeRank:{num},special:{specialType},configId:{configId},petName:{num2}.{text}";
		bind.SetString("icon_grade_rank", val);
		bind.SetString("grade", luaTable.Get<int>("grade").ToString());
		bind.SetString("txt_name", $"Lv.{num2} {text}");
		m_ImgBgTrans.sizeDelta = new Vector2(x, 60f);
		LoadImageAsync(bind.Get<LImage>("imgAvatar"), path);
		LoadImageAsync(bind.Get<LImage>("img_icon"), petPixelIconPath);
		FinishImageLoadSetup(OnLoadComplete, "moduleGetPet");
		FlymsgPetCatalog.SetCrownIcon(m_PetData, bind);
		m_CellGene.SetData(m_PetData);
		m_ClickClose = false;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			bind.SetBool("active_tip", val: true);
		}
		else
		{
			bind.SetBool("active_tip", val: false);
		}
		InputManager.AddLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
		if (!(m_RectGamepadKey == null) && GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.ELeftMsgKeyI, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, LuaShitManager.LuaConst.Get<LuaTable>("AnchorType").Get<int>("Middle"), m_RectGamepadKey, LuaCallMode.Self);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		FlymsgPetCatalog.SetDirectorFrozen(m_Director, frozen: false);
		m_UnityEvent?.RemoveAllListeners();
		m_UnityEvent = null;
		ClearSignalReaction();
		m_CountdownTween?.Kill();
		m_CountdownTween = null;
		StopTimer(ref m_TimerClose);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
	}

	private void StopTimer(ref int timerId)
	{
		if (timerId > 0)
		{
			TimerMgr.instance.Stop(timerId);
			timerId = 0;
		}
	}

	private void OnLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		try
		{
			m_ModulePixelIcon.SetGuidOrConfigId(m_Guid, GetConfigId(), GetSpecialType());
			m_ModulePixelIcon.OutLineShow();
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
		AudioManager.Play("Play_SFX_System_HUD_General_Qibo_Obtain_Left");
		m_Director.Stop();
		m_UnityEvent = new UnityEvent();
		m_UnityEvent.AddListener(OnReceivChangeSignal);
		PlayTrack();
	}

	private void OnReceivChangeSignal()
	{
		LImage sliderImage = bind.Get<LImage>("sliderDetail");
		if (!(sliderImage == null))
		{
			FlymsgPetCatalog.SetDirectorFrozen(m_Director, frozen: true);
			m_Director.time = m_FronzeTimeSecond;
			m_Director.Evaluate();
			float duration = TDGameTable.QueryFloat(ConstType.UI_KIBO_STARLINK_GET_PLAYTIME);
			m_CountdownTween?.Kill();
			bind.SetFloat("sliderDetail", 1f);
			bind.SetBool("active_PetGetHint", val: true);
			bind.SetBool("active_ShortKey", AppConfigManager.IsPcPlatformForUI);
			m_CountdownTween = DOTween.To(DetailGetter, DetailSetter, 0f, duration).SetEase(Ease.Linear).OnComplete(OnCountDownTweenComplete);
		}
		float DetailGetter()
		{
			if (!(sliderImage != null))
			{
				return 0f;
			}
			return sliderImage.fillAmount;
		}
		void DetailSetter(float value)
		{
			if (sliderImage != null)
			{
				sliderImage.fillAmount = value;
			}
		}
	}

	private void OnCountDownTweenComplete()
	{
		FlymsgPetCatalog.SetDirectorFrozen(m_Director, frozen: false);
		m_TimerClose = TimerMgr.instance.Once(OnTimerClose, 0.3f, "timerClose");
	}

	private void OnTimerClose(float t)
	{
		m_TimerClose = 0;
		CloseFlymsg();
	}

	private void PlayTrack()
	{
		IEnumerable<TrackAsset> rootTracks = (m_Director.playableAsset as TimelineAsset).GetRootTracks();
		string text = "StarLink";
		string text2 = (m_ReportRewardTimes.m_hasReportReward ? "Progress&Gene" : "Gene");
		m_FronzeTimeSecond = (m_ReportRewardTimes.m_hasReportReward ? 4.2f : 3.5f);
		foreach (TrackAsset item in rootTracks)
		{
			if (item.name == text)
			{
				item.muted = false;
				foreach (TrackAsset childTrack in item.GetChildTracks())
				{
					if (childTrack.name == text2)
					{
						BindSignalFromTrack(childTrack);
						childTrack.muted = false;
					}
					else
					{
						childTrack.muted = true;
					}
				}
			}
			else
			{
				item.muted = true;
			}
		}
		m_Director.Play();
	}

	private void ClearSignalReaction()
	{
		if (!(m_SignalReceiver == null) && !(m_SignalAsset == null))
		{
			if (m_SignalReceiver.GetReaction(m_SignalAsset) != null)
			{
				m_SignalReceiver.Remove(m_SignalAsset);
			}
			m_SignalAsset = null;
		}
	}

	private void OnLeftMsgKeyI(bool isPress)
	{
		if ((isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.ELeftMsgKeyI)) && LuaShitManager.ShortCutManager.DoFunc<bool>("getIsShortCutAllow"))
		{
			Jump();
		}
	}

	private void Jump()
	{
		LuaTable targetPetItem;
		if (AzurWorld.PriorityQueueManager.JumpEnabled() && !m_ClickClose && !UIManager.IsPageOpeningOrOpened("pagePetCatalogDetail") && !AzurWorld.DungeonMgr.CheckIsDungeonScene() && !AzurWorld.abyssMgr.isInAbyss)
		{
			m_ClickClose = true;
			ulong guid = m_Guid;
			targetPetItem = LuaShitManager.L_PetStore.DoFunc<ulong, LuaTable>("getPetItem", guid);
			if (targetPetItem == null)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.Get("notice_kibo_can_not_get_info"));
				return;
			}
			CloseFlymsg();
			LuaShitManager.PetManager.DoAction<Action<Texture2D>>("getTempRenderTexture", OnGetTempRenderTexture);
		}
		void OnGetTempRenderTexture(Texture2D tex)
		{
			if (!UIManager.IsPageOpeningOrOpened("pagePetCatalogDetail"))
			{
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("pet", targetPetItem);
				luaTable.Set("showType", 1);
				luaTable.Set("texture", tex);
				UIManager.Open("pageGetPet", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
			}
		}
	}

	private void BindSignalFromTrack(TrackAsset root)
	{
		m_SignalAsset = FlymsgPetCatalog.BindSignalFromTrack(root, "signal_change");
		FlymsgPetCatalog.BindSignalReaction(m_SignalReceiver, m_SignalAsset, m_UnityEvent);
	}
}
