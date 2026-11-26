using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Cell;

public class CellPointItem : UIModule
{
	private const string BG = "bg";

	private const string ICON = "icon";

	private const string POS = "pos";

	private const string OBJ = "obj";

	private const string SURE_GROUP = "sureGroup";

	private const string DELETED_GROUP = "deletedGroup";

	private const string SURE_GROUP_POS = "sureGroupPos";

	private const string DELETED_GROUP_POS = "deletedGroupPos";

	private const string ON_CLICK_SURE = "onClick_sure";

	private const string ON_CLICK_CANCEL = "onClick_cancel";

	private const string ON_CLICK_DELETED = "onClick_deleted";

	private const string ON_CLICK_POINT = "onClick_point";

	private GameObjectBinderWrapBool m_bg;

	private LImageBinderWrap<string> m_icon;

	private RectTransformBinderWrapVector3 m_pos;

	private GameObjectBinderWrapBool m_obj;

	private GameObjectBinderWrapBool m_sureGroup;

	private GameObjectBinderWrapBool m_deletedGroup;

	private RectTransformBinderWrapVector3 m_sureGroupPos;

	private RectTransformBinderWrapVector3 m_deletedGroupPos;

	private LButtonBinderWrap<UnityAction> m_onClickSure;

	private LButtonBinderWrap<UnityAction> m_onClickCancel;

	private LButtonBinderWrap<UnityAction> m_onClickDeleted;

	private LButtonBinderWrap<UnityAction> m_onClickPoint;

	private const string ANIM = "anim";

	private const string CELL_ANIM = "cellAnim";

	private const string RECT_SELF = "rectSelf";

	private const string LD = "ld";

	private const string RU = "ru";

	private Animation m_anim;

	private Animation m_cellAnim;

	private RectTransform m_rectSelf;

	private RectTransform m_ld;

	private RectTransform m_ru;

	private const float CLICK_DELAY = 0.06f;

	private LImage iconImage;

	private TimerComponent m_Timer;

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

	public bool RingBg { get; set; }

