using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ComResultBDItemView : AUIItemView
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public GameObject goEmpty;

	[SerializeField]
	public GameObject goNormal;

	[SerializeField]
	public Image imgBg;

	[SerializeField]
	public Image imgIcon;

	[SerializeField]
	public Image imgQuality;

	public Action<int> ClickCallback;

	[SerializeField]
	private int _bdId;

	private int _roleId;

	private bool _showTips;

	[SerializeField]
	private ulong lanName;

	[SerializeField]
	private ulong lanDesc;

	private UnityAction _OnClickBD;

	private Action<PointerEventData> _OnPointerDown;

	private Action<PointerEventData> _OnPointerUp;

	private bool isListener;

	protected override void OnInit()
	{
		if (_OnClickBD == null)
		{
			_OnClickBD = OnClickBD;
			_OnPointerDown = OnPointerDown;
			_OnPointerUp = OnPointerUp;
		}
	}

	protected override void OnOpen()
	{
		if (_OnClickBD == null)
		{
			OnInit();
		}
		isListener = true;
		button.onClick.AddListener(_OnClickBD);
		UIButton uIButton = button;
		uIButton.onPointerDown = (Action<PointerEventData>)Delegate.Combine(uIButton.onPointerDown, _OnPointerDown);
		UIButton uIButton2 = button;
		uIButton2.onPointerUp = (Action<PointerEventData>)Delegate.Combine(uIButton2.onPointerUp, _OnPointerUp);
	}

	protected override void OnClose()
	{
		if (isListener)
		{
			isListener = false;
			button.onClick.RemoveListener(_OnClickBD);
			UIButton uIButton = button;
			uIButton.onPointerDown = (Action<PointerEventData>)Delegate.Remove(uIButton.onPointerDown, _OnPointerDown);
			UIButton uIButton2 = button;
			uIButton2.onPointerUp = (Action<PointerEventData>)Delegate.Remove(uIButton2.onPointerUp, _OnPointerUp);
		}
		ClickCallback = null;
	}

	public void Refresh(int roleId, int bdId, bool showTips)
	{
		_bdId = bdId;
		_roleId = roleId;
		_showTips = showTips;
		lanName = 0uL;
		lanDesc = 0uL;
		if (_bdId == 0)
		{
			UIUtils.SetActive(goEmpty, flag: true);
			UIUtils.SetActive(goNormal, flag: false);
			return;
		}
		UIUtils.SetActive(goEmpty, flag: false);
		UIUtils.SetActive(goNormal, flag: true);
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(_bdId);
		if (passiveSkillGroup != null)
		{
			UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, imgIcon);
			EItemQuality gradeLevel = (EItemQuality)passiveSkillGroup.GradeLevel;
			imgQuality.color = UIUtils.GetQualityColor(gradeLevel, false);
			if (passiveSkillGroup.SkillGroupName.ContainsKey(roleId))
			{
				lanName = (ulong)passiveSkillGroup.SkillGroupName.get_Item(roleId);
			}
			else
			{
				lanName = (ulong)passiveSkillGroup.SkillGroupName.get_Item(0);
			}
			if (passiveSkillGroup.SkillGroupDescribe.ContainsKey(roleId))
			{
				lanDesc = (ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(roleId);
			}
			else
			{
				lanDesc = (ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(0);
			}
		}
	}

	private void OnClickBD()
	{
		ClickCallback?.Invoke(_bdId);
	}

	private void OnPointerDown(PointerEventData data)
	{
		if (_showTips && lanName != 0)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemDetailsTipsPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(transform));
			}
			Signals.Get<ShowSimpleTipsSignal>().Dispatch(lanName, lanDesc);
		}
	}

	private void OnPointerUp(PointerEventData data)
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("ItemDetailsTipsPanelController");
	}
}
