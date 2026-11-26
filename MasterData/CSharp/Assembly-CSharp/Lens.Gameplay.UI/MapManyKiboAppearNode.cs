using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapManyKiboAppearNode : MapNode
{
	public const int FilterMarkId = 9705;

	private const string PATH_MAP_NODE = "UI/Pages/Map/BigMap/cellMapManyKiboAppearNode.prefab";

	private const string WORD_ID_COMING_SOON = "ui_kibo_area_tips_04";

	private const string WORD_ID_MASS_APPEAR = "ui_kibo_area_tips_05";

	private const string AnimTipNodeNewIn = "anim_tipnode_new_in";

	private const string AnimTipNodeHide = "anim_tipnode_hide";

	private const float HideCloseDelay = 0.167f;

	private const float CountdownHidePercentThreshold = 0.33f;

	public int petConfigId;

	public float rangeRadius;

	public double startTime;

	public double endTime;

	public int duration;

	private GameObject m_goCountdown;

	private LTextMeshProUGUI m_txtCountdown;

	private LTextMeshProUGUI m_txtDesc;

	private int m_countdownTimerId = -1;

	private int m_hideTimerId = -1;

	private bool m_suppressAreaGuideForTraceEdge;

	private float m_mapPercent = 1f;

	private Transform areaGuideAdventurePcTrans;

	private GameObject areaGuideAdventurePcGo;

	private Transform m_pcAreaGuideScaleNode;

	private float m_pcAreaGuideBaseSize;

	public MapManyKiboAppearNode()
	{
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapManyKiboAppearNode.prefab";
	}

	public MapManyKiboAppearNode(int type)
		: base(type)
	{
		base.type = type;
		PATH_MAPNODE = "UI/Pages/Map/BigMap/cellMapManyKiboAppearNode.prefab";
	}

	public override void GenerateWithoutIcons(Transform parent, bool bIsMiniMap = false)
	{
		SyncIconPath();
		base.GenerateWithoutIcons(parent, bIsMiniMap);
		LoadIconsSync();
		RefreshCountdownView();
		StartCountdownTimer();
	}

	public override void Generate(Transform parent, bool bIsMiniMap = false)
	{
		SyncIconPath();
		base.Generate(parent, bIsMiniMap);
		RefreshCountdownView();
		StartCountdownTimer();
	}

	protected override void GenerateNode(Transform parent)
	{
		go = TakeMiniMapAsyncCellOrSpawn();
		trans = go.GetComponent<RectTransform>();
		BindAniRootFromTrans();
		imgNode = trans.Find("aniRoot/nodeIcon")?.GetComponent<LImage>();
		if (imgNode != null)
		{
			imgNode.color = Color.white;
		}
		imgNodeGo = trans.Find("aniRoot/nodeIconBg")?.gameObject;
		imgNodeBg = imgNodeGo?.GetComponent<LImage>();
		btnNode = go.GetComponent<LButton>();
		choose = trans.Find("aniRoot/IsChoose")?.gameObject;
		chooseParent = choose?.GetComponent<RectTransform>();
		animation = go.GetComponent<Animation>();
		traceEffectParent = trans;
		location = trans.Find("location")?.gameObject;
		locationTrans = location?.GetComponent<RectTransform>();
		areaGuideTrans = trans.Find("aniRoot/areaGuide");
		areaGuideGo = areaGuideTrans?.gameObject;
		areaGuideAdventurePcTrans = trans.Find("aniRoot/areaGuide_adventure_pc");
		areaGuideAdventurePcGo = areaGuideAdventurePcTrans.gameObject;
		m_pcAreaGuideScaleNode = areaGuideAdventurePcTrans.Find("root/scaleNode");
		Transform transform = m_pcAreaGuideScaleNode.Find("ringglow");
		MeshFilter component = transform.GetComponent<MeshFilter>();
		m_pcAreaGuideBaseSize = component.sharedMesh.bounds.size.x * Mathf.Abs(transform.localScale.x);
		if (UsePcAreaGuide())
		{
			areaGuideGo.SetActive(value: false);
		}
		else
		{
			areaGuideAdventurePcGo.SetActive(value: false);
		}
		m_goCountdown = trans.Find("aniRoot/bgCountdown")?.gameObject;
		m_txtCountdown = trans.Find("aniRoot/bgCountdown/txtCountdown")?.GetComponent<LTextMeshProUGUI>();
		m_txtDesc = trans.Find("aniRoot/bgCountdown/txtDesc")?.GetComponent<LTextMeshProUGUI>();
		isDoneGo = trans.Find("aniRoot/nodeIsDone")?.gameObject;
		trans.Reset(parent);
		ResetBigMip();
	}

	public override void ResetBigMip()
	{
		if (IsMiniMap)
		{
			SetSize(new Vector2(50f, 50f));
			SetAniRootScale(0.8f);
			HideBtn();
			return;
		}
		SetSize(new Vector2(100f, 100f));
		if (btnNode != null)
		{
			btnNode.enabled = true;
		}
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		return !IsExpired();
	}

	public void SetRootScale(float scale)
	{
		trans.localScale = new Vector3(1f, 1f, 1f) * scale;
	}

	public void SetSuppressAreaGuideForTraceEdge(bool suppress)
	{
		m_suppressAreaGuideForTraceEdge = suppress;
		if (suppress)
		{
			GetActiveAreaGuideGo().SetActive(value: false);
		}
	}

	public override void SetShow(bool canShow)
	{
		if (isShow == canShow || go == null)
		{
			return;
		}
		isShow = canShow;
		if (canShow)
		{
			ClearHideTimer();
			go.transform.ActiveTrans(isActive: true);
			animation.Stop();
			animation.Play("anim_tipnode_new_in");
			return;
		}
		animation.Play("anim_tipnode_hide");
		ClearHideTimer();
		m_hideTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_hideTimerId = -1;
			go.transform.ActiveTrans(isActive: false);
		}, 0.167f);
	}

	public override void RefreshView()
	{
		SyncIconPath();
		if (IsMiniMap)
		{
			LoadIconsAsync();
		}
		else
		{
			LoadIconsSync();
		}
		RefreshCountdownView();
		StartCountdownTimer();
	}

	public override void RefreshPosByMapData(MapBuilderData mapData)
	{
		base.RefreshPosByMapData(mapData);
		RefreshRangeCircle(mapData);
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		m_mapPercent = mapData.GetPercent();
		base.RefreshState(mapData);
		RefreshRangeCircle(mapData);
		RefreshCountdownView();
	}

	public override void OnReset()
	{
		StopCountdownTimer();
		ClearHideTimer();
		m_goCountdown = null;
		m_txtCountdown = null;
		m_txtDesc = null;
		petConfigId = 0;
		rangeRadius = 0f;
		startTime = 0.0;
		endTime = 0.0;
		duration = 0;
		m_mapPercent = 1f;
		m_suppressAreaGuideForTraceEdge = false;
		areaGuideAdventurePcTrans = null;
		areaGuideAdventurePcGo = null;
		m_pcAreaGuideScaleNode = null;
		m_pcAreaGuideBaseSize = 0f;
		base.OnReset();
	}

	public override void OnDestroy()
	{
		StopCountdownTimer();
		ClearHideTimer();
		base.OnDestroy();
	}

	public override void RefreshLockState()
	{
		SetIsUnlock(isUnlock: true);
	}

	public static string ResolvePetIcon(int petConfigId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petConfigId, showErrorTips: false);
		if (data.rowOffset == 0)
		{
			return string.Empty;
		}
		return data.GetPetPixelIcon();
	}

	private void SyncIconPath()
	{
		iconPath = ResolvePetIcon(petConfigId);
		iconBg = string.Empty;
	}

	public override void LoadIconBg()
	{
		if (imgNodeGo != null)
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
	}

	private bool IsPermanentArea()
	{
		return duration <= 0;
	}

	private bool IsExpired()
	{
		if (IsPermanentArea())
		{
			return false;
		}
		return TimeUtility.NowServer >= endTime;
	}

	private bool IsBeforeStart()
	{
		return TimeUtility.NowServer < startTime;
	}

	private bool ShouldShowCountdown()
	{
		if (IsMiniMap)
		{
			return false;
		}
		if (IsPermanentArea())
		{
			return false;
		}
		if (IsBeforeStart())
		{
			return true;
		}
		return TimeUtility.NowServer < endTime;
	}

	private void RefreshRangeCircle(MapBuilderData mapData)
	{
		Transform activeAreaGuideTrans = GetActiveAreaGuideTrans();
		GameObject activeAreaGuideGo = GetActiveAreaGuideGo();
		if (mapData == null || rangeRadius <= 0f)
		{
			return;
		}
		if (m_suppressAreaGuideForTraceEdge)
		{
			activeAreaGuideGo.SetActive(value: false);
			return;
		}
		activeAreaGuideGo.SetActive(value: true);
		float num = rangeRadius * mapData.scale * mapData.imgScale * 2f;
		if (UsePcAreaGuide())
		{
			float num2 = num / m_pcAreaGuideBaseSize;
			m_pcAreaGuideScaleNode.localScale = new Vector3(num2, num2, num2);
		}
		else
		{
			(activeAreaGuideTrans as RectTransform).SetUISize(num, num);
		}
	}

	private void RefreshCountdownView()
	{
		bool flag = IsBeforeStart();
		if (m_txtDesc != null)
		{
			string key = (flag ? "ui_kibo_area_tips_04" : "ui_kibo_area_tips_05");
			m_txtDesc.text = TDWordsTable.Get(key);
		}
		if (!ShouldShowCountdown())
		{
			if (m_goCountdown != null)
			{
				m_goCountdown.SetActive(value: false);
			}
			if (m_txtCountdown != null)
			{
				m_txtCountdown.text = string.Empty;
			}
			return;
		}
		if (m_mapPercent <= 0.33f)
		{
			m_goCountdown.SetActive(value: false);
			return;
		}
		int num = Mathf.CeilToInt((float)((flag ? startTime : endTime) - TimeUtility.NowServer));
		if (m_goCountdown != null)
		{
			m_goCountdown.SetActive(num > 0);
		}
		if (!(m_txtCountdown == null))
		{
			if (num <= 0)
			{
				m_txtCountdown.text = string.Empty;
			}
			else
			{
				m_txtCountdown.text = TimeUtility.SecondToString(num);
			}
		}
	}

	private void StartCountdownTimer()
	{
		StopCountdownTimer();
		if (ShouldRunCountdownTimer())
		{
			m_countdownTimerId = TimerMgr.instance.Repeat((float _) =>
			{
				RefreshCountdownView();
			}, 1f);
		}
	}

	private bool ShouldRunCountdownTimer()
	{
		if (IsMiniMap)
		{
			return false;
		}
		if (IsPermanentArea())
		{
			return false;
		}
		if (IsBeforeStart())
		{
			return true;
		}
		return TimeUtility.NowServer < endTime;
	}

	private void StopCountdownTimer()
	{
		if (m_countdownTimerId > 0)
		{
			TimerMgr.instance.Stop(m_countdownTimerId);
			m_countdownTimerId = -1;
		}
	}

	private static bool IsPcAreaGuideEnabled()
	{
		return AppConfigManager.IsPcPlatformForUI;
	}

	private bool UsePcAreaGuide()
	{
		if (IsPcAreaGuideEnabled())
		{
			return !IsMiniMap;
		}
		return false;
	}

	private Transform GetActiveAreaGuideTrans()
	{
		if (UsePcAreaGuide())
		{
			return areaGuideAdventurePcTrans;
		}
		return areaGuideTrans;
	}

	private GameObject GetActiveAreaGuideGo()
	{
		if (UsePcAreaGuide())
		{
			return areaGuideAdventurePcGo;
		}
		return areaGuideGo;
	}

	private void ClearHideTimer()
	{
		if (m_hideTimerId > 0)
		{
			TimerMgr.instance.Stop(m_hideTimerId);
			m_hideTimerId = -1;
		}
	}
}
