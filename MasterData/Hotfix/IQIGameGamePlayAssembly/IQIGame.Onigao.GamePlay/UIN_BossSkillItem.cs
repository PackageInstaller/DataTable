using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BossSkillItem : UIBaseNode
{
	protected class UIB_UIN_BossSkillItem
	{
		public ExImage image_Icon { get; protected set; }

		public ExButton skillOrderItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
			__binding.TryGetVariableValue<ExButton>("skillOrderItem", out var value2);
			skillOrderItem = value2;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private CanvasGroup _canvasGroup;

	private string _icon;

	private int _skillId;

	private int _index;

	private Vector2 _firstPosition;

	private float _spacing;

	private bool _refreshingIcon;

	private bool _fadeOutComplete;

	private Action<int> _onClicked;

	protected UIB_UIN_BossSkillItem ui { get; set; }

	public int skillId => _skillId;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BossSkillItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		_canvasGroup = gameObject.GetComponent<CanvasGroup>();
		_firstPosition = transform.anchoredPosition;
		HorizontalLayoutGroup component = transform.parent.GetComponent<HorizontalLayoutGroup>();
		_spacing = ((component == null) ? 0f : component.spacing);
		ui.skillOrderItem.onClick.AddListener(OnClicked);
		isUpdate = true;
	}

	protected override void OnShow()
	{
		_refreshingIcon = false;
		_fadeOutComplete = false;
		_canvasGroup.alpha = 1f;
		ui.skillOrderItem.interactable = true;
	}

	protected override void OnHide()
	{
		_fadeOutComplete = false;
		ui.skillOrderItem.interactable = false;
	}

	protected override void OnDispose()
	{
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (_index >= 0)
		{
			Vector2 indexPosition = GetIndexPosition(_index);
			transform.anchoredPosition = Vector2.Lerp(transform.anchoredPosition, indexPosition, 0.1f);
			if (_canvasGroup.alpha < 0.99f)
			{
				_canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, 1f, 0.1f);
				return;
			}
			_canvasGroup.alpha = 1f;
			ui.skillOrderItem.interactable = true;
		}
		else
		{
			_canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, 0f, 0.1f);
			if (_canvasGroup.alpha < 0.01f)
			{
				_canvasGroup.alpha = 0f;
				_fadeOutComplete = true;
			}
		}
	}

	public void SetSkill(int skillId, Action<int> onActiveSkillClicked, int defaultIndex)
	{
		if (skillId <= 0)
		{
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.name = $"SkillOrderItem_{skillId}";
		gameObject.SetActive(value: true);
		_skillId = skillId;
		_fadeOutComplete = false;
		_canvasGroup.alpha = 0f;
		ui.skillOrderItem.interactable = false;
		CfgSkill cfgSkill = TableCenter.skill.Get(skillId);
		_icon = cfgSkill.Icon_fullPath;
		if (!_refreshingIcon)
		{
			RefreshImage().Forget();
		}
		_onClicked = onActiveSkillClicked;
		_index = defaultIndex;
		if (defaultIndex >= 0)
		{
			transform.anchoredPosition = GetIndexPosition(defaultIndex);
		}
	}

	public void SetIndex(int index)
	{
		_index = index;
		_fadeOutComplete = false;
		ui.skillOrderItem.interactable = index >= 0;
	}

	public bool CanRecycle()
	{
		if (_index < 0)
		{
			return _fadeOutComplete;
		}
		return false;
	}

	private Vector2 GetIndexPosition(int index)
	{
		return new Vector2(_firstPosition.x + (float)index * (transform.sizeDelta.x + _spacing), _firstPosition.y);
	}

	private async UniTask RefreshImage()
	{
		_refreshingIcon = true;
		string icon = _icon;
		await SetImageSpriteAsync(ui.image_Icon, icon);
		if (icon != _icon)
		{
			RefreshImage().Forget();
		}
		else
		{
			_refreshingIcon = false;
		}
	}

	private void OnClicked()
	{
		_onClicked(_skillId);
	}
}
