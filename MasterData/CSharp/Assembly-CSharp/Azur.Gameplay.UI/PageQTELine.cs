using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageQTELine")]
public class PageQTELine : Page, IEscSystem, IUISystem
{
	private const string TAB_TIP_EFFECT = "tab_tipEffect";

	private const string ACTIVE_TIP_EFFECT = "active_tipEffect";

	private const string BTN_V = "btn_V";

	private const string TXT_SHORT_CUT = "txtShortCut";

	private LTabGroupBinderWrapInt m_tabTipEffect;

	private GameObjectBinderWrapBool m_activeTipEffect;

	private LButtonBinderWrap<UnityAction> btn_V;

	private LTextMeshProUGUIBinderWrap<string> m_txtShortCut;

	private const string BOX_ANIM = "boxAnim";

	private const string PAGEQTELLINE_ANIM = "pageQTELineAnim";

	private const string VERTICAL_LINE_ROOT = "verticalLineRoot";

	private const string VERTICAL_LINE_ANIM = "verticalLineAnim";

	private const string VERTICAL_LINE_BG = "verticalLineBg";

	private const string VERTICAL_LINE_PARENT = "verticalParent";

	private const string VERTICAL_LINE_POINTER = "verticalLinePointer";

	private const string VERTICAL_LINE_WORDTIPEFFECT = "verticalLineWordTipEffect";

	private const string HORIZONTAL_LINE_ROOT = "horizontalLineRoot";

	private const string HORIZONTAL_LINE_ANIM = "horizontalLineAnim";

	private const string HORIZONTAL_LINE_BG = "horizontalLineBg";

	private const string HORIZONTAL_LINE_POINTER = "horizontalLinePointer";

	private const string RECTBETOPEN = "rectBtnOpen";

	private const string ROOTSHORTCUT = "rootShortCut";

	private const string UIINPUTACTIONBINDING = "uiInputActionBinding";

	private Animation m_boxAnim;

	private Animation m_pageQTELineAnim;

	private RectTransform m_verticalLineRoot;

	private Animation m_verticalLineAnim;

	private RectTransform m_verticalLineBg;

	private RectTransform m_verticalLinePointer;

	private RectTransform m_verticalLineParent;

	private RectTransform m_verticalLineWordTipEffect;

	private RectTransform m_horizontalLineRoot;

	private Animation m_horizontalLineAnim;

	private RectTransform m_horizontalLineBg;

	private RectTransform m_horizontalLinePointer;

	private RectTransform m_rectBtnOpen;

	private RectTransform m_rootShortCut;

	private UIInputActionBinding m_uiInputActionBinding;

	private Animation m_curLineAnim;

	private RectTransform m_curLineBg;

	private RectTransform m_curLinePointer;

	public const string Name = "pageQTELine";

	public const string PrefabPath = "UI/Pages/MiniGame/QTELine/";

	private const int LENGTH_50 = 67;

	private const int LENGTH_100 = 132;

	private const int LENGTH_150 = 208;

	private const string PREFAB_50 = "50_v";

	private const string PREFAB_100 = "100_v";

	private const string PREFAB_150 = "150_v";

	private const string IMG_BLOCK_BLUE_ATLAS = "UI/Atlas/QTELine/tex_openboxgame_bar_blue0{0}.png";

	private const string IMG_BLOCK_SUCCESS_ATLAS = "UI/Atlas/QTELine/tex_openboxgame_bar_0{0}vertical.png";

	private const string IMG_BLOCK_RED_ATLAS = "UI/Atlas/QTELine/tex_openboxgame_bar_red0{0}.png";

	private bool m_IsVertical;

	private float m_QTELineWidth;

	private float m_MinPos;

	private float m_MaxPos;

	private List<QTEBlockData> m_Blocks = new List<QTEBlockData>();

	private bool m_GameEnd;

	private bool m_Direction;

	private bool m_RestoredUIStatus;

	private Action m_SuccessCallback;

	private Action m_CancelCallback;

	private TimerComponent _timer;

	private bool m_isPointer;

	private bool m_isEndAnim;

	private float m_PlayPointerAnimTimeSuccessBase = 0.2f;

	private float m_PlayPointerAnimTimeMissBase = 0.35f;

	private List<string> m_TimerNames = new List<string>();

	private Vector3 m_changePosVal;

