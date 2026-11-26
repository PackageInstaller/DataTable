using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Module;

public class CellPointItem : UIModule
{
	private const string BG = "bg";

	private const string RING_BG = "ringBg";

	private const string ICON = "icon";

	private const string POS = "pos";

	private const string OBJ = "obj";

	private const string SURE_GROUP = "sureGroup";

	private const string DELETED_GROUP = "deletedGroup";

	private const string SURE_GROUP_POS = "sureGroupPos";

	private const string DELETED_GROUP_POS = "deletedGroupPos";

	private const string B_SHOW_TRACE = "bShowTrace";

	private const string SCALE = "scale";

	private const string RAYCAST = "raycast";

	private const string ON_CLICK_SURE = "onClick_sure";

	private const string ON_CLICK_CANCEL = "onClick_cancel";

	private const string ON_CLICK_DELETED = "onClick_deleted";

	private const string ON_CLICK_POINT = "onClick_point";

	private const string ON_CLICK_TRACE = "onClick_trace";

	private GameObjectBinderWrapBool m_bg;

	private GameObjectBinderWrapBool m_ringBg;

	private LImageBinderWrap<string> m_iconPath;

	private RectTransformBinderWrapVector3 m_pos;

	private GameObjectBinderWrapBool m_obj;

	private GameObjectBinderWrapBool m_sureGroup;

	private GameObjectBinderWrapBool m_deletedGroup;

	private RectTransformBinderWrapVector3 m_sureGroupPos;

	private RectTransformBinderWrapVector3 m_deletedGroupPos;

	private GameObjectBinderWrapBool m_bShowTrace;

	private RectTransformBinderWrapVector3 m_scale;

	private LImageBinderWrapBool m_raycast;

	private LButtonBinderWrap<UnityAction> m_onClickSure;

	private LButtonBinderWrap<UnityAction> m_onClickCancel;

	private LButtonBinderWrap<UnityAction> m_onClickDeleted;

	private LButtonBinderWrap<UnityAction> m_onClickPoint;

	private LButtonBinderWrap<UnityAction> m_onClickTrace;

	private const string ANIM = "anim";

	private const string CELL_ANIM = "cellAnim";

	private const string RECT_SELF = "rectSelf";

	private const string LD = "ld";

	private const string RU = "ru";

	private Animation m_anim;

	private Animation m_cellAnim;

	private LImage m_iconImage;

	private RectTransform m_rectSelf;

	private RectTransform m_ld;

	private RectTransform m_ru;

	private const float ClickDelay = 0.06f;

	private const string TimerSure = "CellPointItem_OnSure";

	private const string TimerCancel = "CellPointItem_OnCancel";

	private const string TimerDelete = "CellPointItem_OnDelete";

	private const string TraceEffectPath = "UI/Pages/Map/BigMap/pre_ui_guide.prefab";

	private const float TraceEffectInterval = 1.1f;

	private const string TraceEffectTimerPrefix = "CellPointItem_TraceEffect_";

	private TimerComponent m_timer;

	private UIEffectControl m_traceEffectControl;

	private GameObject m_traceEffectGo;

	private string m_traceEffectTimer;

	private bool m_traceEffectPlaying;

	public bool Obj
	{
		get
		{
			return m_obj.Value;
		}
		set
		{
			m_obj.Value = value;
		}
	}

	public bool Bg
	{
		get
		{
			return m_bg.Value;
		}
		set
		{
			m_bg.Value = value;
		}
	}

	public bool RingBg
	{
		get
		{
			return m_ringBg.Value;
		}
		set
		{
			m_ringBg.Value = value;
		}
	}

