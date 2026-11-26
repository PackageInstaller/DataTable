using System;
using System.Collections;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellRewardMsg : UIModuleAsyncImageBase, IFlymsgListCell<CellRewardParamOptions>
{
	protected const string TXT_DESCRIBE = "txt_Describe";

	protected const string TXT_COUNT = "txtCount";

	protected const string IMG_RES = "imgRes";

	protected const string IMG_ICON_FILTER = "imgIconFilter";

	protected const string IMG_QUALITY = "imgQuality";

	protected const string EFFICIENCY = "efficiency";

	protected const string IMG_TOOL = "img_tool";

	protected const string NODE_GOLD = "node_gold";

	protected const string NODE_PURPLE = "node_purple";

	protected const string ACTIVE_LIMIT = "active_limit";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescribe;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCount;

	protected LImageBinderWrap<string> m_imgRes;

	protected LImageBinderWrap<string> m_imgIconFilter;

	protected LImageBinderWrap<string> m_imgQuality;

	protected GameObjectBinderWrapBool m_efficiency;

	protected LImageBinderWrap<string> m_imgTool;

	protected GameObjectBinderWrapBool m_nodeGold;

	protected GameObjectBinderWrapBool m_nodePurple;

	protected GameObjectBinderWrapBool m_activeLimit;

	protected const string ANIM = "anim";

	protected const string LRT_TXT_MSG = "LRTTxtMsg";

	protected const string LRT_TXT_COUNT = "LRTTxtCount";

	protected const string GO = "go";

	protected const string STAR_ROOT = "starRoot";

	protected const string STAR_NUM_TEXT = "starNumText";

	protected Animation m_anim;

	protected LTextMeshProUGUI m_lrttxtMsg;

	protected LTextMeshProUGUI m_lrttxtCount;

	protected RectTransform m_go;

	protected RectTransform m_starRoot;

	protected LTextMeshProUGUI m_starNumText;

	private CellRewardParamOptions m_rewardOptions;

	private Coroutine m_coroutine;

	private int m_timeoutTimerId;

	private int m_timerhideTimerId;

	private float m_timeoutTime = 2f;

	public WaitForSeconds waitForSeconds_1;

	public WaitForSeconds waitForSeconds_2;

	public WaitForSeconds waitForSeconds_3;

	public bool waitingClose;

	private Color[] m_qualityColorStyle = new Color[5]
	{
		new Color(1f, 1f, 1f, 178f / 255f),
		new Color(32f / 255f, 232f / 255f, 132f / 255f, 1f),
		new Color(43f / 255f, 198f / 255f, 1f, 1f),
		new Color(192f / 255f, 161f / 255f, 1f, 1f),
		new Color(1f, 214f / 255f, 91f / 255f, 1f)
	};

	public RectTransform go
	{
		get
		{
			return m_go;
		}
		set
		{
			m_go = value;
			gameObject = go.gameObject;
		}
	}

	public Action OnNext { get; set; }

	public Action OnEnd { get; set; }

	public Action OnPrepare { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_lrttxtMsg = bind.GetComponent<LTextMeshProUGUI>("LRTTxtMsg");
		m_lrttxtCount = bind.GetComponent<LTextMeshProUGUI>("LRTTxtCount");
		m_go = bind.GetComponent<RectTransform>("go");
		m_starRoot = bind.GetComponent<RectTransform>("starRoot");
		m_starNumText = bind.GetComponent<LTextMeshProUGUI>("starNumText");
		m_txtDescribe = new LTextMeshProUGUIBinderWrap<string>("txt_Describe", bind);
		m_txtCount = new LTextMeshProUGUIBinderWrap<string>("txtCount", bind);
		m_imgRes = new LImageBinderWrap<string>("imgRes", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("imgIconFilter", bind);
		m_imgQuality = new LImageBinderWrap<string>("imgQuality", bind);
		m_efficiency = new GameObjectBinderWrapBool("efficiency", bind);
		m_imgTool = new LImageBinderWrap<string>("img_tool", bind);
		m_nodeGold = new GameObjectBinderWrapBool("node_gold", bind);
		m_nodePurple = new GameObjectBinderWrapBool("node_purple", bind);
		m_activeLimit = new GameObjectBinderWrapBool("active_limit", bind);
	}

	private void OnAllImagesLoaded()
	{
		if (!ShowUIAfterImageLoad())
		{
			OnEnd?.Invoke();
			return;
		}
		if (uiBinding == null)
		{
			OnEnd?.Invoke();
			return;
		}
		OnPrepare?.Invoke();
		if (m_coroutine != null)
		{
			uiBinding.StopCoroutine(m_coroutine);
		}
		m_coroutine = uiBinding.StartCoroutine(RewardFlow());
		TimerMgr.instance.Stop(m_timeoutTimerId);
		m_timeoutTimerId = TimerMgr.instance.Once(TryFlowEnd, m_timeoutTime);
		if (m_anim != null)
		{
			m_anim.Play("anim_rewardmsg_show");
		}
	}

	public void Show(CellRewardParamOptions msg)
	{
		m_rewardOptions = msg;
		m_anim.Stop();
		InitAsyncImageLoad();
		FillRewardDataAsync();
		waitingClose = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		TimerMgr.instance.Stop(m_timeoutTimerId);
		m_timeoutTimerId = 0;
		TimerMgr.instance.Stop(m_timerhideTimerId);
		m_timerhideTimerId = 0;
		waitingClose = false;
	}

	public override void Destroy()
	{
		if (m_coroutine != null)
		{
			uiBinding.StopCoroutine(m_coroutine);
			m_coroutine = null;
		}
		base.Destroy();
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellRewardParamOptions rewardOptions)
		{
			m_rewardOptions = rewardOptions;
		}
	}

	private void FillRewardDataAsync()
	{
		m_nodeGold.Value = false;
		m_nodePurple.Value = false;
		int quality = m_rewardOptions.quality;
		TDRarity data = TDBaseTable<TDRarityTable, TDRarity, int>.GetData(quality);
		AudioManager.Play(quality switch
		{
			3 => "Play_SFX_System_HUD_General_Item_Obtain_L_SR", 
			4 => "Play_SFX_System_HUD_General_Item_Obtain_L_SSR", 
			_ => "Play_SFX_System_HUD_General_Item_Obtain_L_Normal", 
		});
		m_nodeGold.Value = quality == 4;
		m_nodePurple.Value = quality == 3;
		if (quality > 0 && quality < m_qualityColorStyle.Length)
		{
			m_lrttxtMsg.color = m_qualityColorStyle[quality];
			m_lrttxtCount.color = m_qualityColorStyle[quality];
		}
		RefreshStarInfo();
		m_txtDescribe.Value = m_rewardOptions.name;
		int count = m_rewardOptions.count;
		m_txtCount.Value = ((count > 0) ? $"x{count}" : string.Empty);
		int interactSourcetype = m_rewardOptions.interactSourcetype;
		int interactSourceToolType = m_rewardOptions.interactSourceToolType;
		m_activeLimit.Value = m_rewardOptions.interactLimitFlag;
		int num = LuaShitManager.LuaConst.Get<LuaTable>("qualityPathType").Get<int>("dropReward");
		string path = data.frameIcon[Mathf.Max(0, num - 1)];
		string icon = m_rewardOptions.icon;
		string text = m_rewardOptions.iconFilter ?? string.Empty;
		LoadImageAsync(m_imgQuality, path);
		LoadImageAsync(m_imgRes, icon);
		if (!string.IsNullOrEmpty(text))
		{
			LoadImageAsync(m_imgIconFilter, text);
		}
		else
		{
			m_imgIconFilter.Value = "";
		}
		if (interactSourcetype == 1)
		{
			m_efficiency.Value = true;
			TDCollectionToolType data2 = TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetData(interactSourceToolType);
			if (data2.typeIcon != null && data2.typeIcon.Length != 0)
			{
				LoadImageAsync(m_imgTool, data2.typeIcon.GetValueOrDefault(0));
			}
		}
		else
		{
			m_efficiency.Value = false;
		}
		FinishImageLoadSetup(OnAllImagesLoaded, "CellRewardMsg");
	}

	private void TryFlowEnd(float t = 0f)
	{
		OnEnd?.Invoke();
		OnEnd = null;
	}

	private IEnumerator RewardFlow()
	{
		yield return waitForSeconds_1;
		OnNext?.Invoke();
		yield return waitForSeconds_2;
		waitingClose = true;
		m_anim.Play("anim_rewardmsg_hide");
		yield return waitForSeconds_3;
		TryFlowEnd();
	}

	public void RewardFlowEnd()
	{
		if (uiBinding != null && m_coroutine != null)
		{
			uiBinding.StopCoroutine(m_coroutine);
			m_coroutine = null;
		}
		waitingClose = true;
		m_anim.Play("anim_rewardmsg_hide");
		m_timerhideTimerId = TimerMgr.instance.Once(TryFlowEnd, 0.28f, "timerHideAnim");
	}

	private void RefreshStarInfo()
	{
		bool flag = false;
		int num = 0;
		if (m_rewardOptions != null && m_rewardOptions.itemId != 0 && m_rewardOptions.itemType != 0)
		{
			num = AzurWorld.ItemMgr.GetItemShowStarNum(m_rewardOptions.itemType, m_rewardOptions.itemId);
			flag = num > 0;
		}
		if (flag)
		{
			m_starRoot.localScale = new Vector3(1f, 1f, 1f);
			m_starNumText.text = $"{num}";
		}
		else
		{
			m_starRoot.localScale = new Vector3(0f, 0f, 0f);
		}
	}
}