	public override void BindComponent()
	{
		base.BindComponent();
		m_boxAnim = bind.GetComponent<Animation>("boxAnim");
		m_pageQTELineAnim = bind.GetComponent<Animation>("pageQTELineAnim");
		m_verticalLineRoot = bind.GetComponent<RectTransform>("verticalLineRoot");
		m_verticalLineAnim = bind.GetComponent<Animation>("verticalLineAnim");
		m_verticalLineBg = bind.GetComponent<RectTransform>("verticalLineBg");
		m_verticalLinePointer = bind.GetComponent<RectTransform>("verticalLinePointer");
		m_verticalLineParent = bind.GetComponent<RectTransform>("verticalParent");
		m_verticalLineWordTipEffect = bind.GetComponent<RectTransform>("verticalLineWordTipEffect");
		m_horizontalLineRoot = bind.GetComponent<RectTransform>("horizontalLineRoot");
		m_horizontalLineAnim = bind.GetComponent<Animation>("horizontalLineAnim");
		m_horizontalLineBg = bind.GetComponent<RectTransform>("horizontalLineBg");
		m_horizontalLinePointer = bind.GetComponent<RectTransform>("horizontalLinePointer");
		m_rectBtnOpen = bind.GetComponent<RectTransform>("rectBtnOpen");
		m_rootShortCut = bind.GetComponent<RectTransform>("rootShortCut");
		m_uiInputActionBinding = bind.GetComponent<UIInputActionBinding>("uiInputActionBinding");
		m_tabTipEffect = new LTabGroupBinderWrapInt("tab_tipEffect", bind);
		m_activeTipEffect = new GameObjectBinderWrapBool("active_tipEffect", bind);
		btn_V = new LButtonBinderWrap<UnityAction>("btn_V", bind);
		m_txtShortCut = new LTextMeshProUGUIBinderWrap<string>("txtShortCut", bind);
	}

	public override void OnPreOpen()
	{
		overrideInputMap = EInputMapType.PageQTE;
		base.OnPreOpen();
	}

	public override void Created()
	{
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_Chest_Open");
		if (options is PageQTELineData pageQTELineData)
		{
			m_txtShortCut.Value = TDWordsTable.GetData("ui_QTELine_notice").words.value;
			m_rectBtnOpen.gameObject.SetActive(!AppConfigManager.IsPcPlatformForUI);
			m_uiInputActionBinding.RefreshActiveControlObjects();
			RefreshControlDisplay();
			_timer = AddComponent<TimerComponent>();
			m_SuccessCallback = pageQTELineData.onSuccess;
			m_CancelCallback = pageQTELineData.onFail;
			m_IsVertical = pageQTELineData.isVertical;
			m_QTELineWidth = pageQTELineData.length;
			m_verticalLineRoot.gameObject.SetActive(m_IsVertical);
			m_horizontalLineRoot.gameObject.SetActive(!m_IsVertical);
			if (m_IsVertical)
			{
				m_curLineAnim = m_verticalLineAnim;
				m_curLineBg = m_verticalLineParent;
				m_curLinePointer = m_verticalLinePointer;
			}
			else
			{
				m_curLineAnim = m_horizontalLineAnim;
				m_curLineBg = m_horizontalLineBg;
				m_curLinePointer = m_horizontalLinePointer;
			}
			m_Blocks.Clear();
			for (int i = 0; i < pageQTELineData.blockNames.Count; i++)
			{
				m_Blocks.Add(new QTEBlockData
				{
					order = i,
					width = pageQTELineData.blockWidth.get_Item(i),
					position = pageQTELineData.blockPos.get_Item(i),
					prefabName = pageQTELineData.blockNames.get_Item(i)
				});
			}
			m_MinPos = (0f - m_QTELineWidth) / 2f;
			m_MaxPos = m_QTELineWidth / 2f;
			m_changePosVal = m_curLinePointer.localPosition;
		}
	}

	private void OnPageQTEMoveUpdate(EWorldEvent id, VarList args)
	{
		float deltaTime = args.GetFloat(0);
		OnUpdate(deltaTime);
	}