	public string Icon
	{
		get
		{
			return m_iconPath.Value;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_iconPath.Value = value;
			}
		}
	}

	public Vector3 Pos
	{
		get
		{
			return m_pos.Value;
		}
		set
		{
			m_pos.Value = value;
		}
	}

	public bool SureGroup
	{
		get
		{
			return m_sureGroup.Value;
		}
		set
		{
			m_sureGroup.Value = value;
		}
	}

	public bool DeletedGroup
	{
		get
		{
			return m_deletedGroup.Value;
		}
		set
		{
			m_deletedGroup.Value = value;
		}
	}

	public Vector3 SureGroupPos
	{
		get
		{
			return m_sureGroupPos.Value;
		}
		set
		{
			m_sureGroupPos.Value = value;
		}
	}

	public Vector3 DeletedGroupPos
	{
		get
		{
			return m_deletedGroupPos.Value;
		}
		set
		{
			m_deletedGroupPos.Value = value;
		}
	}

	public bool BShowTrace
	{
		get
		{
			return m_bShowTrace.Value;
		}
		set
		{
			m_bShowTrace.Value = value;
		}
	}

	public Vector3 Scale
	{
		get
		{
			return m_scale.Value;
		}
		set
		{
			m_scale.Value = value;
		}
	}

	public bool Raycast
	{
		get
		{
			return m_raycast.Value;
		}
		set
		{
			m_raycast.Value = value;
		}
	}

	public int Id { get; set; }

	public uint Guid { get; set; }

	public RectTransform RectSelf => m_rectSelf;

	public string Notes { get; set; }

	public bool BAnim { get; set; }

	public bool BNew { get; set; }

	public Transform RectSafeLd { get; set; }

	public Transform RectSafeRu { get; set; }

	public Action OnSureCallback { get; set; }

	public Action OnCancelCallback { get; set; }

	public Action OnDeletedCallback { get; set; }

	public Action<uint, int, Vector3> OnPointCallback { get; set; }

	public Action OnTraceCallback { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("anim");
		m_cellAnim = bind.GetComponent<Animation>("cellAnim");
		m_iconImage = bind.GetComponent<LImage>("icon");
		m_rectSelf = bind.GetComponent<RectTransform>("rectSelf");
		m_ld = bind.GetComponent<RectTransform>("ld");
		m_ru = bind.GetComponent<RectTransform>("ru");
		m_bg = new GameObjectBinderWrapBool("bg", bind);
		m_ringBg = new GameObjectBinderWrapBool("ringBg", bind);
		m_iconPath = new LImageBinderWrap<string>("icon", bind);
		m_pos = new RectTransformBinderWrapVector3("pos", bind);
		m_obj = new GameObjectBinderWrapBool("obj", bind);
		m_sureGroup = new GameObjectBinderWrapBool("sureGroup", bind);
		m_deletedGroup = new GameObjectBinderWrapBool("deletedGroup", bind);
		m_sureGroupPos = new RectTransformBinderWrapVector3("sureGroupPos", bind);
		m_deletedGroupPos = new RectTransformBinderWrapVector3("deletedGroupPos", bind);
		m_bShowTrace = new GameObjectBinderWrapBool("bShowTrace", bind);
		m_scale = new RectTransformBinderWrapVector3("scale", bind);
		m_raycast = new LImageBinderWrapBool("raycast", bind);
		m_onClickSure = new LButtonBinderWrap<UnityAction>("onClick_sure", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("onClick_cancel", bind);
		m_onClickDeleted = new LButtonBinderWrap<UnityAction>("onClick_deleted", bind);
		m_onClickPoint = new LButtonBinderWrap<UnityAction>("onClick_point", bind);
		m_onClickTrace = new LButtonBinderWrap<UnityAction>("onClick_trace", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickSure.Add = () =>
		{
			AddDelayTimer("CellPointItem_OnSure", OnClickSure);
		};
		m_onClickCancel.Add = () =>
		{
			AddDelayTimer("CellPointItem_OnCancel", OnClickCancel);
		};
		m_onClickDeleted.Add = () =>
		{
			AddDelayTimer("CellPointItem_OnDelete", OnClickDeleted);
		};
		m_onClickPoint.Add = OnClickPoint;
		m_onClickTrace.Add = OnClickTrace;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		Refresh();
	}

	public override void OnClose()
	{
		OnSureCallback = null;
		OnCancelCallback = null;
		OnDeletedCallback = null;
		OnPointCallback = null;
		OnTraceCallback = null;
		RemoveDelayTimer("CellPointItem_OnSure");
		RemoveDelayTimer("CellPointItem_OnCancel");
		RemoveDelayTimer("CellPointItem_OnDelete");
		StopTraceEffect();
		base.OnClose();
	}

	public void Refresh()
	{
		m_iconImage?.SetNativeSize();
		SetPosSpecial();
		SetPositionChoices();
		RefreshTraceEffect();
		if (BAnim)
		{
			BAnim = false;
			m_cellAnim?.Stop();
			m_cellAnim?.Play("anim_tipnode_tag");
		}
		if (BNew)
		{
			BNew = false;
			m_anim?.CrossFade("anim_tipnode_down", 0f);
		}
	}

	public void PlayChangeAnim()
	{
		m_anim?.Stop();
		m_anim?.CrossFade("anim_mappointitem_icon_in", 0f);
	}

	public Vector2 GetNodeScreenPos(RectTransform parent)
	{
		if (m_rectSelf == null || parent == null)
		{
			return Vector2.zero;
		}
		Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(m_rectSelf.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, new Vector2(vector.x, vector.y), CameraManager.uiCamera, out var localPoint);
		return localPoint;
	}

	public void SetIsChoose(bool isChoose)
	{
		Bg = isChoose;
	}

	private void AddDelayTimer(string timerKey, Action callback)
	{
		RemoveDelayTimer(timerKey);
		m_timer?.AddTimerOnce(timerKey, (float _) =>
		{
			callback?.Invoke();
		}, 0.06f);
	}

	private void RemoveDelayTimer(string timerKey)
	{
		if (m_timer != null && m_timer.FindTimer(timerKey))
		{
			m_timer.RemoveTimer(timerKey);
		}
	}

	private void SetPositionChoices()
	{
		if (!(RectSafeLd == null) && !(RectSafeRu == null) && !(m_ld == null) && !(m_ru == null))
		{
			float x = 0f;
			float y = 0f;
			Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(m_ld.position);
			Vector3 vector2 = CameraManager.uiCamera.WorldToScreenPoint(m_ru.position);
			Vector3 vector3 = CameraManager.uiCamera.WorldToScreenPoint(RectSafeLd.position);
			Vector3 vector4 = CameraManager.uiCamera.WorldToScreenPoint(RectSafeRu.position);
			if (vector.x < vector3.x)
			{
				x = vector3.x - vector.x;
			}
			if (vector.y < vector3.y)
			{
				y = vector3.y - vector.y;
			}
			if (vector2.x > vector4.x)
			{
				x = vector4.x - vector2.x;
			}
			if (vector2.y > vector4.y)
			{
				y = vector4.y - vector2.y;
			}
			SureGroupPos = new Vector3(x, y, 0f);
			DeletedGroupPos = new Vector3(x, y, 0f);
		}
	}

	private void RefreshTraceEffect()
	{
		if (Id == 99999 || !Obj || Guid == 0)
		{
			StopTraceEffect();
		}
		else if (StoreManager.GetStore<MapStore>().GetTracing(Guid))
		{
			StartTraceEffect();
		}
		else
		{
			StopTraceEffect();
		}
	}

	private void StartTraceEffect()
	{
		if (m_rectSelf == null)
		{
			return;
		}
		if (m_traceEffectGo == null)
		{
			m_traceEffectGo = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/pre_ui_guide.prefab", EAssetOperationModule.UI);
			m_traceEffectGo.transform.Reset(m_rectSelf);
			m_traceEffectGo.transform.localPosition = Vector3.zero;
			m_traceEffectGo.transform.localScale = new Vector3(180f, 180f, 1f);
			m_traceEffectControl = m_traceEffectGo.GetComponent<UIEffectControl>();
			m_traceEffectTimer = "CellPointItem_TraceEffect_" + Guid;
			if (m_timer.FindTimer(m_traceEffectTimer))
			{
				m_timer.RemoveTimer(m_traceEffectTimer);
			}
			m_timer.AddTimer(m_traceEffectTimer, (float _) =>
			{
				m_traceEffectControl?.Play();
			}, 1.1f);
			m_timer.PauseTimer(m_traceEffectTimer);
			m_traceEffectPlaying = false;
		}
		if (!m_traceEffectPlaying)
		{
			m_timer.ResumeTimer(m_traceEffectTimer);
			m_traceEffectPlaying = true;
		}
	}

	private void StopTraceEffect()
	{
		if (m_traceEffectTimer != null && m_timer != null && m_timer.FindTimer(m_traceEffectTimer))
		{
			m_timer.PauseTimer(m_traceEffectTimer);
		}
		m_traceEffectPlaying = false;
		if (m_traceEffectGo != null)
		{
			UnityEngine.Object.Destroy(m_traceEffectGo);
			m_traceEffectGo = null;
			m_traceEffectControl = null;
		}
	}

	private void SetPosSpecial()
	{
		if (Id == 99999 && StoreManager.GetStore<MapStore>().GetTracing(Guid))
		{
			ModifySelfSetNodeOutScreen();
		}
	}

	private void ModifySelfSetNodeOutScreen()
	{
		if (!(m_rectSelf == null))
		{
			Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(m_rectSelf.position);
			if (CalcScreenEdgeIntersection(new Vector2(vector.x, vector.y), out var intersection))
			{
				Vector3 position = CameraManager.uiCamera.ScreenToWorldPoint(new Vector3(intersection.x, intersection.y, m_rectSelf.position.z));
				m_rectSelf.position = position;
			}
		}
	}

	private static bool CalcScreenEdgeIntersection(Vector2 target, out Vector2 intersection)
	{
		Vector2 vector = new Vector2(100f, 100f);
		Vector2 vector2 = new Vector2((float)Screen.width - 100f, (float)Screen.height - 100f);
		Vector2 vector3 = vector + (vector2 - vector) / 2f;
		Vector2 vector4 = target - vector3;
		if (!(target.x > vector2.x) && !(target.y > vector2.y) && !(target.x < vector.x) && !(target.y < vector.y))
		{
			intersection = Vector2.zero;
			return false;
		}
		if (Mathf.Approximately(vector4.x, 0f))
		{
			intersection = new Vector2(vector3.x, (vector4.y > 0f) ? vector2.y : vector.y);
			return true;
		}
		if (Mathf.Approximately(vector4.y, 0f))
		{
			intersection = new Vector2((vector4.x > 0f) ? vector2.x : vector.x, vector3.y);
			return true;
		}
		float x = vector3.x;
		float y = vector3.y;
		float x2 = target.x;
		float y2 = target.y;
		float num = ((vector4.x > 0f) ? vector2.x : vector.x);
		float y3 = y + (y - y2) * (num - x) / (x - x2);
		Vector2 vector5 = new Vector2(num, y3);
		y3 = ((vector4.y > 0f) ? vector2.y : vector.y);
		num = x + (x - x2) * (y3 - y) / (y - y2);
		Vector2 vector6 = new Vector2(num, y3);
		intersection = vector5;
		if (Mathf.Abs((vector6 - vector3).x) < Mathf.Abs((intersection - vector3).x))
		{
			intersection = vector6;
		}
		return true;
	}

	private void OnClickSure()
	{
		OnSureCallback?.Invoke();
	}

	private void OnClickCancel()
	{
		OnCancelCallback?.Invoke();
	}

	private void OnClickDeleted()
	{
		OnDeletedCallback?.Invoke();
	}

	private void OnClickPoint()
	{
		OnPointCallback?.Invoke(Guid, Id, Pos);
	}

	private void OnClickTrace()
	{
		OnTraceCallback?.Invoke();
	}
}
