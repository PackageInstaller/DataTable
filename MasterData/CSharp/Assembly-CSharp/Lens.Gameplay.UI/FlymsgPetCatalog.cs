using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgPetCatalog : FlymsgModule
{
	public enum EPetCatalogState
	{
		LevelUp,
		FirstMeet
	}

	private const string module_pixelIcon = "module_pixelIcon";

	private const string txt_name = "txt_name";

	private const string go_isNew = "go_isNew";

	private const string img_taskLevel = "img_taskLevel";

	private const string txt_taskLevel = "txt_taskLevel";

	private const string txt_taskExp = "txt_taskExp";

	private const string sliderExp = "sliderExp";

	private const string topInfoActive = "topInfoActive";

	private const string ratingImgActive = "ratingImgActive";

	private const string activeIconEffect = "activeIconEffect";

	private const string activeBaseEffect = "activeBaseEffect";

	private const string starBlue = "starBlue";

	private const string starMax = "starMax";

	private const string active_PetGetHint = "active_PetGetHint";

	private const string active_Key = "active_Key";

	private const string sliderDetail = "sliderDetail";

	private const string txt_key = "txt_key";

	private const string crownIcon = "crownIcon";

	private const string onClick_close = "onClick_close";

	private const string go_btn = "go_btn";

	private const string go_shortKeyHint = "go_shortKeyHint";

	private const string slider_countDown = "slider_countDown";

	private const string ICON_PC = "icon_pc";

	private const string ICON_GAMEPAD = "icon_gamepad";

	private const string SHORTCUT_KEY = "MainLeftMsgKeyI";

	private const int MaxCatalogLevel = 10;

	public static readonly Regex PixelIdRegex = new Regex("[a-zA-Z]*\\d+");

	private double m_ExpNumCache;

	private int m_TimerCountDown;

	private int m_TimerClose;

	private TDIconographyLevel m_IconographyLevel;

	private PlayableDirector m_Director;

	private UnityEvent m_UnityEvent_Event;

	private UnityEvent m_UnityEvent_Change;

	private SignalReceiver m_SignalReceiver;

	private SignalAsset m_SignalAsset_Event;

	private SignalAsset m_SignalAsset_Change;

	private ModulePixelIcon m_ModulePixelIcon;

	private TrailRenderer[] m_TrailRenderers;

	private ParticleSystem[] m_WorldSpaceParticles;

	private Tween m_Tween1;

	private Tween m_Tween2;

	private Tween m_TweenCountDown;

	private Sequence m_LevelUpSequence;

	public const float tick_FlowEndToClose = 0.3f;

	private const float tick_OldExpChange = 1f;

	private const float tick_LevelReset = 0.0666f;

	private const float tick_LevelChange = 0.1665f;

	private const float tick_NewExpChange = 0.5f;

	private float tick_SignalChangeCountDown = 2f;

	private int m_OldLv;

	private int m_NewExp;

	private int m_OldExp;

	private int m_CatalogLv;

	private int m_PetId;

	private bool m_IsNew;

	private bool m_SignalChangeHandled;

	private float m_SpendTime;

	private float m_BeginTime;

	private double m_SignalEventTime;

	private double m_SignalChangeTime;

	private double m_SelectedBranchEndTime;

	private float m_NewExpChangeDuration = 0.5f;

	private EPetCatalogState m_PetCatalogState;

	private bool m_ClickClose;

	private RectTransform m_iconPc;

	private RectTransform m_iconGamepad;

	private object m_shortcutConfig = new object();

	public override void Created()
	{
		base.Created();
		m_Director = bind.GetComponent<PlayableDirector>("playableDirector");
		m_SignalReceiver = bind.GetComponent<SignalReceiver>("receiver_timeline");
		m_ModulePixelIcon = AddModule<ModulePixelIcon, GameObject>(this, bind.Get<UIBinding>("module_pixelIcon").gameObject);
		CacheWorldSpaceFx();
		bind.SetAction("onClick_close", Jump);
		m_iconPc = bind.Get<RectTransform>("icon_pc");
		m_iconGamepad = bind.Get<RectTransform>("icon_gamepad");
	}

	protected override void SetData(object data)
	{
		if (data is LuaTable luaTable)
		{
			m_OldLv = luaTable.SafeGet<int>("oldLv");
			m_NewExp = luaTable.SafeGet<int>("newExp");
			m_OldExp = luaTable.SafeGet<int>("oldExp");
			m_CatalogLv = luaTable.SafeGet<int>("catalogLv");
			m_PetId = luaTable.SafeGet<int>("petId");
			m_SpendTime = luaTable.SafeGet<float>("spendTime");
			m_IsNew = luaTable.SafeGet<bool>("isNew");
			LuaShitManager.L_CatalogStore.DoFunc<LuaTable>("getPetCatalog");
			m_IconographyLevel = TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetDataByPetID(m_PetId, m_OldLv);
			m_PetCatalogState = (m_IsNew ? EPetCatalogState.FirstMeet : EPetCatalogState.LevelUp);
			bind.SetBool("go_btn", m_IsNew);
			bind.SetBool("go_shortKeyHint", m_IsNew);
			tick_SignalChangeCountDown = (m_IsNew ? TDGameTable.GetData("FIRSTMEET_FLYMSG_LENGTH").floatVal : TDGameTable.GetData("PETCATALOG_FLYMSG_LENGTH").floatVal);
			string.Format("星结奇波左插,图鉴 petName:{0},isLvChange:{1},oldLv:{2},newExp:{3},oldExp:{4},catalogLv:{5},petId:{6},m_spendTime:{7}", "petName", true, m_OldLv, m_NewExp, m_OldExp, m_CatalogLv, m_PetId, m_SpendTime);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InputManager.AddLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, AcceptShort);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_PetCatalogState == EPetCatalogState.LevelUp)
		{
			bool flag = false;
			foreach (KeyValuePair<ulong, PetData> item in StoreManager.GetStore<PetStore>().GetOwnPetDic())
			{
				PetData value = item.Value;
				if (value != null && value.configId == m_PetId && DataUtil.GetUuid2FightObjType(value.guid) == 2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				CloseFlymsg();
				return;
			}
		}
		if (m_iconGamepad != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", m_shortcutConfig, "MainLeftMsgKeyI", 5, m_iconGamepad, Vector3.zero, 1f);
		}
		RefreshIconActive();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InitAsyncImageLoad();
		m_ClickClose = false;
		RectTransform rectTransform = bind.Get<RectTransform>("go_isNew");
		if (rectTransform != null)
		{
			rectTransform.gameObject.SetActive(m_PetCatalogState == EPetCatalogState.FirstMeet);
		}
		bind.SetFloat("slider_countDown", 1f);
		bind.SetString("txt_key", TDWordsTable.Get("notice_kibo_detail_toread"));
		string value2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_PetId).name.value;
		if (m_PetCatalogState == EPetCatalogState.LevelUp && m_OldLv > 0)
		{
			LImage lImage = bind.Get<LImage>("img_taskLevel");
			if (lImage != null && m_IconographyLevel != null && m_IconographyLevel.iconparticulars != null && m_IconographyLevel.iconparticulars.Length != 0)
			{
				LoadImageAsync(lImage, m_IconographyLevel.iconparticulars[0]);
			}
			else
			{
				MJLog.LogError("LoadImageAsync taskLevelImg error", ELogModule.UIMgr);
			}
		}
		bind.SetBool("active_PetGetHint", val: false);
		bind.SetBool("active_Key", val: false);
		bind.SetBool("topInfoActive", val: true);
		bind.SetBool("ratingImgActive", val: false);
		bind.SetBool("activeIconEffect", val: false);
		bind.SetBool("activeBaseEffect", val: false);
		bind.SetString("txt_name", value2);
		try
		{
			m_ModulePixelIcon.SetConfigId(m_PetId);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
		FinishImageLoadSetup(OnAsyncLoadComplete, "modulePetCatalog");
	}

	public static void SetCrownIcon(PetData petData, BindDataComponent bindData)
	{
		string text = string.Empty;
		if (petData != null)
		{
			TDPetTalent petTalentByGrade = GetPetTalentByGrade(petData);
			if (petTalentByGrade != null && petTalentByGrade.pixelIcon != null && petTalentByGrade.pixelIcon.Length != 0)
			{
				text = petTalentByGrade.pixelIcon[0];
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			bindData.Get<LImage>("crownIcon").gameObject.SetActive(value: false);
		}
		else
		{
			bindData.SetString("crownIcon", text);
		}
	}

	public override void OnClose()
	{
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, AcceptShort);
		if (m_Director != null)
		{
			m_Director.stopped -= OnFirstMeetDirectorStopped;
			m_Director.Stop();
		}
		ClearWorldSpaceFx();
		m_SignalChangeHandled = false;
		base.OnClose();
		SetDirectorFrozen(m_Director, frozen: false);
		if (m_UnityEvent_Event != null)
		{
			m_UnityEvent_Event.RemoveAllListeners();
		}
		m_UnityEvent_Event = null;
		if (m_SignalReceiver != null)
		{
			if (m_SignalAsset_Event != null)
			{
				m_SignalReceiver.Remove(m_SignalAsset_Event);
				m_SignalAsset_Event = null;
			}
			if (m_SignalAsset_Change != null)
			{
				m_SignalReceiver.Remove(m_SignalAsset_Change);
				m_SignalAsset_Change = null;
			}
		}
		TimerMgr.instance.Stop(m_TimerCountDown);
		TimerMgr.instance.Stop(m_TimerClose);
		ResetTween(m_Tween1);
		ResetTween(m_Tween2);
		ResetTween(m_TweenCountDown);
		if (m_LevelUpSequence != null)
		{
			m_LevelUpSequence.Kill();
			m_LevelUpSequence = null;
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", m_shortcutConfig);
	}

	private void ResetTween(Tween tween)
	{
		if (tween != null)
		{
			tween.Kill();
			tween = null;
		}
	}

	public override bool OnPause()
	{
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(name, out var uiView) && uiView.replay == 1)
		{
			LuaTable luaTable = ((!(options is FlymsgOptions flymsgOptions)) ? null : (flymsgOptions.data as LuaTable));
			if (luaTable != null)
			{
				float num = Time.time - m_BeginTime;
				if (num > 0f)
				{
					m_SpendTime += num;
					luaTable.Set("spendTime", m_SpendTime);
				}
			}
		}
		return base.OnPause();
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		m_UnityEvent_Change = new UnityEvent();
		m_UnityEvent_Change.AddListener(OnSignalChangeEmiit);
		if (m_PetCatalogState == EPetCatalogState.LevelUp)
		{
			m_UnityEvent_Event = new UnityEvent();
			m_UnityEvent_Event.AddListener(OnSignalEventEmiit);
			InitExpValue();
		}
		IEnumerable<TrackAsset> rootTracks = (m_Director.playableAsset as TimelineAsset).GetRootTracks();
		m_SignalChangeHandled = false;
		m_Director.stopped -= OnFirstMeetDirectorStopped;
		PlayTrack(rootTracks);
		if (m_PetCatalogState == EPetCatalogState.FirstMeet)
		{
			m_Director.stopped += OnFirstMeetDirectorStopped;
		}
		else
		{
			ScheduleExpChange();
		}
		AudioManager.Play("Play_SFX_System_HUD_General_Hint_L");
	}

	private void OnSignalEventEmiit()
	{
		PlayCatalogLevelProgress();
	}

	private void OnSignalChangeEmiit()
	{
		if (!m_SignalChangeHandled)
		{
			m_SignalChangeHandled = true;
			StartSignalChangeCountDown();
		}
	}

	private void StartSignalChangeCountDown()
	{
		SetDirectorFrozen(m_Director, frozen: true);
		if (m_Director != null)
		{
			m_Director.time = m_SignalChangeTime;
			m_Director.Evaluate();
		}
		ResetTween(m_TweenCountDown);
		float countDownValue = 1f;
		bind.SetFloat("slider_countDown", countDownValue);
		m_TweenCountDown = DOTween.To(() => countDownValue, (float value) =>
		{
			countDownValue = value;
			if (bind != null)
			{
				bind.SetFloat("slider_countDown", value);
			}
		}, 0f, tick_SignalChangeCountDown).SetEase(Ease.Linear).OnComplete(OnSignalChangeCountDownComplete);
	}

	private void OnSignalChangeCountDownComplete()
	{
		m_TweenCountDown = null;
		if (bind != null)
		{
			bind.SetFloat("slider_countDown", 0f);
		}
		SetDirectorFrozen(m_Director, frozen: false);
		float interval = 0.3f;
		if (m_PetCatalogState == EPetCatalogState.FirstMeet)
		{
			if (m_SelectedBranchEndTime <= 0.0)
			{
				return;
			}
			double num = ((m_Director != null) ? m_Director.time : m_SignalChangeTime);
			interval = Mathf.Max(0f, (float)(m_SelectedBranchEndTime - num));
		}
		TimerMgr.instance.Stop(m_TimerClose);
		m_TimerClose = TimerMgr.instance.Once(OnTimerClose, interval, "timerClose");
	}

	private void OnFirstMeetDirectorStopped(PlayableDirector director)
	{
		if (director == m_Director && m_PetCatalogState == EPetCatalogState.FirstMeet && m_SignalChangeHandled)
		{
			CloseFlymsg();
		}
	}

	private void PlayTrack(IEnumerable<TrackAsset> rootTracks)
	{
		m_Director.Stop();
		ClearWorldSpaceFx();
		m_SelectedBranchEndTime = 0.0;
		string text = "Catalog";
		string text2 = m_PetCatalogState switch
		{
			EPetCatalogState.LevelUp => "LevelUp", 
			EPetCatalogState.FirstMeet => "FirstMeet", 
			_ => "LevelUp", 
		};
		foreach (TrackAsset rootTrack in rootTracks)
		{
			if (rootTrack.name == text)
			{
				rootTrack.muted = false;
				foreach (TrackAsset childTrack in rootTrack.GetChildTracks())
				{
					if (childTrack.name == text2)
					{
						childTrack.muted = false;
						BindSignalFromTrack(childTrack);
					}
					else
					{
						childTrack.muted = true;
					}
				}
			}
			else
			{
				rootTrack.muted = true;
			}
		}
		m_Director.Play();
	}

	private void BindSignalFromTrack(TrackAsset root)
	{
		if (m_UnityEvent_Event != null)
		{
			m_SignalAsset_Event = BindSignalFromTrack(root, "signal_event", out m_SignalEventTime);
			BindSignalReaction(m_SignalReceiver, m_SignalAsset_Event, m_UnityEvent_Event);
		}
		else
		{
			m_SignalAsset_Event = null;
			m_SignalEventTime = 0.0;
		}
		m_SignalAsset_Change = BindSignalFromTrack(root, "signal_change", out m_SignalChangeTime);
		BindSignalReaction(m_SignalReceiver, m_SignalAsset_Change, m_UnityEvent_Change);
		m_SelectedBranchEndTime = GetBranchEndTime(root);
		if (m_PetCatalogState == EPetCatalogState.LevelUp)
		{
			double num = m_SignalChangeTime - m_SignalEventTime - 0.1665000021457672;
			m_NewExpChangeDuration = ((num > 0.0) ? ((float)num) : 0.5f);
		}
	}

	private static double GetBranchEndTime(TrackAsset root)
	{
		double num = root.end;
		foreach (TrackAsset childTrack in root.GetChildTracks())
		{
			num = Math.Max(num, GetBranchEndTime(childTrack));
		}
		return num;
	}

	public static SignalAsset BindSignalFromTrack(TrackAsset root, string emitterAssetName)
	{
		double emitterTime;
		return BindSignalFromTrack(root, emitterAssetName, out emitterTime);
	}

	private static SignalAsset BindSignalFromTrack(TrackAsset root, string emitterAssetName, out double emitterTime)
	{
		emitterTime = 0.0;
		foreach (TrackAsset childTrack in root.GetChildTracks())
		{
			if (!(childTrack is SignalTrack signalTrack))
			{
				continue;
			}
			int markerCount = signalTrack.GetMarkerCount();
			for (int i = 0; i < markerCount; i++)
			{
				SignalEmitter signalEmitter = signalTrack.GetMarker(i) as SignalEmitter;
				if (signalEmitter != null)
				{
					SignalAsset asset = signalEmitter.asset;
					if (asset != null && asset.name == emitterAssetName)
					{
						emitterTime = signalEmitter.time;
						return asset;
					}
				}
			}
		}
		return null;
	}

	public static void BindSignalReaction(SignalReceiver signalReceiver, SignalAsset asset, UnityEvent unityEvent)
	{
		if (!(signalReceiver == null) && !(asset == null))
		{
			if (signalReceiver.GetRegisteredSignals().Contains(asset))
			{
				signalReceiver.Remove(asset);
			}
			signalReceiver.AddReaction(asset, unityEvent);
		}
	}

	public static void SetDirectorFrozen(PlayableDirector director, bool frozen)
	{
		if (!(director == null))
		{
			PlayableGraph playableGraph = director.playableGraph;
			if (playableGraph.IsValid() && playableGraph.GetRootPlayableCount() != 0)
			{
				playableGraph.GetRootPlayable(0).SetSpeed(frozen ? 0.0 : 1.0);
			}
		}
	}

	private void CacheWorldSpaceFx()
	{
		m_TrailRenderers = gameObject.GetComponentsInChildren<TrailRenderer>(includeInactive: true);
		ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		List<ParticleSystem> list = new List<ParticleSystem>();
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			if (particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.World)
			{
				list.Add(particleSystem);
			}
		}
		m_WorldSpaceParticles = list.ToArray();
	}

	private void ClearWorldSpaceFx()
	{
		if (m_TrailRenderers != null)
		{
			TrailRenderer[] trailRenderers = m_TrailRenderers;
			foreach (TrailRenderer trailRenderer in trailRenderers)
			{
				if (!(trailRenderer == null))
				{
					trailRenderer.Clear();
					trailRenderer.enabled = false;
				}
			}
		}
		if (m_WorldSpaceParticles == null)
		{
			return;
		}
		ParticleSystem[] worldSpaceParticles = m_WorldSpaceParticles;
		foreach (ParticleSystem particleSystem in worldSpaceParticles)
		{
			if (particleSystem != null)
			{
				particleSystem.Clear(withChildren: false);
			}
		}
	}

	private void ScheduleExpChange()
	{
		float num = Mathf.Max(0f, (float)m_SignalEventTime - 1f);
		TimerMgr.instance.Stop(m_TimerCountDown);
		if (num <= 0f)
		{
			InitExpChange();
		}
		else
		{
			m_TimerCountDown = TimerMgr.instance.Once(OnTimerExpChange, num, "timerExpChange");
		}
	}

	private void OnTimerExpChange(float t)
	{
		InitExpChange();
	}

	private void InitExpChange()
	{
		InitExpValue();
		PlayAchievementAnim();
	}

	private void InitExpValue()
	{
		m_ExpNumCache = m_OldExp;
		bind.SetBool("starBlue", m_OldLv != 10);
		bind.SetBool("starMax", m_OldLv == 10);
		bind.SetString("img_taskLevel", m_IconographyLevel.iconparticulars[0]);
		bind.SetString("txt_taskLevel", m_IconographyLevel.text.value);
		bind.SetString("txt_taskExp", BuildExpText(m_OldExp, m_IconographyLevel.exp));
		bind.SetFloat("sliderExp", (float)m_OldExp / (float)m_IconographyLevel.exp);
	}

	private static string BuildExpText(int cur, int max)
	{
		return cur + "/" + max;
	}

	private static string BuildExpText(double cur, int max)
	{
		return cur + "/" + max;
	}

	private static TDPetTalent GetPetTalentByGrade(PetData petData)
	{
		TDPetTalent result = TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetData(1);
		if (petData == null)
		{
			return result;
		}
		List<Comprehension> comprehension = petData.comprehension;
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		if (comprehension != null)
		{
			for (int i = 0; i < comprehension.Count; i++)
			{
				Comprehension comprehension2 = comprehension.get_Item(i);
				dictionary.set_Item(comprehension2.attrId, comprehension2.level);
			}
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petData.configId);
		List<int> list = ((data != null) ? data.attrRecommend : null);
		int num = ((list != null && list.Count >= 1) ? list.get_Item(0) : (-1));
		int num2 = ((list != null && list.Count >= 2) ? list.get_Item(1) : (-1));
		int num3 = list?.Count ?? 0;
		int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("KIBO_AVERAGE_POTENTIAL_LEVEL", 0);
		int dataByDefaultInt2 = TDGameTable.GetDataByDefaultInt("KIBO_MIN_POTENTIAL_LEVEL", 0);
		TDGame data2 = TDGameTable.GetData("ARRAY_MAIN_POTENTIAL_WEIGHT");
		TDGame data3 = TDGameTable.GetData("ARRAY_SECOND_POTENTIAL_WEIGHT");
		TDGame data4 = TDGameTable.GetData("ARRAY_ONLY_POTENTIAL_WEIGHT");
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = ((data2 != null) ? data2.listListVal : null);
		IReadOnlyList<IReadOnlyList<int>> weightCfg = ((data3 != null) ? data3.listListVal : null);
		IReadOnlyList<IReadOnlyList<int>> readOnlyList2 = ((data4 != null) ? data4.listListVal : null);
		int num4 = 0;
		foreach (KeyValuePair<int, TDPetLearningenum> item in TDBaseTable<TDPetLearningenumTable, TDPetLearningenum, int>.GetInstance())
		{
			TDPetLearningenum value = item.Value;
			int attributeEnum = value.attributeEnum;
			_ = value.id;
			dictionary.TryGetValue((uint)attributeEnum, out var value2);
			bool num5 = num >= 0 && attributeEnum == num;
			bool flag = num2 >= 0 && attributeEnum == num2;
			int num6;
			if (num5)
			{
				IReadOnlyList<IReadOnlyList<int>> weightCfg2 = ((num3 == 1) ? readOnlyList2 : readOnlyList);
				int potentialWeightByLevel = GetPotentialWeightByLevel((int)value2, weightCfg2);
				num6 = ((int)value2 - dataByDefaultInt) * potentialWeightByLevel;
			}
			else if (flag)
			{
				int potentialWeightByLevel2 = GetPotentialWeightByLevel((int)value2, weightCfg);
				num6 = ((int)value2 - dataByDefaultInt) * potentialWeightByLevel2;
			}
			else
			{
				num6 = Math.Max((int)value2 - dataByDefaultInt, dataByDefaultInt2);
			}
			num4 += num6;
		}
		foreach (KeyValuePair<int, TDPetTalent> item2 in TDBaseTable<TDPetTalentTable, TDPetTalent, int>.GetInstance())
		{
			TDPetTalent value3 = item2.Value;
			List<int> grade = value3.grade;
			if (grade != null && grade.Count == 2 && num4 >= grade.get_Item(0))
			{
				if (num4 < grade.get_Item(1))
				{
					return value3;
				}
				result = value3;
			}
		}
		return result;
	}

	private static int GetPotentialWeightByLevel(int potentialLevel, IReadOnlyList<IReadOnlyList<int>> weightCfg)
	{
		if (weightCfg == null || weightCfg.Count < 2 || weightCfg.get_Item(0) == null || weightCfg.get_Item(1) == null || weightCfg.get_Item(0).Count == 0 || weightCfg.get_Item(1).Count == 0)
		{
			return 0;
		}
		IReadOnlyList<int> readOnlyList = weightCfg.get_Item(0);
		IReadOnlyList<int> readOnlyList2 = weightCfg.get_Item(1);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (potentialLevel <= readOnlyList.get_Item(i))
			{
				if (i >= readOnlyList2.Count)
				{
					return readOnlyList2.get_Item(readOnlyList2.Count - 1);
				}
				return readOnlyList2.get_Item(i);
			}
		}
		return readOnlyList2.get_Item(readOnlyList2.Count - 1);
	}

	private void PlayCatalogLevelProgress()
	{
		int num = Math.Min(m_CatalogLv, 10);
		if (num > m_OldLv)
		{
			if (m_LevelUpSequence != null)
			{
				m_LevelUpSequence.Kill();
			}
			m_LevelUpSequence = DOTween.Sequence();
			AppendFinalCatalogLevelProgress(m_LevelUpSequence, num);
		}
	}

	private void AppendFinalCatalogLevelProgress(Sequence sequence, int level)
	{
		TDIconographyLevel levelTpl = TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetDataByPetID(m_PetId, level);
		sequence.AppendInterval(0.0666f);
		sequence.AppendCallback(ResetCatalogExpValue);
		sequence.AppendInterval(0.0999f);
		if (level >= 10)
		{
			TDIconographyLevel maxExpTpl = TDBaseTable<TDIconographyLevelTable, TDIconographyLevel, int>.GetInstance().GetDataByPetID(m_PetId, level - 1);
			sequence.AppendCallback(() =>
			{
				ApplyCatalogLevelValue(level, levelTpl, maxExpTpl.exp, maxExpTpl.exp, 1f);
			});
			return;
		}
		sequence.AppendCallback(() =>
		{
			ApplyCatalogLevelValue(level, levelTpl, 0, levelTpl.exp, 0f);
		});
		sequence.Append(CreateSliderTween((float)m_NewExp / (float)levelTpl.exp, m_NewExpChangeDuration));
		sequence.Join(CreateExpTween(m_NewExp, levelTpl.exp, m_NewExpChangeDuration));
	}

	private void ResetCatalogExpValue()
	{
		m_ExpNumCache = 0.0;
		if (bind != null)
		{
			bind.SetString("txt_taskExp", "0");
			bind.SetFloat("sliderExp", 0f);
		}
	}

	private void ApplyCatalogLevelValue(int level, TDIconographyLevel levelTpl, int exp, int maxExp, float sliderValue)
	{
		m_ExpNumCache = exp;
		if (bind != null)
		{
			bind.SetBool("starBlue", level != 10);
			bind.SetBool("starMax", level == 10);
			bind.SetString("img_taskLevel", levelTpl.iconparticulars[0]);
			bind.SetString("txt_taskLevel", levelTpl.text.value);
			bind.SetString("txt_taskExp", BuildExpText(exp, maxExp));
			bind.SetFloat("sliderExp", sliderValue);
		}
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}

	private void PlayAchievementAnim()
	{
		m_Tween1 = CreateSliderTween(1f, 1f);
		m_Tween2 = CreateExpTween(m_IconographyLevel.exp, m_IconographyLevel.exp, 1f);
	}

	private Tween CreateSliderTween(float targetValue, float duration)
	{
		DOGetter<float> getter = () =>
		{
			if (bind != null)
			{
				LSlider lSlider = bind.Get<LSlider>("sliderExp");
				if (lSlider != null)
				{
					return lSlider.value;
				}
			}
			return 0f;
		};
		DOSetter<float> setter = (float value) =>
		{
			if (bind != null)
			{
				bind.SetFloat("sliderExp", value);
			}
		};
		return DOTween.To(getter, setter, targetValue, duration);
	}

	private Tween CreateExpTween(int targetExp, int maxExp, float duration)
	{
		DOGetter<float> getter = () => (float)m_ExpNumCache;
		DOSetter<float> setter = (float value) =>
		{
			m_ExpNumCache = Math.Round(value);
			if (bind != null)
			{
				bind.SetString("txt_taskExp", BuildExpText(m_ExpNumCache, maxExp));
			}
		};
		return DOTween.To(getter, setter, targetExp, duration);
	}

	private void Jump()
	{
		if (AzurWorld.PriorityQueueManager.JumpEnabled() && !m_ClickClose && !UIManager.IsPageOpeningOrOpened("pageGetPet") && (m_PetCatalogState != EPetCatalogState.FirstMeet || !(m_SelectedBranchEndTime > 0.0) || !(m_Director != null) || !(m_Director.time >= m_SelectedBranchEndTime)) && !AzurWorld.DungeonMgr.CheckIsDungeonScene() && m_PetCatalogState == EPetCatalogState.FirstMeet)
		{
			m_ClickClose = true;
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("petId", m_PetId);
			UIManager.Open("pagePetCatalogDetail", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
			CloseFlymsg();
		}
	}

	private void AcceptShort(bool isDown)
	{
		if (isDown)
		{
			Jump();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshIconActive();
	}

	private void RefreshIconActive()
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		m_iconPc?.gameObject.SetActive(AppConfigManager.IsPcPlatformForUI && !isEnableGamePad);
		m_iconGamepad?.gameObject.SetActive(isEnableGamePad);
	}
}