	public override void OnClose()
	{
		if (m_TimerNames.Count > 0)
		{
			foreach (string timerName in m_TimerNames)
			{
				_timer.RemoveTimer(timerName);
			}
		}
		m_TimerNames.Clear();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPageQTEMoveUpdate, OnPageQTEMoveUpdate);
		if (!m_GameEnd)
		{
			m_CancelCallback?.Invoke();
		}
		InputManager.RemoveKeyListener(EInputKeyType.ETriggerPlayableInteractionAlter1, _OnPointerClick);
		InputManager.SetInputmap(EInputMapType.MainInputMap, m_RestoredUIStatus);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		_timer.ClearTimer();
		OnCloseCallback();
		btn_V.Remove = OnPointerClick;
	}

	public override void OnOpen()
	{
		m_RestoredUIStatus = InputManager.GetUIActionEnabled();
		InputManager.AddKeyListener(EInputKeyType.ETriggerPlayableInteractionAlter1, _OnPointerClick);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		btn_V.Add = OnPointerClick;
		foreach (QTEBlockData block in m_Blocks)
		{
			GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/MiniGame/QTELine/" + block.prefabName + ".prefab", EAssetOperationModule.UI, m_curLineBg);
			if ((bool)gameObject)
			{
				block.transform = gameObject.transform;
				block.transform.parent = m_curLineBg;
				if (m_IsVertical)
				{
					block.transform.localPosition = new Vector3(block.transform.localPosition.x, block.position, block.transform.localPosition.z);
				}
				else
				{
					block.transform.localPosition = new Vector3(block.position, block.transform.localPosition.y, block.transform.localPosition.z);
				}
			}
		}
		LoadAllBlocksInitialImages();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPageQTEMoveStart, VarList.Get() < value: true);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPageQTEMoveUpdate, OnPageQTEMoveUpdate);
	}

	public void OnUpdate(float deltaTime)
	{
		MovePointer(deltaTime);
	}

	private void RefreshControlDisplay()
	{
		bool active = AppConfigManager.IsPcPlatformForUI || (AppConfigManager.IsMobilePlatformForGamepad && InputManager.IsEnableGamePad);
		m_rootShortCut.gameObject.SetActive(active);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshControlDisplay();
	}

	private void MovePointer(float ratio)
	{
		if (m_isEndAnim)
		{
			return;
		}
		if (m_GameEnd)
		{
			m_isEndAnim = true;
			m_boxAnim.Stop();
			m_pageQTELineAnim.Stop();
			m_pageQTELineAnim.Rewind();
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_Chest_Success");
			m_pageQTELineAnim.Play("anim_qteline_out");
			_timer.AddTimerOnce("anim_qteline_out", OnEndAnimComplete, 1.66f);
		}
		else
		{
			float num = Mathf.Lerp(m_MinPos, m_MaxPos, ratio);
			if (m_IsVertical)
			{
				m_changePosVal.y = num;
			}
			else
			{
				m_changePosVal.x = num;
			}
			m_curLinePointer.localPosition = m_changePosVal;
		}
	}

	private void _OnPointerClick(bool isPress)
	{
		OnPointerClick();
	}

	private void OnPointerClick()
	{
		if (m_isPointer || m_GameEnd || m_isEndAnim)
		{
			return;
		}
		m_isPointer = true;
		bool flag = false;
		float num = (m_IsVertical ? m_curLinePointer.localPosition.y : m_curLinePointer.localPosition.x);
		foreach (QTEBlockData block in m_Blocks)
		{
			if (!block.active)
			{
				continue;
			}
			float num2 = block.prefabName switch
			{
				"50_v" => 67f, 
				"100_v" => 132f, 
				"150_v" => 208f, 
				_ => block.width, 
			};
			bool num3;
			if (!m_IsVertical)
			{
				if (!(num >= block.position))
				{
					continue;
				}
				num3 = num <= block.position + num2;
			}
			else
			{
				if (!(num >= block.position - num2 / 2f))
				{
					continue;
				}
				num3 = num <= block.position + num2 / 2f;
			}
			if (num3)
			{
				block.active = false;
				PlaySuccessAnim(block);
				if (!m_GameEnd)
				{
					AudioManager.Play("Play_SFX_World_GPO_Puzzle_Chest_Unlock_Perfect");
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_Chest_Unlock_Miss");
			PlayMissAnim();
		}
	}

	private void RefreshBlocks()
	{
		bool flag = true;
		foreach (QTEBlockData block in m_Blocks)
		{
			if (!block.active)
			{
				block.transform.gameObject.SetActive(value: false);
			}
			else
			{
				flag = false;
			}
		}
		if (flag)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
			m_GameEnd = true;
		}
	}

	private void PlaySuccessAnim(QTEBlockData block)
	{
		string animation = (m_IsVertical ? "anim_qteline_vertical_success" : "anim_qteline_pointer_success");
		m_verticalLineWordTipEffect.localPosition = new Vector2(m_verticalLineWordTipEffect.localPosition.x, m_changePosVal.y);
		m_boxAnim.Stop();
		m_boxAnim.Rewind();
		m_boxAnim.Play("anim_qteline_box");
		m_activeTipEffect.Value = true;
		m_tabTipEffect.Value = 1;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPageQTEMovePause, VarList.Get() < value: true);
		m_curLineAnim.Stop();
		m_curLineAnim.Rewind();
		m_curLineAnim.Play(animation);
		LoadBlockImage(block, "UI/Atlas/QTELine/tex_openboxgame_bar_0{0}vertical.png");
		Animation component = block.transform.GetComponent<Animation>();
		if ((bool)component)
		{
			component.Play("anim_qteline_line_success");
		}
		string timerName = $"{block.order}_{block.prefabName}_PlayPointerSuccessAnim";
		string timerName2 = $"{block.order}_{block.prefabName}_PlayPointerSuccessAnimMove";
		StartTimer(timerName, OnSuccessPointerAnimComplete, 0.92f);
		StartTimer(timerName2, OnSuccessPointerResume, m_PlayPointerAnimTimeSuccessBase);
	}

	private void PlayMissAnim()
	{
		string animation = (m_IsVertical ? "anim_qteline_vertical_miss" : "anim_qteline_pointer_miss");
		m_verticalLineWordTipEffect.localPosition = new Vector2(m_verticalLineWordTipEffect.localPosition.x, m_changePosVal.y);
		m_boxAnim.Stop();
		m_boxAnim.Rewind();
		m_boxAnim.Play("anim_qteline_box_miss");
		m_activeTipEffect.Value = true;
		m_tabTipEffect.Value = 0;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPageQTEMovePause, VarList.Get() < value: true);
		m_curLineAnim.Stop();
		m_curLineAnim.Rewind();
		m_curLineAnim.Play(animation);
		ChangeAllActiveBlocksImage("UI/Atlas/QTELine/tex_openboxgame_bar_red0{0}.png");
		StartTimer("PlayPointerMissAnim", OnMissPointerAnimComplete, 0.92f);
		StartTimer("PlayPointerMissAnimPoint", OnMissPointerResume, m_PlayPointerAnimTimeMissBase);
	}

	private void StartTimer(string timerName, OnTimer callback, float delay)
	{
		ClearTimer(timerName);
		_timer.AddTimerOnce(timerName, callback, delay);
		m_TimerNames.Add(timerName);
	}

	private void ClearTimer(string timerName)
	{
		_timer.RemoveTimer(timerName);
		if (m_TimerNames.Contains(timerName))
		{
			m_TimerNames.Remove(timerName);
		}
	}

	private void OnEndAnimComplete(float deltaTime)
	{
		m_SuccessCallback?.Invoke();
		UIManager.Close("pageQTELine");
	}

	private void OnSuccessPointerAnimComplete(float deltaTime)
	{
		m_isPointer = false;
		m_activeTipEffect.Value = false;
		RefreshBlocks();
	}

	private void OnSuccessPointerResume(float deltaTime)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPageQTEMovePause, VarList.Get() < value: false);
	}

	private void OnMissPointerAnimComplete(float deltaTime)
	{
		m_isPointer = false;
		m_activeTipEffect.Value = false;
		ChangeAllActiveBlocksImage("UI/Atlas/QTELine/tex_openboxgame_bar_blue0{0}.png");
	}

	private void OnMissPointerResume(float deltaTime)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPageQTEMovePause, VarList.Get() < value: false);
	}

	private void LoadBlockImage(QTEBlockData block, string pathFormat)
	{
		LImage component = block.transform.gameObject.GetComponent<LImage>();
		if ((bool)component)
		{
			int prefabImageIndex = GetPrefabImageIndex(block.prefabName);
			component.LoadSprite(string.Format(pathFormat, prefabImageIndex));
		}
	}

	private int GetPrefabImageIndex(string blockPrefabName)
	{
		return blockPrefabName switch
		{
			"50_v" => 1, 
			"100_v" => 2, 
			"150_v" => 3, 
			_ => 1, 
		};
	}

	private void ChangeAllActiveBlocksImage(string pathFormat)
	{
		if (!m_IsVertical)
		{
			return;
		}
		for (int i = 0; i < m_Blocks.Count; i++)
		{
			QTEBlockData qTEBlockData = m_Blocks.get_Item(i);
			if (qTEBlockData.active)
			{
				LoadBlockImage(qTEBlockData, pathFormat);
			}
		}
	}

	private void LoadAllBlocksInitialImages()
	{
		if (m_IsVertical)
		{
			for (int i = 0; i < m_Blocks.Count; i++)
			{
				LoadBlockImage(m_Blocks.get_Item(i), "UI/Atlas/QTELine/tex_openboxgame_bar_blue0{0}.png");
			}
		}
	}

	public void OnEsc()
	{
		if (!m_GameEnd)
		{
			UIManager.Close(name);
		}
	}
}
