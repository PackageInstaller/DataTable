using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIRollingNotice : UIBaseWindow
{
	protected class UIB_UIRollingNotice
	{
		public RectTransform viewport { get; protected set; }

		public ExText textRollNotice { get; protected set; }

		public RectTransform trsRollNotice { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("viewport", out var value);
			viewport = value;
			__binding.TryGetVariableValue<ExText>("textRollNotice", out var value2);
			textRollNotice = value2;
			__binding.TryGetVariableValue<RectTransform>("trsRollNotice", out var value3);
			trsRollNotice = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIRollingNotice",
		layer = EUILayer.Top,
		businessType = 2,
		permanent = true
	};

	private string _currentRollNotice;

	private float _startX;

	private float _endX;

	private bool _isRolling;

	private float _moveSpeed = 150f;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIRollingNotice ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIRollingNotice();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_isRolling && ui.trsRollNotice.anchoredPosition.x <= _endX)
		{
			_isRolling = false;
			RefreshView();
		}
		else if (_isRolling)
		{
			float x = deltaTime * _moveSpeed;
			ui.trsRollNotice.anchoredPosition -= new Vector2(x, 0f);
		}
	}

	private void RefreshView()
	{
		_currentRollNotice = NoticeModule.GetRollingNotice();
		if (string.IsNullOrEmpty(_currentRollNotice))
		{
			Close();
			return;
		}
		ui.textRollNotice.text = _currentRollNotice;
		LayoutRebuilder.ForceRebuildLayoutImmediate(ui.trsRollNotice);
		_startX = ui.viewport.rect.width;
		_endX = 0f - ui.trsRollNotice.rect.width;
		ui.trsRollNotice.anchoredPosition = new Vector2(_startX, 0f);
		_isRolling = true;
	}
}