	public string Icon
	{
		get
		{
			return m_icon.Value;
		}
		set
		{
			m_icon.Value = value;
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

	public bool BShowTrace { get; set; }

	public Vector3 Scale { get; set; }

	public bool Raycast { get; set; }

	public int Id { get; set; }

	public uint Guid { get; set; }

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
		m_rectSelf = bind.GetComponent<RectTransform>("rectSelf");
		m_ld = bind.GetComponent<RectTransform>("ld");
		m_ru = bind.GetComponent<RectTransform>("ru");
		m_bg = new GameObjectBinderWrapBool("bg", bind);
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_pos = new RectTransformBinderWrapVector3("pos", bind);
		m_obj = new GameObjectBinderWrapBool("obj", bind);
		m_sureGroup = new GameObjectBinderWrapBool("sureGroup", bind);
		m_deletedGroup = new GameObjectBinderWrapBool("deletedGroup", bind);
		m_sureGroupPos = new RectTransformBinderWrapVector3("sureGroupPos", bind);
		m_deletedGroupPos = new RectTransformBinderWrapVector3("deletedGroupPos", bind);
		m_onClickSure = new LButtonBinderWrap<UnityAction>("onClick_sure", bind);
		m_onClickCancel = new LButtonBinderWrap<UnityAction>("onClick_cancel", bind);
		m_onClickDeleted = new LButtonBinderWrap<UnityAction>("onClick_deleted", bind);
		m_onClickPoint = new LButtonBinderWrap<UnityAction>("onClick_point", bind);
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		if (m_Timer.FindTimer("m_onClickSure"))
		{
			m_Timer.RemoveTimer("m_onClickSure");
		}
		if (m_Timer.FindTimer("m_onClickCancel"))
		{
			m_Timer.RemoveTimer("m_onClickCancel");
		}
		if (m_Timer.FindTimer("m_onClickDeleted"))
		{
			m_Timer.RemoveTimer("m_onClickDeleted");
		}
		m_onClickSure.Add = () =>
		{
			m_Timer.AddTimer("m_onClickSure", (float deltaTime) =>
			{
				OnClick_Sure();
			}, 0.06f);
		};
		m_onClickCancel.Add = () =>
		{
			m_Timer.AddTimer("m_onClickCancel", (float deltaTime) =>
			{
				OnClick_Cancel();
			}, 0.06f);
		};
		m_onClickDeleted.Add = () =>
		{
			m_Timer.AddTimer("m_onClickDeleted", (float deltaTime) =>
			{
				OnClick_Deleted();
			}, 0.06f);
		};
		m_onClickPoint.Add = OnClick_Point;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		Refresh();
	}

	public override void OnClose()
	{
		base.OnClose();
		OnSureCallback = null;
		OnCancelCallback = null;
		OnDeletedCallback = null;
		OnPointCallback = null;
		OnTraceCallback = null;
	}

	public void Refresh()
	{
		iconImage = bind.GetComponent<LImage>("icon");
		if (iconImage != null)
		{
			iconImage.SetNativeSize();
		}
		SetPosSpecial();
		SetPositionChoices();
		if (BAnim)
		{
			BAnim = false;
			if (m_cellAnim != null)
			{
				m_cellAnim.Stop();
				m_cellAnim.Play("anim_tipnode_tag");
			}
		}
		if (BNew)
		{
			BNew = false;
			if (m_anim != null)
			{
				m_anim.CrossFade("anim_tipnode_down", 0f);
			}
		}
	}

	public void PlayChangeAnim()
	{
		if (m_anim != null)
		{
			m_anim.Stop();
			m_anim.CrossFade("anim_mappointitem_icon_in", 0f);
		}
	}

	private void SetPositionChoices()
	{
		if (!(RectSafeLd == null) && !(RectSafeRu == null))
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

	private bool CalcScreenEdgeIntersection(Vector2 pTar, out Vector2 intersection)
	{
		Vector2 vector = new Vector2(100f, 100f);
		Vector2 vector2 = new Vector2(Screen.width - 100, Screen.height - 100);
		Vector2 vector3 = vector + (vector2 - vector) / 2f;
		Vector2 vector4 = pTar - vector3;
		if (!(pTar.x > vector2.x) && !(pTar.y > vector2.y) && !(pTar.x < vector.x) && !(pTar.y < vector.y))
		{
			intersection = Vector2.zero;
			return false;
		}
		if (vector4.x == 0f)
		{
			intersection = new Vector2(vector3.x, (vector4.y > 0f) ? vector2.y : 0f);
			return true;
		}
		if (vector4.y == 0f)
		{
			intersection = new Vector2((vector4.x > 0f) ? vector2.x : 0f, vector3.y);
			return true;
		}
		float x = vector3.x;
		float y = vector3.y;
		float x2 = pTar.x;
		float y2 = pTar.y;
		float num = ((!(vector4.x > 0f)) ? vector.x : vector2.x);
		float y3 = y + (y - y2) * (num - x) / (x - x2);
		Vector2 vector5 = new Vector2(num, y3);
		y3 = ((!(vector4.y > 0f)) ? vector.y : vector2.y);
		num = x + (x - x2) * (y3 - y) / (y - y2);
		Vector2 vector6 = new Vector2(num, y3);
		intersection = vector5;
		if (Mathf.Abs((vector6 - vector3).x) < Mathf.Abs((intersection - vector3).x))
		{
			intersection = vector6;
		}
		return true;
	}

	public Vector2 GetNodeScreenPos(RectTransform parent)
	{
		if (m_rectSelf == null || parent == null)
		{
			return Vector2.zero;
		}
		Vector3 position = m_rectSelf.position;
		Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(position);
		Vector2 screenPoint = new Vector2(vector.x, vector.y);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, CameraManager.uiCamera, out var localPoint);
		return localPoint;
	}

	public void SetIsChoose(bool bChoose)
	{
		Bg = bChoose;
	}

	private void OnClick_Sure()
	{
		OnSureCallback?.Invoke();
	}

	private void OnClick_Cancel()
	{
		OnCancelCallback?.Invoke();
	}

	private void OnClick_Deleted()
	{
		OnDeletedCallback?.Invoke();
	}

	private void OnClick_Point()
	{
		OnPointCallback?.Invoke(Guid, Id, Pos);
	}

	public void OnClick_Trace()
	{
		OnTraceCallback?.Invoke();
	}
}
