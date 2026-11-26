using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using DG.Tweening;
using DG.Tweening.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Azur.Gameplay.UI;

public class ModuleSocialQuickRoulette : UIModule, IModuleEventSystem<ESocialRoulette>, IUISystem
{
	private const string ROT_SELECT = "rot_select";

	private const string ROT_POINT = "rot_point";

	private const string GO_SELECT = "go_select";

	private const string LIST_ACTION_AND_ANIM = "list_actionAndAnim";

	private RectTransformBinderWrapVector3 m_rotSelect;

	private RectTransformBinderWrapVector3 m_rotPoint;

	private GameObjectBinderWrapBool m_goSelect;

	private const string RECT_PET_ROULETTE = "rect_petRoulette";

	private const string BG_IMG = "bg_img";

	private RectTransform m_rectPetRoulette;

	private LImage m_bgImg;

	private LList m_list_ActionAndAnim;

	private const int maxCount = 8;

	private int selectindex;

	private int lastSelectIndex;

	private bool isEditMode;

	private Tween doTween;

	private TableComponent<CellSocialRoulette> m_TableActionAndAnim;

	private Dictionary<uint, CellSocialRoulette> m_CacheTableActionAndAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectPetRoulette = bind.GetComponent<RectTransform>("rect_petRoulette");
		m_bgImg = bind.GetComponent<LImage>("bg_img");
		m_rotSelect = new RectTransformBinderWrapVector3("rot_select", bind);
		m_rotPoint = new RectTransformBinderWrapVector3("rot_point", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
	}

	public override void Created()
	{
		m_list_ActionAndAnim = bind.Get<LList>("list_actionAndAnim");
		m_TableActionAndAnim = AddComponent<TableComponent<CellSocialRoulette>>();
		m_CacheTableActionAndAnim = new Dictionary<uint, CellSocialRoulette>();
		LList list_ActionAndAnim = m_list_ActionAndAnim;
		list_ActionAndAnim.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(list_ActionAndAnim.onAddHandler, new Action<GameObject, int, bool>(AddSocialActionAndAnim));
		EventAdapter<EQuickRouletteEvent>.instance.Listen(EQuickRouletteEvent.updateWheelData, OnEventRefreshSocialWheel);
	}

	public override void OnPreOpen()
	{
		Mouse current = Mouse.current;
		if (current != null)
		{
			int num = Screen.height / 2;
			int num2 = Screen.width / 2;
			current.WarpCursorPosition(new Vector2(num2, num));
		}
		selectindex = 0;
	}

	public override void OnHide()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
		CloseDoTween();
		EventAdapter<EQuickRouletteEvent>.instance.Cancel(EQuickRouletteEvent.updateWheelData, OnEventRefreshSocialWheel);
		LList list_ActionAndAnim = m_list_ActionAndAnim;
		list_ActionAndAnim.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list_ActionAndAnim.onAddHandler, new Action<GameObject, int, bool>(AddSocialActionAndAnim));
	}

	public void OnModuleEvent(UIEntity sender, ESocialRoulette eve, BaseModuleEventArgs args)
	{
		if (eve == ESocialRoulette.ClickSelected)
		{
			Emit(ESocialRoulette.ClickSelected, args);
		}
	}

	private void AddSocialActionAndAnim(GameObject go, int index, bool isAnim)
	{
		CellSocialRoulette cellSocialRoulette = m_TableActionAndAnim.Spawn(go, index);
		cellSocialRoulette.InitCell(isInit: true, index);
		index++;
		m_CacheTableActionAndAnim.Add((uint)index, cellSocialRoulette);
	}

	private void SetSelectIndex(int _selectIndex)
	{
		PlayChangeSelectAni(selectindex, _selectIndex);
		selectindex = _selectIndex;
	}

	private void OnEventRefreshSocialWheel(EQuickRouletteEvent id, VarList args)
	{
		InitMountList(isInit: false);
	}

	public void SetData_Roulette()
	{
		InitMountList(isInit: true);
	}

	public CellSocialRoulette GetCellSocialRoulette(uint index)
	{
		return m_CacheTableActionAndAnim.get_Item(index);
	}

	private void InitMountList(bool isInit)
	{
		if (isInit)
		{
			m_list_ActionAndAnim.totalCount = 8;
			m_list_ActionAndAnim.ReloadData();
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			uint key = (uint)(i + 1);
			m_CacheTableActionAndAnim.get_Item(key).InitCell(isInit: false, i);
		}
	}

	private float CalculateDegree(Vector2 uiPos)
	{
		if (uiPos.x == 0f)
		{
			if (!(uiPos.y >= 0f))
			{
				return 90f;
			}
			return 270f;
		}
		float num = Mathf.Atan(uiPos.y / uiPos.x) * (180f / MathF.PI);
		if (!(uiPos.x >= 0f))
		{
			return 180f - num;
		}
		if (!(uiPos.y < 0f))
		{
			return 360f - num;
		}
		return 0f - num;
	}

	private float AdjustDegree(float deg)
	{
		deg = deg + 90f + 22.5f;
		if (!(deg >= 360f))
		{
			return deg;
		}
		return deg - 360f;
	}

	private bool IsNearOrigin(Vector2 pos, float radius)
	{
		if (Mathf.Abs(pos.x) < radius)
		{
			return Mathf.Abs(pos.y) < radius;
		}
		return false;
	}

	public void Update()
	{
		Vector2 vector = Input.mousePosition;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectPetRoulette, new Vector2(vector.x, vector.y), CameraManager.uiCamera, out var localPoint);
		float deg = CalculateDegree(localPoint);
		deg = AdjustDegree(deg);
		if (!IsNearOrigin(localPoint, 2f))
		{
			int num = (int)Mathf.Ceil(deg / 45f);
			if (selectindex != num)
			{
				lastSelectIndex = selectindex;
			}
			selectindex = num;
		}
		m_goSelect.Value = selectindex != 0;
		if (m_goSelect.Value)
		{
			m_rotSelect.Value = new Vector3(0f, 0f, (float)(selectindex - 1) * -45f);
		}
		m_rotPoint.Value = new Vector3(0f, 0f, 0f - (deg - 22f));
	}

	private void PlayChangeSelectAni(int oldIndex, int newIndex)
	{
		if (!isEditMode)
		{
			return;
		}
		m_goSelect.Value = newIndex != 0;
		if (newIndex == 0 || oldIndex == newIndex)
		{
			return;
		}
		float startAngle = (float)(oldIndex - 1) * -45f;
		float num = (float)(newIndex - 1) * -45f;
		if (oldIndex == 0 && newIndex != 0)
		{
			m_rotSelect.Value = new Vector3(0f, 0f, num);
			m_rotPoint.Value = new Vector3(0f, 0f, num);
			return;
		}
		float num2 = num - startAngle;
		num2 = (num2 + 180f) % 360f - 180f;
		DOGetter<float> getter = () => startAngle;
		DOSetter<float> setter = (float r) =>
		{
			m_rotSelect.Value = new Vector3(0f, 0f, r);
			m_rotPoint.Value = new Vector3(0f, 0f, r);
		};
		doTween = DOTween.To(getter, setter, startAngle + num2, 0.4f);
		doTween.SetEase(Ease.OutCubic);
	}

	private void CloseDoTween()
	{
		if (doTween != null)
		{
			doTween.Kill();
			doTween = null;
		}
	}
}
